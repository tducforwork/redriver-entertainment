// Dựng cây trang mẫu cho máy phát triển: nội dung không nằm trong Git nên database mới cần bước này.
// Tạo node còn thiếu (lưu nháp); node đã có chỉ được điền template và ảnh poster còn trống. Dữ liệu thử ghi rõ “MẪU”.
// Chạy: node --use-system-ca scripts/seed-noi-dung.mjs [https://localhost:44397] [--publish]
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

export function nodeId(key) {
  const h = createHash("sha1").update(`rre:node:${key}`).digest("hex");
  return `${h.slice(0, 8)}-${h.slice(8, 12)}-5${h.slice(13, 16)}-a${h.slice(17, 20)}-${h.slice(20, 32)}`;
}

export const SITE_SETTINGS_ID = nodeId("siteSettings");

export function templateId(alias) {
  const file = new URL(
    `../src/RedRiver.Entertainment.Web/uSync/v17/Templates/${alias.toLowerCase()}.config`,
    import.meta.url,
  );
  return /<Template Key="([^"]+)"/.exec(fs.readFileSync(file, "utf8"))[1];
}

// Loại có trang công khai (trùng danh sách template).
const pageTypes = new Set([
  "homePage",
  "aboutPage",
  "spacesPage",
  "spacePage",
  "eventListPage",
  "eventPage",
  "newsListPage",
  "articlePage",
  "galleryPage",
  "albumPage",
  "contactPage",
  "policyPage",
]);

// Loại không biến thể theo ngôn ngữ.
const invariantTypes = new Set(["dataFolder", "partner", "redirectRecord"]);

export const SEED_NODES = [];

// later: liên kết tới node tạo sau, chỉ điền ở bước bổ sung khi mọi node đã có. media: ảnh mẫu cần tải trước.
function add(key, parent, type, nameVi, nameEn, options = {}) {
  const { slug, fixedRoute, poster, shared = {}, localized = {}, later = {}, media = [] } = options;
  SEED_NODES.push({
    poster,
    later,
    media,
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
const doc = (...keys) => keys.map((key) => ({ type: "document", unique: nodeId(key) }));
const image = (name, slot) => [{ key: nodeId(`pick:${slot}`), mediaKey: nodeId(`media:${name}`) }];
const richTexts = (inVi, inEn) => [richText(inVi), richText(inEn)];

// Giá trị Block List: mảng [vi, en] là trường theo ngôn ngữ, giá trị đơn dùng chung. Khóa khối ổn định giữa các lần chạy.
export function blockList(elementAlias, items) {
  const contentData = items.map((item, index) => ({
    key: nodeId(`block:${elementAlias}:${index}:${JSON.stringify(item)}`),
    contentTypeKey: typeId(elementAlias),
    values: Object.entries(item).flatMap(([alias, v]) => {
      const localized = Array.isArray(v) && (typeof v[0] === "string" || v[0]?.markup !== undefined);
      return localized
        ? [vi, en].map((culture, i) => ({ alias, culture, segment: null, value: v[i] }))
        : [{ alias, culture: null, segment: null, value: v }];
    }),
  }));
  return {
    layout: { "Umbraco.BlockList": contentData.map((block) => ({ contentKey: block.key })) },
    contentData,
    settingsData: [],
    expose: contentData.flatMap((block) =>
      [vi, en].map((culture) => ({ contentKey: block.key, culture, segment: null })),
    ),
  };
}

const sampleFact = (labelVi, labelEn, value) => ({
  label: [labelVi, labelEn],
  value: [value, value],
  source: "MẪU nguồn",
  reviewedAt: "2026-12-19 00:00:00",
});

const policyBody = [richText("MẪU — chờ văn bản đã duyệt."), richText("SAMPLE — awaiting approved text.")];

add("home", null, "homePage", "Trang chủ", "Home", {
  fixedRoute: true,
  media: ["sample-hero", "sample-about"],
  shared: {
    heroImage: image("sample-hero", "home:hero"),
    aboutImage: image("sample-about", "home:about"),
    stats: blockList("blockStat", [sampleFact("MẪU Sức chứa", "SAMPLE Capacity", "000")]),
  },
  localized: {
    brandTitle: ["Red River Entertainment", "Red River Entertainment"],
    brandSubtitle: ["MẪU — dòng phụ.", "SAMPLE — tagline."],
    aboutText: richTexts("MẪU — đoạn giới thiệu ngắn.", "SAMPLE — short introduction."),
  },
  later: { pastItems: doc("sample-article", "sample-album") },
});
page("about", "home", "aboutPage", "Giới thiệu", "About", "about", {
  shared: { stats: blockList("blockStat", [sampleFact("MẪU Sự kiện mỗi năm", "SAMPLE Events a year", "000")]) },
  localized: {
    positioning: richTexts("MẪU — đoạn định vị.", "SAMPLE — positioning."),
    capability: richTexts("MẪU — đoạn năng lực.", "SAMPLE — capabilities."),
  },
  later: { eventTypes: doc("event-type"), featuredItems: doc("sample-article", "sample-album") },
});
page("spaces", "home", "spacesPage", "Không gian & Dịch vụ", "Spaces & Services", "spaces", {
  shared: {
    services: blockList("blockServiceCard", [
      { title: ["MẪU Âm thanh, ánh sáng", "SAMPLE Sound and lighting"], text: ["MẪU — mô tả.", "SAMPLE — text."] },
      { title: ["MẪU Trang trí", "SAMPLE Decoration"], text: ["MẪU — mô tả.", "SAMPLE — text."] },
    ]),
  },
  localized: { lead: ["MẪU — đoạn dẫn.", "SAMPLE — lead."] },
});
// Hội trường lớn có đủ mọi phần; các không gian khác chỉ có mô tả ngắn để thử trạng thái thiếu dữ liệu.
function spaceContent(key) {
  const summary = ["MẪU — mô tả ngắn.", "SAMPLE — short description."];
  if (key !== "grand-hall") return { localized: { summary } };
  const amenity = (number) => ({
    title: [`MẪU Tiện ích ${number}`, `SAMPLE Highlight ${number}`],
    text: ["MẪU — mô tả.", "SAMPLE — text."],
  });
  const photo = (number) => ({
    image: image(`sample-space-${number}`, `hall:photo:${number}`),
    caption: [`MẪU Ảnh ${number}`, `SAMPLE Photo ${number}`],
  });
  const question = (number) => ({
    question: [`MẪU Câu hỏi ${number}?`, `SAMPLE Question ${number}?`],
    answer: richTexts("MẪU — trả lời.", "SAMPLE — answer."),
  });
  const gallery = blockList("blockGalleryItem", [photo(1), photo(2)]);
  const video = blockList("blockVideo", [
    { title: ["MẪU Video", "SAMPLE Video"], youtubeUrl: "https://youtu.be/aqz-KE-bpKQ" },
  ]);
  for (const list of ["contentData", "expose"]) gallery[list].push(...video[list]);
  gallery.layout["Umbraco.BlockList"].push(...video.layout["Umbraco.BlockList"]);
  return {
    media: ["sample-space-1", "sample-space-2"],
    shared: {
      ctaNeed: ["Thuê hội trường"],
      specs: blockList("blockSpec", [
        sampleFact("MẪU Sức chứa", "SAMPLE Capacity", "000"),
        sampleFact("MẪU Diện tích", "SAMPLE Area", "000 m²"),
      ]),
      amenities: blockList("blockServiceCard", [amenity(1), amenity(2), amenity(3)]),
      gallery,
      faq: blockList("blockFaq", [question(1), question(2)]),
    },
    localized: { summary, description: richTexts("MẪU — mô tả công năng.", "SAMPLE — what the hall is for.") },
    later: { eventTypes: doc("event-type") },
  };
}
for (const [key, nameVi, nameEn] of [
  ["grand-hall", "Hội trường lớn", "Grand Hall"],
  ["vip-rooms", "Phòng VIP", "VIP Rooms"],
  ["bar", "Quầy bar", "Bar"],
  ["equipment", "Thiết bị & nhạc cụ", "Equipment & Instruments"],
])
  page(key, "spaces", "spacePage", nameVi, nameEn, key, spaceContent(key));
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

add("sample-album", "gallery", "albumPage", "MẪU Album", "SAMPLE Album", {
  slug: "sample-album",
  media: ["sample-album-cover"],
  shared: {
    albumDate: "2026-03-15 00:00:00",
    coverImage: image("sample-album-cover", "album:cover"),
    gallery: blockList("blockGalleryItem", [
      { image: image("sample-album-cover", "album:photo"), caption: ["MẪU Ảnh album", "SAMPLE Album photo"] },
    ]),
  },
  localized: hero("MẪU Album", "SAMPLE Album"),
});

add("sample-event", "events", "eventPage", "MẪU Đêm nhạc", "SAMPLE Concert night", {
  slug: "sample-concert",
  poster: "sample-poster",
  shared: {
    startAt: "2027-01-16 20:00:00",
    endAt: "2027-01-16 22:00:00",
    doorsAt: "2027-01-16 19:00:00",
    venue: [{ type: "document", unique: nodeId("grand-hall") }],
    eventType: [{ type: "document", unique: nodeId("event-type") }],
    artists: [{ type: "document", unique: nodeId("artist") }],
    ticketMode: ["Không bán vé"],
    featured: true,
  },
  localized: {
    ...hero("MẪU Đêm nhạc", "SAMPLE Concert night"),
    summary: ["MẪU — dữ liệu thử bố cục.", "SAMPLE — layout test data."],
  },
});
// Mỗi sự kiện mẫu thử một tình huống của khối vé.
function addEvent(key, slug, nameVi, nameEn, startDate, shared, poster = "sample-poster") {
  add(key, "events", "eventPage", nameVi, nameEn, {
    slug,
    poster,
    shared: {
      startAt: `${startDate} 20:00:00`,
      endAt: `${startDate} 22:00:00`,
      venue: [{ type: "document", unique: nodeId("grand-hall") }],
      eventType: [{ type: "document", unique: nodeId("event-type") }],
      ...shared,
    },
    localized: {
      ...hero(nameVi, nameEn),
      summary: ["MẪU — dữ liệu thử bố cục.", "SAMPLE — layout test data."],
    },
  });
}

addEvent("sample-event-website", "sample-website", "MẪU Đặt chỗ trên website", "SAMPLE Website booking", "2027-02-20", {
  ticketMode: ["Đặt chỗ trên website"],
  showCountdown: true,
});
addEvent("sample-event-external", "sample-external", "MẪU Vé ở đơn vị khác", "SAMPLE Partner tickets", "2027-03-20", {
  ticketMode: ["Liên kết ngoài"],
  externalTicketUrl: "https://example.com/ve",
});
addEvent("sample-event-past", "sample-past", "MẪU Sự kiện đã qua", "SAMPLE Past event", "2026-03-14", {
  ticketMode: ["Không bán vé"],
  noTicketDisplay: ["Vào cửa tự do"],
  album: doc("sample-album"),
});
addEvent(
  "sample-event-bare",
  "sample-bare",
  "MẪU Sự kiện chỉ có trường bắt buộc và một cái tên rất dài để thử xuống dòng trên màn hình hẹp",
  "SAMPLE Required fields only, with a very long title to test wrapping on narrow screens",
  "2027-04-17",
  { ticketMode: ["Không bán vé"] },
  "sample-poster-bare",
);

add("sample-article", "news", "articlePage", "MẪU Bài viết", "SAMPLE Article", {
  slug: "sample-article",
  poster: "sample-poster",
  shared: { publishedOn: "2026-12-19 00:00:00", category: ["Hoạt động"] },
  localized: {
    ...hero("MẪU Bài viết", "SAMPLE Article"),
    summary: ["MẪU — mô tả ngắn.", "SAMPLE — summary."],
    body: [richText("MẪU — nội dung thử."), richText("SAMPLE — test content.")],
  },
});

// Phase 6: đủ dữ liệu để thử phân trang, bộ lọc loại, ba nhóm tin và album rỗng.
add("event-type-gala", "data-event-types", "eventType", "MẪU Tiệc", "SAMPLE Gala", {
  localized: { displayName: ["Tiệc", "Gala"] },
});
for (let n = 1; n <= 6; n++)
  addEvent(`sample-event-${n}`, `sample-event-${n}`, `MẪU Sự kiện ${n}`, `SAMPLE Event ${n}`, `2027-05-${10 + n}`, {
    ticketMode: ["Không bán vé"],
    eventType: doc(n % 2 ? "event-type-gala" : "event-type"),
  });
addEvent("sample-event-today", "sample-today", "MẪU Sự kiện trong ngày", "SAMPLE Today", "2026-12-19", {
  ticketMode: ["Không bán vé"],
});

const newsGroups = ["Hoạt động", "Sự kiện đã tổ chức", "Kiến thức tổ chức sự kiện"];
const toc = (...titles) => titles.map((title) => `<h2>${title}</h2><p>MẪU — đoạn thử.</p>`).join("");
for (let n = 1; n <= 11; n++)
  add(`sample-news-${n}`, "news", "articlePage", `MẪU Tin số ${n}`, `SAMPLE Story ${n}`, {
    slug: `sample-news-${n}`,
    poster: "sample-poster",
    shared: {
      publishedOn: `2026-11-${10 + n} 00:00:00`,
      category: [newsGroups[n % 3]],
      ...(n === 11 ? { relatedEvent: doc("sample-event-past") } : {}),
    },
    localized: {
      ...hero(`MẪU Tin số ${n}`, `SAMPLE Story ${n}`),
      summary: ["MẪU — đêm nhạc dành cho khách mời.", "SAMPLE — a concert for guests."],
      body: [
        { markup: toc("MẪU Chọn không gian", "MẪU Lên chương trình", "MẪU Đặt lịch"), blocks: null },
        { markup: toc("SAMPLE Pick a space", "SAMPLE Plan the show", "SAMPLE Book"), blocks: null },
      ],
    },
  });

add("sample-album-empty", "gallery", "albumPage", "MẪU Album rỗng", "SAMPLE Empty album", {
  slug: "sample-album-empty",
  media: ["sample-album-cover"],
  shared: { albumDate: "2026-01-01 00:00:00", coverImage: image("sample-album-cover", "album-empty:cover") },
  localized: hero("MẪU Album rỗng", "SAMPLE Empty album"),
});

add("siteSettings", null, "siteSettings", "Cấu hình website", "Website settings", {
  shared: { brandName: "Red River Entertainment" },
});

export const plan = (existingIds) => SEED_NODES.filter((node) => !existingIds.has(node.id));

// Gồm cả trường "later": giá trị đầy đủ của node mẫu.
export function valuesFor(node) {
  return toValues(node, { ...node.shared, ...node.later });
}

function toValues(node, shared) {
  const value = (alias, culture, v) => ({ alias, culture, segment: null, value: v });
  const values = Object.entries(shared).map(([alias, v]) => value(alias, null, v));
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
    template: pageTypes.has(node.type) ? { id: templateId(node.type) } : null,
    values: toValues(node, node.shared),
    variants: invariantTypes.has(node.type)
      ? [variant(null, node.nameVi)]
      : [variant(vi, node.nameVi), variant(en, node.nameEn)],
  };
}

// Điền template cho node tạo từ trước Phase 4; trả null khi đã có.
export function withTemplate(document, id) {
  return document.template ? null : { ...document, template: { id } };
}

const isEmpty = (v) => v === undefined || v === null || v === "" || (Array.isArray(v) && v.length === 0);

// Chỉ điền trường còn trống, không sửa giá trị đã có; null khi không thiếu gì.
export function fillEmpty(document, node) {
  const same = (a, b) => a.alias === b.alias && (a.culture ?? null) === (b.culture ?? null);
  const missing = valuesFor(node).filter((v) => !document.values.some((x) => same(x, v) && !isEmpty(x.value)));
  if (missing.length === 0) return null;
  const kept = document.values.filter((x) => !missing.some((v) => same(x, v)));
  return { ...document, values: [...kept, ...missing] };
}

// Loại media "Image" có sẵn của Umbraco.
const imageMediaType = "cc07b313-0843-4aa8-bbda-871c8da728c8";

async function ensureImage(api, name) {
  const id = nodeId(`media:${name}`);
  if ((await api.request("GET", `/media/${id}`)).status === 200) return id;
  const temporary = nodeId(`temporary:${name}:${Date.now()}`);
  const source = new URL("../docs/phase-1/prototype/assets/img/san-khau-bieu-dien.jpg", import.meta.url);
  const form = new FormData();
  form.set("Id", temporary);
  form.set("File", new Blob([fs.readFileSync(source)], { type: "image/jpeg" }), `${name}.jpg`);
  const upload = await api.request("POST", "/temporary-file", form);
  if (upload.status !== 201) throw new Error(`Không tải được ảnh mẫu: HTTP ${upload.status}`);
  const created = await api.request("POST", "/media", {
    id,
    parent: null,
    mediaType: { id: imageMediaType },
    values: [{ alias: "umbracoFile", culture: null, segment: null, value: { temporaryFileId: temporary } }],
    variants: [{ culture: null, segment: null, name: `MẪU ${name}` }],
  });
  if (created.status !== 201) throw new Error(`Không tạo được ảnh mẫu: HTTP ${created.status}`);
  return id;
}

async function publish(api, node) {
  const cultures = invariantTypes.has(node.type) ? [null] : [vi, en];
  const response = await api.request("PUT", `/document/${node.id}/publish`, {
    publishSchedules: cultures.map((culture) => ({ culture })),
  });
  if (response.status !== 200)
    throw new Error(`Không xuất bản được ${node.nameVi}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
}

// Node đã có: chỉ điền template, ảnh và trường còn trống, không sửa giá trị biên tập viên đã nhập.
export async function completeSeeded(api) {
  let changed = 0;
  for (const node of SEED_NODES.filter((item) => pageTypes.has(item.type))) {
    const current = await api.request("GET", `/document/${node.id}`);
    if (current.status !== 200) continue;
    let body = withTemplate(current.data, templateId(node.type));
    for (const name of node.media) await ensureImage(api, name);
    body = fillEmpty(body ?? current.data, node) ?? body;
    const slot = node.type === "articlePage" ? "coverImage" : "posterImage";
    const filled = (body ?? current.data).values;
    if (node.poster && !filled.some((v) => v.alias === slot && v.value?.length)) {
      const mediaKey = await ensureImage(api, node.poster);
      const value = [{ key: nodeId(`pick:${node.id}`), mediaKey }];
      body = {
        ...(body ?? current.data),
        values: [...filled.filter((v) => v.alias !== slot), { alias: slot, culture: null, segment: null, value }],
      };
    }
    if (!body) continue;
    const response = await api.request("PUT", `/document/${node.id}`, {
      template: body.template,
      values: body.values,
      variants: body.variants,
    });
    if (response.status !== 200)
      throw new Error(`Không cập nhật được ${node.nameVi}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
    // Website đọc bản đã xuất bản: xuất bản lại để template có hiệu lực, trừ khi đang có bản nháp của người khác.
    if (current.data.variants.every((variant) => variant.state === "Published")) await publish(api, node);
    changed++;
  }
  return changed;
}

// Xuất bản cây mẫu trên máy local; node đã xuất bản (kể cả đang có bản nháp) giữ nguyên.
export async function publishSeeded(api) {
  let count = 0;
  for (const node of SEED_NODES.filter((item) => item.type !== "partner")) {
    const current = await api.request("GET", `/document/${node.id}`);
    if (current.status !== 200 || current.data.isTrashed) continue;
    if (!current.data.variants.every((variant) => variant.state === "Draft")) continue;
    await publish(api, node);
    count++;
  }
  return count;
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
    for (const name of node.media) await ensureImage(api, name);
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
  const args = process.argv.slice(2);
  const baseUrl = args.find((arg) => !arg.startsWith("--")) ?? "https://localhost:44397";
  const api = await connect({ baseUrl, ...readAdminSecrets() });
  console.log(`seed-noi-dung: tạo ${await seed(api)} node, bỏ qua phần đã có.`);
  console.log(`seed-noi-dung: khóa Cấu hình website cho ${await lockSettings(api)} nhóm.`);
  console.log(`seed-noi-dung: điền chỗ trống cho ${await completeSeeded(api)} node.`);
  if (args.includes("--publish")) console.log(`seed-noi-dung: xuất bản ${await publishSeeded(api)} node.`);
}
