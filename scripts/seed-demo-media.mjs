// Tải ảnh demo vào Media Library development (P09-T02). MẶC ĐỊNH CHỈ XEM TRƯỚC.
// Chuẩn bị: pwsh scripts/prepare-demo-images.ps1 -Output <thư mục ngoài repo>
// Chạy: node --use-system-ca scripts/seed-demo-media.mjs --images <thư mục> [https://localhost:44397] [--execute]
// Ảnh vào thư mục Media "Demo" (DEMO_MEDIA_FOLDER), khóa id xác định nên chạy lại chỉ cập nhật alt/điểm lấy nét.
// Cần đã nhập uSync có hai ô altTextVi/altTextEn của loại Image. Chỉ chạy với https://localhost.
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { DEMO_IMAGES, mediaName, validate } from "./demo-images.mjs";
import { DEMO_MEDIA_FOLDER, demoMediaFolderId } from "./demo-manifest.mjs";
import { connect, readAdminSecrets } from "./management-api.mjs";
import { nodeId } from "./seed-noi-dung.mjs";

export const IMAGE_TYPE_ID = "cc07b313-0843-4aa8-bbda-871c8da728c8";
export const FOLDER_TYPE_ID = "f38bd2d7-65d0-48e6-95dc-87ce06ec2d3d";

export const demoMediaId = (key) => nodeId(`media:demo:${key}`);
export const demoFolderId = demoMediaFolderId;

const value = (alias, v) => ({ alias, culture: null, segment: null, value: v });

/** Giá trị các ô của một ảnh. `temporaryFileId` chỉ có khi tải tệp mới. */
export function imageValues(image, temporaryFileId) {
  const file = { focalPoint: { left: image.focal.left, top: image.focal.top }, crops: [] };
  if (temporaryFileId) file.temporaryFileId = temporaryFileId;
  return [value("umbracoFile", file), value("altTextVi", image.altVi), value("altTextEn", image.altEn)];
}

export const createBody = (image, temporaryFileId) => ({
  id: demoMediaId(image.key),
  parent: { id: demoFolderId() },
  mediaType: { id: IMAGE_TYPE_ID },
  values: imageValues(image, temporaryFileId),
  variants: [{ culture: null, segment: null, name: mediaName(image.key) }],
});

export const updateBody = (image) => ({
  values: imageValues(image),
  variants: [{ culture: null, segment: null, name: mediaName(image.key) }],
});

export const folderBody = () => ({
  id: demoFolderId(),
  parent: null,
  mediaType: { id: FOLDER_TYPE_ID },
  values: [],
  variants: [{ culture: null, segment: null, name: DEMO_MEDIA_FOLDER }],
});

/** Kế hoạch: ảnh nào tạo mới, ảnh nào chỉ cập nhật, và tổng dung lượng cần tải. */
export function plan(images, existingIds, sizeOf) {
  const create = images.filter((image) => !existingIds.has(demoMediaId(image.key)));
  return {
    folder: !existingIds.has(demoFolderId()),
    create,
    update: images.filter((image) => existingIds.has(demoMediaId(image.key))),
    bytes: create.reduce((sum, image) => sum + sizeOf(image), 0),
  };
}

export async function execute(api, images, directory) {
  if ((await api.request("GET", `/media/${demoFolderId()}`)).status !== 200) {
    const folder = await api.request("POST", "/media", folderBody());
    if (folder.status !== 201) throw new Error(`Không tạo được thư mục Media Demo: HTTP ${folder.status}`);
  }
  let created = 0;
  let updated = 0;
  for (const image of images) {
    const id = demoMediaId(image.key);
    if ((await api.request("GET", `/media/${id}`)).status === 200) {
      const response = await api.request("PUT", `/media/${id}`, updateBody(image));
      if (response.status !== 200) throw new Error(`Không cập nhật được ${image.key}: HTTP ${response.status}`);
      updated++;
      continue;
    }
    const temporary = nodeId(`temporary:demo:${image.key}:${Date.now()}`);
    const form = new FormData();
    form.set("Id", temporary);
    form.set(
      "File",
      new Blob([fs.readFileSync(path.join(directory, `${image.key}.jpg`))], { type: "image/jpeg" }),
      `${mediaName(image.key)}.jpg`,
    );
    const upload = await api.request("POST", "/temporary-file", form);
    if (upload.status !== 201) throw new Error(`Không tải được ${image.key}: HTTP ${upload.status}`);
    const response = await api.request("POST", "/media", createBody(image, temporary));
    if (response.status !== 201)
      throw new Error(`Không tạo được ${image.key}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
    created++;
  }
  return { created, updated };
}

async function main() {
  const args = process.argv.slice(2);
  const directory = args.includes("--images") ? args[args.indexOf("--images") + 1] : null;
  const baseUrl =
    args.find((arg, i) => /^https?:/.test(arg) && args[i - 1] !== "--images") ?? "https://localhost:44397";
  if (!directory) throw new Error("Thiếu --images <thư mục ảnh đã nén>");
  const problems = validate(DEMO_IMAGES);
  if (problems.length) throw new Error(`Bảng ảnh demo không hợp lệ:\n${problems.join("\n")}`);
  const missing = DEMO_IMAGES.filter((image) => !fs.existsSync(path.join(directory, `${image.key}.jpg`)));
  if (missing.length) throw new Error(`Thiếu ảnh đã nén: ${missing.map((image) => image.key).join(", ")}`);

  const api = await connect({ baseUrl, ...readAdminSecrets() });
  const existing = new Set();
  for (const id of [demoFolderId(), ...DEMO_IMAGES.map((image) => demoMediaId(image.key))])
    if ((await api.request("GET", `/media/${id}`)).status === 200) existing.add(id);
  const result = plan(DEMO_IMAGES, existing, (image) => fs.statSync(path.join(directory, `${image.key}.jpg`)).size);
  console.log(
    `Thư mục Media "${DEMO_MEDIA_FOLDER}": ${result.folder ? "sẽ tạo" : "đã có"}. Ảnh tạo mới: ${result.create.length} (${(result.bytes / 1048576).toFixed(1)} MB); cập nhật alt/điểm lấy nét: ${result.update.length}.`,
  );
  if (!args.includes("--execute")) {
    console.log("Bản xem trước: chưa ghi gì. Thêm --execute để tải (cần người dùng đồng ý).");
    return;
  }
  const done = await execute(api, DEMO_IMAGES, directory);
  console.log(`Đã tạo ${done.created} ảnh, cập nhật ${done.updated} ảnh.`);
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
