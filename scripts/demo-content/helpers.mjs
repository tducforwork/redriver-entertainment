// Hàm dựng giá trị nội dung cho bộ demo (P09-T01). Cùng dạng giá trị với scripts/seed-noi-dung.mjs.
import { DEMO_SOURCE, demoNodeId } from "../demo-manifest.mjs";
import { demoMediaId } from "../seed-demo-media.mjs";
import { blockList, nodeId } from "../seed-noi-dung.mjs";

export { blockList, nodeId };

/** Ô rich text [vi, en]. */
export const rich = (vi, en) => [vi, en].map((html) => ({ markup: html, blocks: null }));

/** Ô media picker trỏ tới ảnh demo; slot làm khóa xác định cho từng ô. */
export const pick = (imageKey, slot) => [{ key: nodeId(`pick:demo:${slot}`), mediaKey: demoMediaId(imageKey) }];

/** Ô node picker. Khóa bắt đầu bằng "fixed:" là node cấu trúc cố định (khóa của seed-noi-dung), còn lại là node demo. */
export const docs = (...keys) =>
  keys.map((key) => ({ type: "document", unique: key.startsWith("fixed:") ? nodeId(key.slice(6)) : demoNodeId(key) }));

/** Khối số liệu/thông số: nguồn ghi rõ là demo. */
export const fact = (labelVi, labelEn, valueVi, valueEn = valueVi) => ({
  label: [labelVi, labelEn],
  value: [valueVi, valueEn],
  source: DEMO_SOURCE,
  reviewedAt: "2026-12-21 00:00:00",
});

export const para = (...texts) => texts.map((text) => `<p>${text}</p>`).join("");
export const section = (heading, ...texts) => `<h2>${heading}</h2>${para(...texts)}`;

import { demoImage } from "../demo-images.mjs";

/** Mục thư viện ảnh: ảnh demo kèm chú thích VI/EN lấy từ bảng ảnh. */
export const photo = (imageKey, slot) => {
  const image = demoImage(imageKey);
  return { image: pick(imageKey, slot), caption: [image.captionVi, image.captionEn] };
};

/** Mục hỏi đáp. */
export const qa = (questionVi, questionEn, answerVi, answerEn) => ({
  question: [questionVi, questionEn],
  answer: rich(para(answerVi), para(answerEn)),
});

/** Node demo tạo mới. parent: khóa node demo, hoặc "fixed:<khóa>" cho node cấu trúc cố định. */
const AGE_LIMITS = { "Từ 12 tuổi": ["Từ 12 tuổi", "From age 12"], "Mọi lứa tuổi": ["Mọi lứa tuổi", "All ages"] };

export const make = (key, parent, type, nameVi, nameEn, slug, { shared: allShared = {}, localized = {} } = {}) => {
  // "ageLimit" là ô theo ngôn ngữ: đổi giá trị đơn thành cặp [vi, en].
  const { ageLimit, ...shared } = allShared;
  if (ageLimit) localized = { ageLimit: AGE_LIMITS[ageLimit], ...localized };
  return {
    key,
    parent,
    type,
    nameVi,
    nameEn,
    slug,
    shared,
    localized: {
      ...(["eventPage", "articlePage", "albumPage"].includes(type) ? { heroTitle: [nameVi, nameEn] } : {}),
      ...localized,
    },
  };
};
