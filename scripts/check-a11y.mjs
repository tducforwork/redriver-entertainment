// P10-T02: quét truy cập bằng axe-core (WCAG 2.2 AA) trên mọi URL của sitemap, ở viewport máy tính và điện thoại.
// Chỉ chạy với website development ở localhost. Kết quả JSON lưu ngoài Git ở artifacts/phase-10/a11y/.
//   node scripts/check-a11y.mjs [--base http://localhost:5180] [--only /vi/,/en/]
import fs from "node:fs";
import path from "node:path";
import { createRequire } from "node:module";
import { fileURLToPath } from "node:url";
import { assertLocalTarget } from "./test-target.mjs";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const require = createRequire(import.meta.url);

/** Thẻ quy tắc axe: WCAG 2.0 A/AA, 2.1 AA và 2.2 AA. */
export const TAGS = ["wcag2a", "wcag2aa", "wcag21aa", "wcag22aa"];

const BLOCKING = new Set(["critical", "serious"]);

/**
 * Gom kết quả axe của nhiều trang: critical/serious là lỗi chặn (phải sửa), còn lại (moderate, minor, không rõ mức) ghi vào sổ
 * tồn đọng. Mỗi mục kèm trang chứa lỗi và số phần tử vi phạm.
 */
export function summarizeViolations(results) {
  const blocking = [];
  const other = [];
  for (const { url, violations } of results) {
    for (const violation of violations) {
      const entry = {
        id: violation.id,
        impact: violation.impact ?? "unknown",
        url,
        nodes: violation.nodes.length,
        help: violation.help ?? "",
        targets: violation.nodes.slice(0, 3).map((node) => node.target?.join(" ") ?? ""),
      };
      (BLOCKING.has(violation.impact) ? blocking : other).push(entry);
    }
  }
  return { blocking, other };
}

/** Chạy axe trên trang Playwright đang mở; trả kết quả rút gọn theo trang. */
export async function scanPage(page, url) {
  // Tắt chuyển động để đo trạng thái cuối: khối chưa cuộn tới còn trong suốt nên axe bỏ qua, khối đang hiện dần thì mờ.
  await page.evaluate(() => document.documentElement.classList.remove("motion"));
  await page.addScriptTag({ path: require.resolve("axe-core/axe.min.js") });
  const result = await page.evaluate(
    (tags) => window.axe.run(document, { runOnly: { type: "tag", values: tags } }),
    TAGS,
  );
  return { url, violations: result.violations };
}

function parseArgs(argv) {
  const options = { base: process.env.E2E_BASE_URL ?? "http://localhost:5180", only: null };
  for (let i = 0; i < argv.length; i++) {
    if (argv[i] === "--base") options.base = argv[++i];
    else if (argv[i] === "--only") options.only = argv[++i].split(",");
    else throw new Error(`Tham số lạ: ${argv[i]}`);
  }
  return options;
}

function print(summary) {
  const rows = [...summary.blocking, ...summary.other].map(
    (v) => `  [${v.impact}] ${v.id} — ${v.url} (${v.nodes} phần tử) ${v.targets[0] ?? ""}`,
  );
  console.log(rows.length ? rows.join("\n") : "  (không có vi phạm)");
}

async function main() {
  const options = parseArgs(process.argv.slice(2));
  const base = assertLocalTarget(options.base);
  const { chromium } = await import("@playwright/test");

  const sitemap = await (await fetch(new URL("/sitemap.xml", base))).text();
  const paths = options.only ?? [...sitemap.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => new URL(m[1]).pathname);
  const viewports = [
    ["may-tinh", { width: 1280, height: 800 }],
    ["dien-thoai", { width: 390, height: 844 }],
  ];

  const browser = await chromium.launch({ channel: "chrome" });
  const all = [];
  try {
    for (const [name, viewport] of viewports) {
      const context = await browser.newContext({ viewport, ignoreHTTPSErrors: true });
      const page = await context.newPage();
      for (const pathname of paths) {
        await page.goto(new URL(pathname, base).href);
        all.push(await scanPage(page, `${pathname} [${name}]`));
      }
      await context.close();
    }
  } finally {
    await browser.close();
  }

  const summary = summarizeViolations(all);
  const outDir = path.join(ROOT, "artifacts", "phase-10", "a11y");
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(
    path.join(outDir, "static-pages.json"),
    JSON.stringify({ pages: paths.length, ...summary }, null, 2),
  );
  console.log(`axe-core ${TAGS.join(", ")}: ${paths.length} URL × ${viewports.length} viewport`);
  print(summary);
  console.log(
    `\nKẾT QUẢ: ${summary.blocking.length === 0 ? "ĐẠT" : "KHÔNG ĐẠT"} — chặn ${summary.blocking.length}, khác ${summary.other.length}`,
  );
  process.exitCode = summary.blocking.length === 0 ? 0 : 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main().catch((error) => {
    console.error(error.message);
    process.exit(2);
  });
}
