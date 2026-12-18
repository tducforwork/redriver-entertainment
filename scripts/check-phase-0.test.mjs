import { test } from "node:test";
import assert from "node:assert/strict";
import {
  parseTables,
  normalizeOldUrl,
  checkRouteCoverage,
  checkGlossary,
  checkRedirects,
  checkRequests,
  scanPersonalData,
} from "./check-phase-0.mjs";

const ROUTES = [
  "/",
  "/about",
  "/spaces",
  "/spaces/{slug}",
  "/events",
  "/events/{slug}",
  "/news",
  "/news/{slug}",
  "/gallery",
  "/gallery/{slug}",
  "/contact",
  "/privacy",
  "/terms",
];

const MATRIX_HEAD = "## 2. Trang cố định\n\n| #   | Trang | URL | Nguồn nội dung |\n| --- | --- | --- | --- |\n";

function matrix({ drop = "" } = {}) {
  const urls = ROUTES.filter((r) => r !== drop).map((r) => r.replace("/spaces/{slug}", "/spaces/grand-hall"));
  return MATRIX_HEAD + urls.map((u, i) => `| ${i + 1} | Trang ${i} | \`${u}\` | RE/x |`).join("\n") + "\n";
}

const GLOSSARY_HEAD = "### 3.4. Thuật ngữ\n\n| Tiếng Việt | Tiếng Anh (đề xuất) | Ghi chú |\n| --- | --- | --- |\n";
const MENU = [
  ["Giới thiệu", "About"],
  ["Không gian & Dịch vụ", "Spaces & Services"],
  ["Sự kiện", "Events"],
  ["Tin tức", "News"],
  ["Thư viện ảnh", "Gallery"],
  ["Liên hệ", "Contact"],
];
const TICKET = [
  ["Sắp mở bán", "On sale soon"],
  ["Đang mở đặt chỗ", "Booking open"],
  ["Hết vé", "Sold out"],
  ["Đã diễn ra", "Past event"],
  ["Không bán vé", "Free entry"],
];
function glossary({ dropHetVe = false, emptyEn = false } = {}) {
  const rows = [
    ...MENU.map(([vi, en]) => `| ${vi} | ${en} | |`),
    ...TICKET.filter(([vi]) => !(dropHetVe && vi === "Hết vé")).map(([vi, en]) => `| ${vi} | ${en} | Trạng thái vé |`),
    `| Hội trường lớn | ${emptyEn ? "" : "Grand Hall"} | |`,
    "| Tiệc cưới | Weddings | Loại sự kiện |",
  ];
  return GLOSSARY_HEAD + rows.join("\n") + "\n";
}

const REDIR_HEAD = "| URL cũ | Kết quả | URL mới | Ghi chú |\n| - | - | - | - |\n";

const APPROVERS = ["Nội dung", "Thiết kế", "Bản dịch tiếng Anh", "Thương hiệu và logo"];
function requests({ code = "DL-01", approvers = APPROVERS } = {}) {
  return (
    "## Danh sách\n\n| Mã | Dữ liệu cần | Dùng cho | Người phụ trách | Hạn cần | Trạng thái |\n| - | - | - | - | - | - |\n" +
    `| ${code} | Logo | TR-01 | Chưa giao | — | Chưa gửi |\n\n` +
    "## Đầu mối duyệt\n\n| Hạng mục | Người duyệt | Trạng thái |\n| - | - | - |\n" +
    approvers.map((a) => `| ${a} | Chưa giao | Chưa giao |`).join("\n") +
    "\n"
  );
}

test("parseTables tách ô có \\| và báo dòng lệch cột", () => {
  const t = parseTables("## A\n\n| X | Y |\n| - | - |\n| a \\| b | c |\n| d |\n");
  assert.equal(t[0].heading, "A");
  assert.deepEqual(t[0].headers, ["X", "Y"]);
  assert.deepEqual(t[0].rows[0].cells, ["a | b", "c"]);
  assert.equal(t[0].rows[0].line, 5);
  assert.equal(t[0].rows[1].cells.length, 1);
});

test("normalizeOldUrl gộp biến thể", () => {
  for (const u of [
    "http://www.redriver-entertainment.com.vn/intro/dich-vu.services/",
    "https://redriver-entertainment.com.vn/intro/dich-vu.services",
    "/intro/dich-vu.services",
  ])
    assert.equal(normalizeOldUrl(u), "/intro/dich-vu.services");
  assert.equal(normalizeOldUrl("http://redriver-entertainment.com.vn/"), "/");
  assert.equal(normalizeOldUrl("http://redriver-entertainment.com.vn"), "/");
  assert.equal(normalizeOldUrl("http://x.vn/article/%C4%91i"), "/article/đi");
});

test("checkRouteCoverage: thiếu /gallery → lỗi nêu đường dẫn", () => {
  assert.ok(checkRouteCoverage(matrix({ drop: "/gallery" })).some((e) => e.includes("/gallery")));
});

test("checkRouteCoverage: /spaces/{slug} được phủ bởi /spaces/grand-hall; đủ 13 → []", () => {
  assert.deepEqual(checkRouteCoverage(matrix()), []);
  assert.ok(checkRouteCoverage("# Không bảng\n").length > 0);
});

test("checkGlossary: thiếu 'Hết vé' → lỗi; tiếng Anh trống → lỗi; đủ 6 menu + 5 trạng thái vé → []", () => {
  assert.ok(checkGlossary(glossary({ dropHetVe: true })).some((e) => e.includes("Hết vé")));
  assert.ok(checkGlossary(glossary({ emptyEn: true })).length > 0);
  assert.deepEqual(checkGlossary(glossary()), []);
});

test("checkRedirects: 301 trỏ '/en/about' → lỗi; URL cũ trùng → lỗi", () => {
  assert.equal(checkRedirects(REDIR_HEAD + "| /intro/gioi-thieu.introduce | 301 | /en/about | — |\n").length, 1);
  assert.equal(checkRedirects(REDIR_HEAD + "| /login | 410 | — | — |\n| /login/ | 410 | — | — |\n").length, 1);
  assert.equal(checkRedirects(REDIR_HEAD + "| /login | 302 | — | — |\n").length, 1);
});

test("checkRedirects: oldUrls có 'http://www.redriver-entertainment.com.vn/login/' mà bảng có '/login' → []", () => {
  assert.deepEqual(
    checkRedirects(REDIR_HEAD + "| /login | 410 | — | — |\n", ["http://www.redriver-entertainment.com.vn/login/"]),
    [],
  );
});

test("checkRedirects: oldUrls có URL chưa có dòng → lỗi nêu URL", () => {
  const errs = checkRedirects(REDIR_HEAD + "| /login | 410 | — | — |\n", [
    "http://redriver-entertainment.com.vn/intro/tin-tuc.news",
  ]);
  assert.equal(errs.length, 1);
  assert.ok(errs[0].includes("/intro/tin-tuc.news"));
});

test("checkRequests: Mã 'DL-1' → lỗi; thiếu hạng mục 'Bản dịch tiếng Anh' ở Đầu mối duyệt → lỗi", () => {
  assert.deepEqual(checkRequests(requests()), []);
  assert.equal(checkRequests(requests({ code: "DL-1" })).length, 1);
  const errs = checkRequests(requests({ approvers: APPROVERS.filter((a) => a !== "Bản dịch tiếng Anh") }));
  assert.ok(errs.some((e) => e.includes("Bản dịch tiếng Anh")));
});

test("scanPersonalData: '0912 345 678', '+84 912.345.678', 'a@gmail.com' → 3 lỗi; '1900 1234', 'info@redriver.vn' → []", () => {
  assert.equal(scanPersonalData("gọi 0912 345 678\nhoặc +84 912.345.678\nmail a@gmail.com\n").length, 3);
  assert.deepEqual(scanPersonalData("hotline 1900 1234, info@redriver.vn, ngày 20/02/2025\n"), []);
});

test("checkRedirects: ô bọc `code` vẫn được đọc", () => {
  assert.deepEqual(
    checkRedirects(REDIR_HEAD + "| `/intro/gioi-thieu.introduce` | 301 | `/vi/about` | — |\n", [
      "http://redriver-entertainment.com.vn/intro/gioi-thieu.introduce",
    ]),
    [],
  );
});
