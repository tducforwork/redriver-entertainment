// Dựng cây trang mẫu cho máy phát triển: nội dung không nằm trong Git nên database mới cần bước này.
// Chỉ tạo node còn thiếu (lưu nháp), không sửa node đã có. Dữ liệu thử ghi rõ “MẪU”.
// Chạy: node --use-system-ca scripts/seed-noi-dung.mjs [https://localhost:44397]
import { createHash } from "node:crypto";
import fs from "node:fs";
import { fileURLToPath } from "node:url";
import { connect, readAdminSecrets } from "./management-api.mjs";

const vi = "vi-VN";
const en = "en-US";

export function typeId(alias) {
  const file = new URL(
    `../src/RedRiver.Entertainment.Web/uSync/v17/ContentTypes/${alias.toLowerCase()}.config`,
    import.meta.url,
  );
  return /<ContentType Key="([^"]+)"/.exec(fs.readFileSync(file, "utf8"))[1];
}

function nodeId(key) {
  const h = createHash("sha1").update(`rre:node:${key}`).digest("hex");
  return `${h.slice(0, 8)}-${h.slice(8, 12)}-5${h.slice(13, 16)}-a${h.slice(17, 20)}-${h.slice(20, 32)}`;
}

export const SITE_SETTINGS_ID = nodeId("siteSettings");

// Loại không biến thể theo ngôn ngữ.
const invariantTypes = new Set(["dataFolder", "partner", "redirectRecord"]);

export const SEED_NODES = [];

function add(key, parent, type, nameVi, nameEn, { slug, fixedRoute, shared = {}, localized = {} } = {}) {
  SEED_NODES.push({
    id: nodeId(key),
    parentId: parent ? nodeId(parent) : null,
    type,
    nameVi,
    nameEn,
    slug,
    fixedRoute,
    shared,
    localized,
  });
}

const richText = (text) => ({ markup: `<p>${text}</p>`, blocks: null });
const hero = (titleVi, titleEn) => ({ heroTitle: [titleVi, titleEn] });
const page = (key, parent, type, nameVi, nameEn, slug, extra = {}) =>
  add(key, parent, type, nameVi, nameEn, {
    slug,
    fixedRoute: true,
    ...extra,
    localized: { ...hero(nameVi, nameEn), ...extra.localized },
  });
const policyBody = [richText("MẪU — chờ văn bản đã duyệt."), richText("SAMPLE — awaiting approved text.")];

add("home", null, "homePage", "Trang chủ", "Home", {
  fixedRoute: true,
  localized: { brandTitle: ["Red River Entertainment", "Red River Entertainment"] },
});
page("about", "home", "aboutPage", "Giới thiệu", "About", "about");
page("spaces", "home", "spacesPage", "Không gian & Dịch vụ", "Spaces & Services", "spaces");
for (const [key, nameVi, nameEn] of [
  ["grand-hall", "Hội trường lớn", "Grand Hall"],
  ["vip-rooms", "Phòng VIP", "VIP Rooms"],
  ["bar", "Quầy bar", "Bar"],
  ["equipment", "Thiết bị & nhạc cụ", "Equipment & Instruments"],
])
  page(key, "spaces", "spacePage", nameVi, nameEn, key, {
    localized: { summary: ["MẪU — mô tả ngắn.", "SAMPLE — short description."] },
  });
page("events", "home", "eventListPage", "Sự kiện", "Events", "events");
page("news", "home", "newsListPage", "Tin tức", "News", "news");
page("gallery", "home", "galleryPage", "Thư viện ảnh", "Gallery", "gallery");
page("contact", "home", "contactPage", "Liên hệ", "Contact", "contact");
for (const [key, nameVi, nameEn] of [
  ["privacy", "Chính sách bảo mật", "Privacy policy"],
  ["terms", "Điều khoản sử dụng", "Terms of use"],
])
  page(key, "home", "policyPage", nameVi, nameEn, key, {
    shared: { updatedOn: "2026-12-19 00:00:00" },
    localized: { body: policyBody },
  });

add("data", null, "dataFolder", "Dữ liệu dùng chung", "Shared data");
for (const [key, name] of [
  ["data-locations", "Địa điểm"],
  ["data-partners", "Đối tác"],
  ["data-artists", "Nghệ sĩ, khách mời"],
  ["data-event-types", "Loại sự kiện"],
  ["data-redirects", "Chuyển hướng"],
])
  add(key, "data", "dataFolder", name, name);
add("location", "data-locations", "location", "MẪU Địa điểm", "SAMPLE Venue", {
  localized: { address: ["MẪU — chờ xác nhận địa chỉ.", "SAMPLE — address awaiting confirmation."] },
});
add("partner", "data-partners", "partner", "MẪU Đối tác chưa được công bố", "SAMPLE Partner", {
  shared: { publishAllowed: false },
});
add("artist", "data-artists", "artist", "MẪU Nghệ sĩ", "SAMPLE Artist");
add("event-type", "data-event-types", "eventType", "MẪU Concert", "SAMPLE Concert", {
  localized: { displayName: ["Concert", "Concert"] },
});

add("sample-event", "events", "eventPage", "MẪU Đêm nhạc", "SAMPLE Concert night", {
  slug: "sample-concert",
  shared: {
    startAt: "2027-01-16 20:00:00",
    endAt: "2027-01-16 22:00:00",
    doorsAt: "2027-01-16 19:00:00",
    venue: [{ type: "document", unique: nodeId("grand-hall") }],
    eventType: [{ type: "document", unique: nodeId("event-type") }],
    artists: [{ type: "document", unique: nodeId("artist") }],
    ticketMode: ["Không bán vé"],
  },
  localized: {
    ...hero("MẪU Đêm nhạc", "SAMPLE Concert night"),
    summary: ["MẪU — dữ liệu thử bố cục.", "SAMPLE — layout test data."],
  },
});
add("sample-article", "news", "articlePage", "MẪU Bài viết", "SAMPLE Article", {
  slug: "sample-article",
  shared: { publishedOn: "2026-12-19 00:00:00", category: ["Hoạt động"] },
  localized: {
    ...hero("MẪU Bài viết", "SAMPLE Article"),
    summary: ["MẪU — mô tả ngắn.", "SAMPLE — summary."],
    body: [richText("MẪU — nội dung thử."), richText("SAMPLE — test content.")],
  },
});

add("siteSettings", null, "siteSettings", "Cấu hình website", "Website settings", {
  shared: { brandName: "Red River Entertainment" },
});

export const plan = (existingIds) => SEED_NODES.filter((node) => !existingIds.has(node.id));

export function valuesFor(node) {
  const value = (alias, culture, v) => ({ alias, culture, segment: null, value: v });
  const values = Object.entries(node.shared).map(([alias, v]) => value(alias, null, v));
  for (const [alias, [inVi, inEn]] of Object.entries(node.localized))
    values.push(value(alias, vi, inVi), value(alias, en, inEn));
  if (node.slug) values.push(value("umbracoUrlName", vi, node.slug), value("umbracoUrlName", en, node.slug));
  return values;
}

export function bodyFor(node) {
  const variant = (culture, name) => ({ culture, segment: null, name });
  return {
    id: node.id,
    parent: node.parentId ? { id: node.parentId } : null,
    documentType: { id: typeId(node.type) },
    template: null,
    values: valuesFor(node),
    variants: invariantTypes.has(node.type)
      ? [variant(null, node.nameVi)]
      : [variant(vi, node.nameVi), variant(en, node.nameEn)],
  };
}

const readOnly = ["Umb.Document.Read", "Umb.Document.PropertyValue.Read"];

// Quyền theo node: trả nhóm đã thêm quyền chỉ đọc, hoặc null khi đã có.
export function withReadOnly(group, documentId) {
  if (group.permissions.some((p) => p.document?.id === documentId)) return null;
  const entry = { $type: "DocumentPermissionPresentationModel", document: { id: documentId }, verbs: readOnly };
  return { ...group, permissions: [...group.permissions, entry] };
}

// Biên tập viên và Người duyệt không sửa được “Cấu hình website”.
export async function lockSettings(api) {
  const list = await api.request("GET", "/user-group?take=100");
  let changed = 0;
  for (const alias of ["rrEditor", "rrReviewer"]) {
    const group = list.data.items.find((item) => item.alias === alias);
    if (!group) throw new Error(`Chưa có nhóm ${alias}; khởi động website để migration tạo nhóm.`);
    const locked = withReadOnly(group, SITE_SETTINGS_ID);
    if (!locked) continue;
    const response = await api.request("PUT", `/user-group/${group.id}`, locked);
    if (response.status !== 200) throw new Error(`Không đặt được quyền cho ${alias}: HTTP ${response.status}`);
    changed++;
  }
  return changed;
}

export async function seed(api) {
  const existing = new Set();
  for (const node of SEED_NODES)
    if ((await api.request("GET", `/document/${node.id}`)).status === 200) existing.add(node.id);
  const missing = plan(existing);
  for (const node of missing) {
    const response = await api.request("POST", "/document", bodyFor(node));
    if (response.status !== 201)
      throw new Error(`Không tạo được ${node.nameVi}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
  }

  const home = SEED_NODES[0];
  if (missing.includes(home)) {
    const domains = [
      { domainName: "/vi", isoCode: vi },
      { domainName: "/en", isoCode: en },
    ];
    const response = await api.request("PUT", `/document/${home.id}/domains`, { defaultIsoCode: null, domains });
    if (response.status !== 200) throw new Error(`Không gắn được /vi, /en: HTTP ${response.status}`);
  }
  return missing.length;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const baseUrl = process.argv[2] ?? "https://localhost:44397";
  const api = await connect({ baseUrl, ...readAdminSecrets() });
  console.log(`seed-noi-dung: tạo ${await seed(api)} node, bỏ qua phần đã có.`);
  console.log(`seed-noi-dung: khóa Cấu hình website cho ${await lockSettings(api)} nhóm.`);
}
