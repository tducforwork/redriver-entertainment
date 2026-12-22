// P10-T03: đo hiệu năng bằng Lighthouse (mobile mặc định, Chrome có sẵn), 3 lần mỗi trang, lấy trung vị.
// Chỉ chạy với website development ở localhost. Báo cáo JSON lưu ngoài Git ở artifacts/phase-10/lighthouse/<nhãn>/.
//   node scripts/run-lighthouse.mjs [--base http://localhost:5180] [--runs 3] [--label truoc] [--only /vi/,/vi/events/]
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { assertLocalTarget } from "./test-target.mjs";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

/** Ngưỡng nghiệm thu (spec mục 4.3). TBT chỉ ghi nhận làm đại diện INP, không làm trượt. */
export const THRESHOLDS = { performance: 90, lcp: 2500, cls: 0.1 };

/** Trung vị của danh sách số; không làm đổi mảng đầu vào. */
export function median(values) {
  if (values.length === 0) throw new Error("Không có giá trị nào (danh sách rỗng)");
  const sorted = [...values].sort((a, b) => a - b);
  const mid = sorted.length >> 1;
  return sorted.length % 2 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2;
}

/** So số đo (đã lấy trung vị) với ngưỡng; thiếu chỉ số thì không đạt. */
export function evaluate(metrics, thresholds) {
  const failures = [];
  const { performance, lcp, cls } = metrics;
  if (!(performance >= thresholds.performance))
    failures.push(`Performance ${performance ?? "thiếu"} < ${thresholds.performance}`);
  if (!(lcp <= thresholds.lcp)) failures.push(`LCP ${lcp ?? "thiếu"} ms > ${thresholds.lcp} ms`);
  if (!(cls <= thresholds.cls)) failures.push(`CLS ${cls ?? "thiếu"} > ${thresholds.cls}`);
  return { pass: failures.length === 0, failures };
}

/** Trang chính để đo, chọn từ đường dẫn sitemap: không có chính sách/điều khoản, không trùng. */
export function pagesFor(paths) {
  const set = new Set(paths);
  const firstUnder = (prefix, prefer) => {
    const children = paths.filter((p) => p.startsWith(prefix) && p !== prefix);
    return children.find((p) => prefer && p.includes(prefer)) ?? children[0];
  };
  const wanted = [
    "/vi/",
    "/en/",
    "/vi/events/",
    firstUnder("/vi/events/", "new-year-gala"),
    "/vi/news/",
    firstUnder("/vi/news/"),
    "/vi/gallery/",
    firstUnder("/vi/gallery/"),
    "/vi/spaces/",
    firstUnder("/vi/spaces/"),
    "/vi/contact/",
  ];
  const event = wanted[3];
  if (event) wanted.push(event.replace("/vi/", "/en/"));
  return [...new Set(wanted.filter((p) => p && set.has(p)))];
}

export function parseArgs(argv) {
  const options = {
    base: process.env.E2E_BASE_URL ?? "http://localhost:5180",
    runs: 3,
    label: "do",
    only: null,
  };
  for (let i = 0; i < argv.length; i++) {
    const flag = argv[i];
    if (flag === "--base") options.base = argv[++i];
    else if (flag === "--runs") options.runs = Number(argv[++i]);
    else if (flag === "--label") options.label = argv[++i];
    else if (flag === "--only") options.only = argv[++i].split(",");
    else throw new Error(`Tham số lạ: ${flag}`);
  }
  if (!Number.isInteger(options.runs) || options.runs < 1) throw new Error("--runs phải là số nguyên dương");
  if (!/^[a-z0-9-]+$/i.test(options.label)) throw new Error("--label chỉ gồm chữ, số, dấu gạch");
  return options;
}

function metricsOf(lhr) {
  const a = lhr.audits;
  return {
    performance: Math.round((lhr.categories.performance.score ?? 0) * 100),
    lcp: Math.round(a["largest-contentful-paint"].numericValue),
    cls: Number(a["cumulative-layout-shift"].numericValue.toFixed(4)),
    tbt: Math.round(a["total-blocking-time"].numericValue),
    fcp: Math.round(a["first-contentful-paint"].numericValue),
  };
}

function table(rows) {
  const header = ["Trang", "Perf", "LCP ms", "CLS", "TBT ms", "Kết quả"];
  const body = rows.map((r) => [
    r.path,
    r.median.performance,
    r.median.lcp,
    r.median.cls,
    r.median.tbt,
    r.verdict.pass ? "Đạt" : `Không đạt: ${r.verdict.failures.join("; ")}`,
  ]);
  const widths = header.map((h, i) => Math.max(h.length, ...body.map((row) => String(row[i]).length)));
  const line = (cells) => cells.map((c, i) => String(c).padEnd(widths[i])).join(" | ");
  return [line(header), widths.map((w) => "-".repeat(w)).join("-+-"), ...body.map(line)].join("\n");
}

async function main() {
  const options = parseArgs(process.argv.slice(2));
  const base = assertLocalTarget(options.base);
  const { default: lighthouse } = await import("lighthouse");
  const { launch } = await import("chrome-launcher");

  const sitemap = await (await fetch(new URL("/sitemap.xml", base))).text();
  const paths = [...sitemap.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => new URL(m[1]).pathname);
  const pages = options.only ?? pagesFor(paths);
  if (pages.length === 0) throw new Error("Không dựng được danh sách trang từ sitemap");

  const outDir = path.join(ROOT, "artifacts", "phase-10", "lighthouse", options.label);
  fs.mkdirSync(outDir, { recursive: true });
  const chrome = await launch({ chromeFlags: ["--headless=new", "--no-sandbox"] });
  const rows = [];
  let userAgent = "";
  try {
    for (const pagePath of pages) {
      const runs = [];
      for (let n = 1; n <= options.runs; n++) {
        const result = await lighthouse(new URL(pagePath, base).href, {
          port: chrome.port,
          output: "json",
          logLevel: "error",
          onlyCategories: ["performance"],
        });
        userAgent = result.lhr.environment.hostUserAgent;
        runs.push(metricsOf(result.lhr));
        const file = `${pagePath.replace(/[^a-z0-9]+/gi, "_").replace(/^_|_$/g, "") || "home"}-${n}.json`;
        fs.writeFileSync(path.join(outDir, file), result.report);
      }
      const med = Object.fromEntries(Object.keys(runs[0]).map((k) => [k, median(runs.map((r) => r[k]))]));
      rows.push({ path: pagePath, runs, median: med, verdict: evaluate(med, THRESHOLDS) });
      process.stderr.write(`  ${pagePath}: perf ${med.performance}, LCP ${med.lcp} ms\n`);
    }
  } finally {
    await chrome.kill();
  }

  const machine = `${os.cpus()[0]?.model ?? "?"} x${os.cpus().length}, ${Math.round(os.totalmem() / 2 ** 30)} GB RAM, ${os.platform()} ${os.release()}`;
  const summary = {
    label: options.label,
    base: base.origin,
    runs: options.runs,
    machine,
    userAgent,
    thresholds: THRESHOLDS,
    rows,
  };
  fs.writeFileSync(path.join(outDir, "summary.json"), JSON.stringify(summary, null, 2));
  console.log(
    `Máy: ${machine}\nTrình duyệt: ${userAgent}\n${options.runs} lần mỗi trang, lấy trung vị; mobile mặc định.\n`,
  );
  console.log(table(rows));
  const failed = rows.filter((r) => !r.verdict.pass).length;
  console.log(
    `\nKẾT QUẢ: ${failed === 0 ? "ĐẠT" : `${failed} trang không đạt`} (${rows.length} trang). Báo cáo: ${path.relative(ROOT, outDir)}`,
  );
  process.exitCode = failed === 0 ? 0 : 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main().catch((error) => {
    console.error(error.message);
    process.exit(2);
  });
}
