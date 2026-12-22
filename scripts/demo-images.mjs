// Bảng ảnh demo (P09-T02): nguồn, văn bản thay thế VI/EN, chú thích, điểm lấy nét. Dữ liệu nằm ở demo-images.json
// (cũng được prepare-demo-images.ps1 đọc). Ảnh gốc ở ngoài Git; chỉ dùng ở development (DL-23 chưa có).
import fs from "node:fs";

export const DEMO_IMAGES = JSON.parse(fs.readFileSync(new URL("./demo-images.json", import.meta.url), "utf8"));

export const SOURCE_ROOT = "C:/asp/redriver-entertainment-du-lieu-cu";

export const demoImage = (key) => {
  const image = DEMO_IMAGES.find((entry) => entry.key === key);
  if (!image) throw new Error(`Không có ảnh demo ${key}`);
  return image;
};

/** Tên tệp Media: có tiền tố để nhận ra ảnh demo trong Media Library. */
export const mediaName = (key) => `demo-${key}`;

/** Lỗi của bảng ảnh (mảng rỗng là hợp lệ). */
export function validate(images) {
  const problems = [];
  const keys = new Set();
  for (const image of images) {
    if (keys.has(image.key)) problems.push(`${image.key}: khóa trùng`);
    keys.add(image.key);
    if (!/^[a-z0-9-]+$/.test(image.key)) problems.push(`${image.key}: khóa chỉ gồm a-z, 0-9, gạch nối`);
    for (const field of ["altVi", "altEn", "captionVi", "captionEn"]) {
      if (!image[field]?.trim()) problems.push(`${image.key}: thiếu ${field}`);
    }
    for (const field of ["altVi", "altEn"]) {
      if (image[field] && image[field].length > 125) problems.push(`${image.key}: ${field} dài hơn 125 ký tự`);
    }
    const { left, top } = image.focal ?? {};
    if (!(left >= 0 && left <= 1 && top >= 0 && top <= 1)) problems.push(`${image.key}: điểm lấy nét ngoài [0,1]`);
    if (!/^[\w./-]+$/.test(image.source ?? "") || image.source.includes(".."))
      problems.push(`${image.key}: đường dẫn nguồn không hợp lệ`);
  }
  return problems;
}

/** Thiếu tệp nguồn (bỏ qua khi thư mục dữ liệu cũ không có trên máy, ví dụ CI). */
export function missingSources(images, root = SOURCE_ROOT) {
  if (!fs.existsSync(root)) return [];
  return images.filter((image) => !fs.existsSync(`${root}/${image.source}`)).map((image) => image.key);
}
