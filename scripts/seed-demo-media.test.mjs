import assert from "node:assert/strict";
import test from "node:test";
import { DEMO_IMAGES } from "./demo-images.mjs";
import {
  FOLDER_TYPE_ID,
  IMAGE_TYPE_ID,
  createBody,
  demoFolderId,
  demoMediaId,
  execute,
  folderBody,
  plan,
  updateBody,
} from "./seed-demo-media.mjs";

const image = DEMO_IMAGES[0];

test("id xác định, khác nhau giữa các ảnh và khác id ảnh mẫu cũ", () => {
  assert.equal(demoMediaId(image.key), demoMediaId(image.key));
  assert.notEqual(demoMediaId(DEMO_IMAGES[0].key), demoMediaId(DEMO_IMAGES[1].key));
  assert.notEqual(demoMediaId("x"), demoFolderId());
});

test("thân tạo ảnh: thư mục Demo, loại Image, alt hai ngôn ngữ, điểm lấy nét, tệp tạm", () => {
  const body = createBody(image, "tmp-1");
  assert.equal(body.parent.id, demoFolderId());
  assert.equal(body.mediaType.id, IMAGE_TYPE_ID);
  assert.equal(body.variants[0].name, `demo-${image.key}`);
  const byAlias = Object.fromEntries(body.values.map((v) => [v.alias, v.value]));
  assert.equal(byAlias.altTextVi, image.altVi);
  assert.equal(byAlias.altTextEn, image.altEn);
  assert.deepEqual(byAlias.umbracoFile, { focalPoint: image.focal, crops: [], temporaryFileId: "tmp-1" });
});

test("thân cập nhật không có tệp tạm; thân thư mục dùng loại Folder", () => {
  assert.equal(updateBody(image).values[0].value.temporaryFileId, undefined);
  assert.equal(folderBody().mediaType.id, FOLDER_TYPE_ID);
});

test("kế hoạch tách ảnh tạo mới và cập nhật, cộng dung lượng", () => {
  const existing = new Set([demoFolderId(), demoMediaId(DEMO_IMAGES[0].key)]);
  const result = plan(DEMO_IMAGES, existing, () => 1000);
  assert.equal(result.folder, false);
  assert.equal(result.update.length, 1);
  assert.equal(result.create.length, DEMO_IMAGES.length - 1);
  assert.equal(result.bytes, 1000 * (DEMO_IMAGES.length - 1));
});

test("execute: tạo thư mục và ảnh mới, cập nhật ảnh có sẵn, lỗi thì dừng", async () => {
  const calls = [];
  const fs = await import("node:fs");
  const os = await import("node:os");
  const path = await import("node:path");
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), "demo-"));
  const two = DEMO_IMAGES.slice(0, 2);
  for (const item of two) fs.writeFileSync(path.join(dir, `${item.key}.jpg`), "x");
  const have = new Set([demoMediaId(two[1].key)]);
  const api = {
    request: async (method, url) => {
      calls.push(`${method} ${url.replace(/[0-9a-f-]{36}/, "<id>")}`);
      if (method === "GET") return { status: have.has(url.split("/").pop()) ? 200 : 404 };
      return { status: method === "PUT" ? 200 : 201 };
    },
  };
  assert.deepEqual(await execute(api, two, dir), { created: 1, updated: 1 });
  assert.ok(calls.includes("POST /temporary-file"));
  assert.ok(calls.includes("PUT /media/<id>"));
  const broken = { request: async (method) => ({ status: method === "GET" ? 404 : 500 }) };
  await assert.rejects(() => execute(broken, two, dir), /HTTP 500/);
  fs.rmSync(dir, { recursive: true });
});
