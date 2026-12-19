// Tham số sang trang Liên hệ (đặc tả Phase 1 mục 3.7, chốt ở Phase 7):
// need = mã nhu cầu trong danh sách cho phép; topic = khóa nội dung của không gian hoặc sự kiện. Giá trị lạ bị bỏ qua.
export const NEEDS = ["hall", "vip", "full-service", "artist", "ticket-support", "general"] as const;
export type Need = (typeof NEEDS)[number];

const TOPIC = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

export function contactPrefill(search: string): { need: Need | null; topic: string | null } {
  const query = new URLSearchParams(search);
  const need = query.get("need");
  const topic = query.get("topic");
  return {
    need: NEEDS.find((item) => item === need) ?? null,
    topic: topic && topic.length <= 80 && TOPIC.test(topic) ? topic : null,
  };
}

// Tên hiển thị của khóa nội dung trong bộ mẫu; website thật tra từ nội dung Umbraco (Phase 7).
// Dùng Map để khóa trùng thuộc tính có sẵn của object (ví dụ "constructor") không khớp nhầm.
const TOPIC_NAMES = new Map<string, { vi: string; en: string }>([
  ["hoi-truong-lon", { vi: "Hội trường lớn", en: "Grand Hall" }],
  ["phong-vip", { vi: "Phòng VIP", en: "VIP Rooms" }],
  ["quay-bar", { vi: "Quầy bar", en: "Bar" }],
  [
    "thiet-bi-nhac-cu",
    { vi: "Thiết bị & nhạc cụ", en: "Professional Sound, Lighting, LED Screens & Musical Instruments" },
  ],
  ["dem-nhac-mau", { vi: "Đêm nhạc mẫu", en: "Sample concert" }],
]);

export function topicName(topic: string | null, lang: "vi" | "en"): string | null {
  return (topic && TOPIC_NAMES.get(topic)?.[lang]) || null;
}
