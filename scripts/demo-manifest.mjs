// Danh sách dùng chung nhận diện dữ liệu demo/mẫu của development (P09). Bộ demo (seed-demo, P09-T01) ghi khóa vào đây;
// clean-dev-data xóa theo đúng danh sách này, check-release-content kiểm tra không còn sót.
import { SEED_NODES, nodeId } from "./seed-noi-dung.mjs";

/** Thư mục Media chứa mọi ảnh demo. */
export const DEMO_MEDIA_FOLDER = "Demo";

/** Nguồn ghi ở khối số liệu demo: số liệu là giả định để xem bố cục, không phải sự thật. */
export const DEMO_SOURCE = "Demo — chưa xác nhận";

/** Ô chờ công ty điền trong văn bản (ví dụ chính sách): `[chờ công ty: thời hạn lưu]`. */
export const PLACEHOLDER = /\[(?:chờ công ty|pending company)[^\]]*\]/i;

/** Dấu hiệu nội dung chưa phải thật trên trang công khai. */
export const MARKERS = [
  { name: "MẪU", pattern: /MẪU/ },
  { name: "SAMPLE", pattern: /\bSAMPLE\b/ },
  { name: "nguồn demo", pattern: /Demo — chưa xác nhận/ },
  { name: "ô chờ công ty", pattern: PLACEHOLDER },
];

/** Khóa node do bộ demo tạo mới (xóa được). Điền ở P09-T01. */
export const DEMO_NODE_KEYS = [];

/** Khóa node cố định mà bộ demo chỉ điền chữ (không xóa; công ty thay bằng nội dung thật). Điền ở P09-T01. */
export const DEMO_FILLED_KEYS = [];

export const demoNodeId = (key) => nodeId(`demo:${key}`);

/** Thư mục Media "Demo" (xóa thư mục là xóa mọi ảnh demo bên trong). */
export const demoMediaFolderId = () => nodeId("media:demo:folder");

/** Node "MẪU" của Phase 3–8: nội dung thử, tên bắt đầu bằng "MẪU"; node cấu trúc cố định không có tiền tố này. */
export const sampleNodes = () => SEED_NODES.filter((node) => node.nameVi.startsWith("MẪU"));

/** Mọi node có thể xóa: MẪU + demo tạo mới. */
export function deletableNodes() {
  return [
    ...sampleNodes().map((node) => ({ id: node.id, label: node.nameVi, kind: "mẫu", area: "document" })),
    ...DEMO_NODE_KEYS.map((key) => ({ id: demoNodeId(key), label: key, kind: "demo", area: "document" })),
    { id: demoMediaFolderId(), label: DEMO_MEDIA_FOLDER, kind: "media demo", area: "media" },
  ];
}

/** Tìm dấu hiệu chưa-thật trong một đoạn văn bản (HTML hoặc chữ). */
export function findMarkers(text) {
  return MARKERS.filter((marker) => marker.pattern.test(text)).map((marker) => marker.name);
}
