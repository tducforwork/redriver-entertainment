// Kiểm tra bộ mẫu thiết kế Phase 1: hợp đồng trang (H1, ID, link/asset), bản dịch, token JSON↔CSS,
// tương phản theo WCAG 2.x và dữ liệu cấm (giá Tier cũ, đối tác chưa xác nhận).
// Phần kiểm trang và token dựa trên scripts/check-design.mjs của redriverco (commit d8fdd6e).
// Chạy: node scripts/check-design.mjs
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const PROTOTYPE = path.join(repo, "docs/phase-1/prototype");
const TOKENS = path.join(repo, "docs/phase-1/tokens/design-tokens.json");
const TOKEN_CSS = ["src/css/tokens.css", "src/css/tokens-entertainment.css"];

export const SCREENS = [
  "trang-chu.html",
  "su-kien-chi-tiet.html",
  "dat-cho.html",
  "xac-nhan-don.html",
  "khong-gian.html",
  "khong-gian-chi-tiet.html",
  "lien-he.html",
  "su-kien.html",
  "gioi-thieu.html",
  "tin-tuc.html",
  "bai-viet.html",
  "thu-vien.html",
  "album.html",
  "chinh-sach.html",
  "trang-thai.html",
  "components.html",
];

// Đối tác hiện trên website cũ không có căn cứ (kiểm kê Phase 0, mục 1 ý 3).
export const FORBIDDEN_NAMES = [
  "InterContinental",
  "JW Marriott",
  "Lotte",
  "Sheraton",
  "Korean Air",
  "JICA",
  "Oracle",
  "Prudential",
];

function channel(value) {
  const c = value / 255;
  return c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4;
}

function luminance(hex) {
  const m = /^#?([0-9a-f]{6})$/i.exec(hex.trim());
  if (!m) throw new Error(`Mã màu không hợp lệ: ${hex}`);
  const n = parseInt(m[1], 16);
  return 0.2126 * channel((n >> 16) & 255) + 0.7152 * channel((n >> 8) & 255) + 0.0722 * channel(n & 255);
}

export function contrastRatio(fg, bg) {
  const [a, b] = [luminance(fg), luminance(bg)].sort((x, y) => y - x);
  return Math.round(((a + 0.05) / (b + 0.05)) * 100) / 100;
}

function findToken(tokens, name) {
  for (const [group, node] of Object.entries(tokens)) {
    if (group === "contrastPairs" || !node || typeof node !== "object") continue;
    if (node[name] && typeof node[name].value === "string") return node[name].value;
  }
  return undefined;
}

export function checkContrast(tokens) {
  const errors = [];
  for (const pair of tokens.contrastPairs ?? []) {
    const fg = findToken(tokens, pair.fg);
    const bg = findToken(tokens, pair.bg);
    if (!fg || !bg) {
      errors.push(`Tương phản ${pair.fg}/${pair.bg}: không tìm thấy token ${!fg ? pair.fg : pair.bg}`);
      continue;
    }
    const ratio = contrastRatio(fg, bg);
    if (ratio < pair.min) errors.push(`Tương phản ${pair.fg}/${pair.bg} = ${ratio}:1 < ${pair.min}:1 (${pair.use})`);
  }
  return errors;
}

export function contrastTable(tokens) {
  return (tokens.contrastPairs ?? []).map((pair) => ({
    ...pair,
    ratio: contrastRatio(findToken(tokens, pair.fg), findToken(tokens, pair.bg)),
  }));
}

export function checkTranslations(html) {
  const errors = [];
  for (const match of html.matchAll(/<[a-z][^>]*\bdata-(?:vi|en)=[^>]*>/gi)) {
    const tag = match[0];
    for (const [has, need] of [
      ["vi", "en"],
      ["en", "vi"],
    ]) {
      if (!new RegExp(`\\bdata-${has}="`).test(tag)) continue;
      const value = new RegExp(`\\bdata-${need}="([^"]*)"`).exec(tag);
      if (!value || !value[1].trim()) errors.push(`Thiếu data-${need}: ${tag.slice(0, 100)}`);
    }
  }
  return errors;
}

export function checkPage(file, html, root) {
  const errors = [];
  const h1 = (html.match(/<h1\b/g) || []).length;
  if (h1 !== 1) errors.push(`${file}: cần đúng một H1, có ${h1}`);
  const ids = [...html.matchAll(/\bid="([^"]+)"/g)].map((m) => m[1]);
  const seen = new Set();
  for (const id of ids) {
    if (seen.has(id)) errors.push(`${file}: ID trùng "${id}"`);
    seen.add(id);
  }
  for (const match of html.matchAll(/\b(?:href|src)="([^"<>]+)"/g)) {
    const href = match[1].replaceAll("&amp;", "&");
    if (/^https?:\/\/(fonts\.(googleapis|gstatic)\.com|cdn\.|unpkg\.com|cdnjs\.)/.test(href)) {
      errors.push(`${file}: phụ thuộc bên ngoài ${href}`);
      continue;
    }
    if (/^(https?:|mailto:|tel:|data:|blob:|javascript:)/.test(href)) continue;
    const [pathname, hash] = href.split("#");
    const clean = pathname.split("?")[0];
    const target = clean ? path.resolve(root, clean) : null;
    if (target && !fs.existsSync(target)) {
      errors.push(`${file}: thiếu file ${href}`);
      continue;
    }
    if (!hash) continue;
    const source = target ? fs.readFileSync(target, "utf8") : html;
    if ((target ? target.endsWith(".html") : true) && !source.includes(`id="${hash}"`))
      errors.push(`${file}: thiếu anchor ${href}`);
  }
  return errors;
}

export function checkTokensCss(tokens, css) {
  const errors = [];
  const declared = new Map();
  for (const m of css.matchAll(/(--rr-[\w-]+):\s*([^;]+);/g)) if (!declared.has(m[1])) declared.set(m[1], m[2]);
  const normal = (v) => String(v).toLowerCase().replace(/\s/g, "");
  (function visit(node) {
    if (!node || typeof node !== "object") return;
    if (typeof node.css === "string" && node.css.startsWith("--rr-") && "value" in node) {
      if (!declared.has(node.css)) errors.push(`Thiếu token ${node.css} trong CSS`);
      else if (normal(declared.get(node.css)) !== normal(node.value))
        errors.push(`Token JSON/CSS lệch: ${node.css} (${node.value} ≠ ${declared.get(node.css)})`);
    }
    Object.values(node).forEach(visit);
  })(tokens);
  return errors;
}

export function checkForbidden(html) {
  const errors = [];
  const text = html.replace(/<[^>]+>/g, " ");
  if (/Tier\s*(1|2|3[ABC]?)\b[\s\S]{0,80}?\b(100|80|60)\.000/i.test(text))
    errors.push("Có giá hạng ghế Tier của website cũ (dữ liệu demo)");
  for (const name of FORBIDDEN_NAMES) if (text.includes(name)) errors.push(`Có tên đối tác chưa xác nhận: ${name}`);
  return errors;
}

function main() {
  const errors = [];
  const tokens = JSON.parse(fs.readFileSync(TOKENS, "utf8"));
  const cssFiles = TOKEN_CSS.map((f) => path.join(PROTOTYPE, f));
  const missingCss = cssFiles.filter((f) => !fs.existsSync(f));
  missingCss.forEach((f) => errors.push(`Thiếu file ${path.relative(repo, f)}`));
  if (!missingCss.length)
    errors.push(...checkTokensCss(tokens, cssFiles.map((f) => fs.readFileSync(f, "utf8")).join("\n")));
  errors.push(...checkContrast(tokens));

  const files = fs.existsSync(PROTOTYPE) ? fs.readdirSync(PROTOTYPE).filter((n) => n.endsWith(".html")) : [];
  const index = files.includes("index.html") ? fs.readFileSync(path.join(PROTOTYPE, "index.html"), "utf8") : "";
  if (!index) errors.push("Thiếu bộ xem docs/phase-1/prototype/index.html");
  for (const screen of SCREENS) {
    if (!files.includes(screen)) errors.push(`Thiếu màn hình ${screen}`);
    else if (index && !index.includes(`"${screen}"`)) errors.push(`index.html chưa liệt kê ${screen}`);
  }
  let links = 0;
  for (const file of files) {
    const html = fs.readFileSync(path.join(PROTOTYPE, file), "utf8");
    links += [...html.matchAll(/\b(?:href|src)="/g)].length;
    if (file === "index.html") continue;
    errors.push(...checkPage(file, html, PROTOTYPE));
    errors.push(...checkTranslations(html).map((e) => `${file}: ${e}`));
    errors.push(...checkForbidden(html).map((e) => `${file}: ${e}`));
  }
  if (errors.length) {
    errors.forEach((e) => console.error(`LỖI ${e}`));
    process.exit(1);
  }
  console.log(
    `ĐẠT ${files.length} HTML, ${links} tham chiếu, ${countTokens(tokens)} token, ` +
      `${(tokens.contrastPairs ?? []).length} cặp tương phản.`,
  );
}

function countTokens(tokens) {
  let n = 0;
  (function visit(node) {
    if (!node || typeof node !== "object") return;
    if (typeof node.css === "string" && node.css.startsWith("--rr-") && "value" in node) n += 1;
    Object.values(node).forEach(visit);
  })(tokens);
  return n;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) main();
