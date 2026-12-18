// Kiểm tra tài liệu Phase 0 theo đặc tả docs/superpowers/specs/2026-12-18-phase-0-kiem-ke-design.md mục 3.3–3.5.
// Dùng: node scripts/check-phase-0.mjs [--only <file>] [--url-list <đường dẫn url-cu.txt>]
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const DOCS_DIR = path.join(path.dirname(fileURLToPath(import.meta.url)), "..", "docs", "phase-0");

export const ROUTES = [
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
const MENU = ["Giới thiệu", "Không gian & Dịch vụ", "Sự kiện", "Tin tức", "Thư viện ảnh", "Liên hệ"];
const TICKET_STATUSES = ["Sắp mở bán", "Đang mở đặt chỗ", "Hết vé", "Đã diễn ra", "Không bán vé"];
const APPROVAL_AREAS = ["Nội dung", "Thiết kế", "Bản dịch tiếng Anh", "Thương hiệu và logo"];

const COLS = {
  matrix: [
    "Mã",
    "Trang",
    "Loại",
    "URL vi",
    "URL en",
    "Section chính",
    "Ảnh cần",
    "Nguồn nội dung",
    "Người xác nhận",
    "Trạng thái",
  ],
  pages: ["Mã nguồn", "Trang/bài cũ", "Ngày xuất bản", "Phân loại", "Dùng cho", "Ghi chú"],
  images: ["Số", "Trang", "Mô tả", "Đánh giá", "Ghi chú"],
  glossary: ["Nhóm", "Tiếng Việt", "Tiếng Anh đề xuất", "Trạng thái"],
  facts: ["Mục", "Giá trị trên website cũ", "Nguồn", "Xác nhận", "Người, ngày xác nhận", "Ghi chú"],
  redirects: ["URL cũ", "Kết quả", "URL mới", "Ghi chú"],
  requests: ["Mã", "Dữ liệu cần", "Dùng cho", "Người phụ trách", "Hạn cần", "Trạng thái"],
  approvers: ["Hạng mục", "Người duyệt", "Trạng thái"],
};

const VALUES = {
  loai: ["Cố định", "Động — mẫu", "Hệ thống"],
  matrixStatus: ["Chờ dữ liệu", "Có nháp", "Chờ duyệt", "Đã duyệt"],
  phanLoai: ["Giữ", "Viết lại", "Gộp", "Loại bỏ"],
  danhGia: ["Dùng được", "Cần chỉnh", "Cần chụp lại", "Không dùng"],
  nhom: ["Menu", "Không gian", "Loại sự kiện", "Trạng thái vé", "Khác"],
  glossaryStatus: ["Đề xuất", "Đã duyệt"],
  xacNhan: ["Đã xác nhận", "Chưa xác nhận", "Mâu thuẫn", "Thiếu"],
  ketQua: ["301", "410", "404"],
  requestStatus: ["Chưa gửi", "Đã gửi", "Đã nhận", "Không cần"],
};

const MOBILE = /(?:\+84|\b0)[\s.]?[35789](?:[\s.]?\d){8}\b/g;
const FREE_MAIL = /[\w.+-]+@(?:gmail\.com|yahoo\.[a-z.]+|hotmail\.com|outlook\.com)/gi;

const empty = (v) => v === undefined || v.trim() === "" || v.trim() === "—";

function splitRow(line) {
  let s = line.trim();
  if (s.startsWith("|")) s = s.slice(1);
  if (s.endsWith("|") && !s.endsWith("\\|")) s = s.slice(0, -1);
  return s.split(/(?<!\\)\|/).map((c) => c.replace(/\\\|/g, "|").trim());
}

export function parseTables(md) {
  const lines = md.split(/\r?\n/);
  const tables = [];
  let heading = "";
  let current = null;
  for (let i = 0; i < lines.length; i++) {
    const line = lines[i];
    const h = /^#{1,6}\s+(.*)$/.exec(line);
    if (h) {
      heading = h[1].trim();
      current = null;
      continue;
    }
    if (!line.trim().startsWith("|")) {
      current = null;
      continue;
    }
    const cells = splitRow(line);
    if (!current) {
      current = { heading, headers: cells, rows: [] };
      tables.push(current);
      continue;
    }
    if (cells.every((c) => /^:?-+:?$/.test(c))) continue;
    current.rows.push({ line: i + 1, cells });
  }
  return tables;
}

const sameCols = (a, b) => a.length === b.length && a.every((v, i) => v === b[i]);
const findTables = (md, cols) => parseTables(md).filter((t) => sameCols(t.headers, cols));

function rowsOf(tables, cols, errors) {
  const out = [];
  for (const t of tables)
    for (const r of t.rows) {
      if (r.cells.length !== cols.length) {
        errors.push(`dòng ${r.line}: có ${r.cells.length} ô, cần ${cols.length}`);
        continue;
      }
      out.push({ line: r.line, ...Object.fromEntries(cols.map((c, i) => [c, r.cells[i]])) });
    }
  return out;
}

function requireTable(md, cols, name, errors) {
  const tables = findTables(md, cols);
  if (!tables.length) errors.push(`không có bảng ${name} (cột: ${cols.join(" | ")})`);
  return rowsOf(tables, cols, errors);
}

function oneOf(row, col, allowed, errors) {
  if (!allowed.includes(row[col]))
    errors.push(`dòng ${row.line}: ${col} “${row[col]}” không thuộc {${allowed.join(", ")}}`);
}

export function normalizeOldUrl(url) {
  let p = url.trim().replace(/^[a-z]+:\/\/[^/]+/i, "");
  if (!p.startsWith("/")) p = "/" + p;
  p = p.replace(/[?#].*$/, "");
  try {
    p = decodeURIComponent(p);
  } catch {
    /* giữ nguyên khi chuỗi % hỏng */
  }
  if (p.length > 1) p = p.replace(/\/+$/, "");
  return p || "/";
}

export function checkMatrix(md) {
  const errors = [];
  const rows = requireTable(md, COLS.matrix, "ma trận", errors);
  for (const r of rows) {
    oneOf(r, "Loại", VALUES.loai, errors);
    oneOf(r, "Trạng thái", VALUES.matrixStatus, errors);
    for (const c of ["Mã", "Trang", "Nguồn nội dung", "Người xác nhận"])
      if (empty(r[c])) errors.push(`dòng ${r.line}: thiếu ${c}`);
  }
  const vi = new Set(rows.map((r) => r["URL vi"]));
  const en = new Set(rows.map((r) => r["URL en"]));
  for (const route of ROUTES) {
    const v = route === "/" ? "/vi/" : `/vi${route}`;
    const e = route === "/" ? "/en/" : `/en${route}`;
    if (!vi.has(v)) errors.push(`thiếu dòng có URL vi ${v}`);
    if (!en.has(e)) errors.push(`thiếu dòng có URL en ${e}`);
  }
  return errors;
}

export function checkInventory(md) {
  const errors = [];
  for (const r of requireTable(md, COLS.pages, "kiểm kê trang/bài", errors)) {
    oneOf(r, "Phân loại", VALUES.phanLoai, errors);
    if (!/^(\d{2}\/\d{2}\/\d{4}|Không rõ)$/.test(r["Ngày xuất bản"]))
      errors.push(`dòng ${r.line}: Ngày xuất bản “${r["Ngày xuất bản"]}” phải là dd/mm/yyyy hoặc Không rõ`);
  }
  for (const r of rowsOf(findTables(md, COLS.images), COLS.images, errors))
    oneOf(r, "Đánh giá", VALUES.danhGia, errors);
  return errors;
}

export function checkGlossary(md) {
  const errors = [];
  const rows = requireTable(md, COLS.glossary, "thuật ngữ", errors);
  for (const r of rows) {
    oneOf(r, "Nhóm", VALUES.nhom, errors);
    oneOf(r, "Trạng thái", VALUES.glossaryStatus, errors);
    if (empty(r["Tiếng Anh đề xuất"])) errors.push(`dòng ${r.line}: thiếu tiếng Anh cho “${r["Tiếng Việt"]}”`);
  }
  const have = (group, vi) => rows.some((r) => r["Nhóm"] === group && r["Tiếng Việt"] === vi);
  for (const m of MENU) if (!have("Menu", m)) errors.push(`thiếu mục menu “${m}”`);
  for (const t of TICKET_STATUSES) if (!have("Trạng thái vé", t)) errors.push(`thiếu trạng thái vé “${t}”`);
  for (const g of ["Menu", "Không gian", "Loại sự kiện", "Trạng thái vé"])
    if (!rows.some((r) => r["Nhóm"] === g)) errors.push(`nhóm “${g}” chưa có dòng nào`);
  return errors;
}

export function checkFacts(md) {
  const errors = [];
  for (const r of requireTable(md, COLS.facts, "dữ kiện", errors)) {
    if (empty(r["Mục"])) errors.push(`dòng ${r.line}: thiếu Mục`);
    if (empty(r["Nguồn"])) errors.push(`dòng ${r.line}: thiếu Nguồn cho “${r["Mục"]}”`);
    oneOf(r, "Xác nhận", VALUES.xacNhan, errors);
    if (r["Xác nhận"] === "Đã xác nhận" && empty(r["Người, ngày xác nhận"]))
      errors.push(`dòng ${r.line}: “${r["Mục"]}” ghi Đã xác nhận nhưng thiếu người, ngày xác nhận`);
  }
  return errors;
}

export function checkRedirects(md, oldUrls) {
  const errors = [];
  const seen = new Map();
  for (const r of requireTable(md, COLS.redirects, "chuyển URL", errors)) {
    if (!r["URL cũ"].startsWith("/")) errors.push(`dòng ${r.line}: URL cũ phải bắt đầu bằng /`);
    oneOf(r, "Kết quả", VALUES.ketQua, errors);
    if (r["Kết quả"] === "301" && !/^\/vi(\/|$)/.test(r["URL mới"]))
      errors.push(`dòng ${r.line}: 301 phải trỏ về /vi…, đang là “${r["URL mới"]}”`);
    const key = normalizeOldUrl(r["URL cũ"]);
    if (seen.has(key)) errors.push(`dòng ${r.line}: URL cũ ${key} trùng dòng ${seen.get(key)}`);
    else seen.set(key, r.line);
  }
  if (oldUrls)
    for (const u of oldUrls)
      if (!seen.has(normalizeOldUrl(u))) errors.push(`URL cũ chưa có dòng: ${normalizeOldUrl(u)}`);
  return errors;
}

export function checkRequests(md) {
  const errors = [];
  const tables = parseTables(md);
  const list = tables.filter((t) => t.heading === "Danh sách" && sameCols(t.headers, COLS.requests));
  if (!list.length) errors.push("không có bảng dưới mục “Danh sách” với cột đúng đặc tả");
  const codes = new Set();
  for (const r of rowsOf(list, COLS.requests, errors)) {
    if (!/^DL-\d{2,}$/.test(r["Mã"])) errors.push(`dòng ${r.line}: Mã “${r["Mã"]}” phải dạng DL-01`);
    if (codes.has(r["Mã"])) errors.push(`dòng ${r.line}: Mã ${r["Mã"]} trùng`);
    codes.add(r["Mã"]);
    oneOf(r, "Trạng thái", VALUES.requestStatus, errors);
    if (empty(r["Người phụ trách"])) errors.push(`dòng ${r.line}: thiếu Người phụ trách (ghi “Chưa giao” nếu chưa có)`);
  }
  const appr = tables.filter((t) => t.heading === "Đầu mối duyệt" && sameCols(t.headers, COLS.approvers));
  if (!appr.length) errors.push("không có bảng dưới mục “Đầu mối duyệt” với cột đúng đặc tả");
  const areas = rowsOf(appr, COLS.approvers, errors).map((r) => r["Hạng mục"]);
  for (const a of APPROVAL_AREAS) if (!areas.includes(a)) errors.push(`Đầu mối duyệt thiếu hạng mục “${a}”`);
  return errors;
}

export function scanPersonalData(text) {
  const errors = [];
  text.split(/\r?\n/).forEach((line, i) => {
    for (const m of line.matchAll(MOBILE)) errors.push(`dòng ${i + 1}: nghi số di động “${m[0]}”`);
    for (const m of line.matchAll(FREE_MAIL)) errors.push(`dòng ${i + 1}: email miền miễn phí “${m[0]}”`);
  });
  return errors;
}

export const FILE_CHECKS = {
  "du-lieu-website-cu.md": () => [],
  "kiem-ke-noi-dung.md": (md) => checkInventory(md),
  "thuat-ngu-viet-anh.md": (md) => checkGlossary(md),
  "thuong-hieu-lien-he.md": (md) => checkFacts(md),
  "khong-gian-dich-vu-su-kien-ve.md": (md) => checkFacts(md),
  "ma-tran-trang.md": (md) => checkMatrix(md),
  "chuyen-url.md": (md, opts) => checkRedirects(md, opts.oldUrls),
  "du-lieu-cho-cong-ty.md": (md) => checkRequests(md),
};

function main(argv) {
  const arg = (name) => {
    const i = argv.indexOf(name);
    return i >= 0 ? argv[i + 1] : undefined;
  };
  const only = arg("--only");
  const urlList = arg("--url-list");
  if (only && !FILE_CHECKS[only]) {
    console.error(`File không thuộc Phase 0: ${only}`);
    return 1;
  }
  const opts = {};
  if (urlList) opts.oldUrls = fs.readFileSync(urlList, "utf8").split(/\r?\n/).filter(Boolean);
  const files = only ? [only] : Object.keys(FILE_CHECKS);
  let failed = 0;
  for (const file of files) {
    const rel = `docs/phase-0/${file}`;
    const full = path.join(DOCS_DIR, file);
    if (!fs.existsSync(full)) {
      console.log(`${rel}: Thiếu file docs/phase-0/${file}`);
      failed++;
      continue;
    }
    const md = fs.readFileSync(full, "utf8");
    const errors = [...FILE_CHECKS[file](md, opts), ...scanPersonalData(md)];
    if (file === "chuyen-url.md" && !urlList) console.log(`${rel}: BỎ QUA đối chiếu url-cu (không có --url-list)`);
    if (errors.length) {
      failed++;
      for (const e of errors) console.log(`${rel}: ${e}`);
    } else console.log(`${rel}: ĐẠT`);
  }
  return failed ? 1 : 0;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href)
  process.exitCode = main(process.argv.slice(2));
