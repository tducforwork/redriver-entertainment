// Kiểm tra trước phát hành (P09-T06): website đích không còn nội dung mẫu/demo hoặc dữ liệu chưa xác nhận.
// Chạy: node --use-system-ca scripts/check-release-content.mjs [http://localhost:5180] [--api https://localhost:44397]
//   Mặc định: đọc sitemap.xml, tải từng trang công khai (hai ngôn ngữ) và tìm dấu hiệu "MẪU", "SAMPLE", nguồn demo,
//   ô chờ công ty; kiểm tra ảnh trong trang có thuộc tính alt. Có --api: kiểm tra thêm node mẫu/demo còn tồn tại.
// Thoát mã 1 nếu còn sót. Chỉ in đường dẫn công khai và tên dấu hiệu, không in nội dung trang.
import { fileURLToPath } from "node:url";
import { deletableNodes, findMarkers } from "./demo-manifest.mjs";

const locs = (xml) => [...xml.matchAll(/<loc>([^<]*)<\/loc>/g)].map((m) => m[1].replace(/&amp;/g, "&"));

/** Phần hiển thị của trang: bỏ script/style để không bắt nhầm JSON-LD hay mã. JSON-LD được kiểm tra riêng. */
export function visibleText(html) {
  return html.replace(/<(script|style)[\s\S]*?<\/\1>/gi, " ");
}

export function jsonLdText(html) {
  return [...html.matchAll(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/gi)].map((m) => m[1]).join(" ");
}

/** Ảnh thiếu thuộc tính alt (alt rỗng là ảnh trang trí hợp lệ và không bị tính). */
export function imagesWithoutAlt(html) {
  return (html.match(/<img\b[^>]*>/gi) ?? []).filter((tag) => !/\salt=/i.test(tag)).length;
}

export function checkHtml(path, html) {
  const problems = [];
  const text = visibleText(html);
  for (const name of findMarkers(text)) problems.push(`còn dấu hiệu ${name}`);
  for (const name of findMarkers(jsonLdText(html))) problems.push(`JSON-LD còn dấu hiệu ${name}`);
  const missing = imagesWithoutAlt(html);
  if (missing) problems.push(`${missing} ảnh thiếu thuộc tính alt`);
  return { path, problems };
}

export async function crawl(base, fetchImpl = fetch) {
  const sitemap = await fetchImpl(new URL("/sitemap.xml", base));
  if (sitemap.status !== 200) throw new Error(`sitemap.xml trả ${sitemap.status}`);
  const results = [];
  for (const loc of locs(await sitemap.text())) {
    const url = new URL(new URL(loc).pathname, base);
    const response = await fetchImpl(url);
    if (response.status !== 200) {
      results.push({ path: url.pathname, problems: [`trang trả ${response.status}`] });
      continue;
    }
    results.push(checkHtml(url.pathname, await response.text()));
  }
  return results;
}

/** Node mẫu/demo còn tồn tại theo Management API. */
export async function remainingNodes(api) {
  const left = [];
  for (const node of deletableNodes()) {
    if ((await api.request("GET", `/${node.area}/${node.id}`)).status === 200) left.push(node);
  }
  return left;
}

async function main() {
  const args = process.argv.slice(2);
  const base =
    args.find((arg) => /^https?:/.test(arg) && arg !== args[args.indexOf("--api") + 1]) ?? "http://localhost:5180";
  const results = await crawl(base);
  const failed = results.filter((result) => result.problems.length);
  console.log(`check-release-content: ${results.length} trang, ${failed.length} còn dấu hiệu chưa phải nội dung thật.`);
  for (const result of failed) console.log(`  ${result.path}: ${result.problems.join("; ")}`);

  let nodesLeft = 0;
  if (args.includes("--api")) {
    const { connect, readAdminSecrets } = await import("./management-api.mjs");
    const api = await connect({ baseUrl: args[args.indexOf("--api") + 1], ...readAdminSecrets() });
    const left = await remainingNodes(api);
    nodesLeft = left.length;
    console.log(`Node mẫu/demo còn tồn tại: ${left.length}.`);
  }
  process.exitCode = failed.length || nodesLeft ? 1 : 0;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
