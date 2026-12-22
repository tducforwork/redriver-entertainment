// Kiểm tra SEO trên website đang chạy (P09-T04): với mỗi trang trong sitemap.xml, kiểm tra title, canonical trỏ về chính
// trang, hreflang đối xứng, og:image trả 200, JSON-LD phân tích được và đúng loại; kiểm tra robots.txt.
// Chạy: node --use-system-ca scripts/check-seo.mjs [http://localhost:5180] [--public-base https://localhost:44397] [--out tệp.md]
// --public-base là Seo:PublicBaseUrl của website (địa chỉ trong canonical/sitemap); mặc định https://localhost:44397.
import fs from "node:fs";
import { fileURLToPath } from "node:url";

const attr = (tag, name) => new RegExp(`${name}="([^"]*)"`, "i").exec(tag)?.[1];
const decode = (value) =>
  value
    ?.replace(/&amp;/g, "&")
    .replace(/&quot;/g, '"')
    .replace(/&#x([0-9a-f]+);/gi, (_, hex) => String.fromCodePoint(parseInt(hex, 16)))
    .replace(/&#(\d+);/g, (_, dec) => String.fromCodePoint(Number(dec)));

export function parseSitemap(xml) {
  const urls = [];
  for (const block of xml.match(/<url>[\s\S]*?<\/url>/g) ?? []) {
    const loc = /<loc>([^<]*)<\/loc>/.exec(block)?.[1];
    const alternates = [...block.matchAll(/<xhtml:link[^>]*>/g)].map((m) => ({
      lang: attr(m[0], "hreflang"),
      href: decode(attr(m[0], "href")),
    }));
    if (loc) urls.push({ loc: decode(loc), alternates });
  }
  return urls;
}

// Đọc các thẻ SEO trong head của một trang HTML.
export function parseHead(html) {
  const head = /<head[\s\S]*?<\/head>/i.exec(html)?.[0] ?? "";
  const tags = head.match(/<(?:link|meta)[^>]*>/gi) ?? [];
  const meta = (key, value) =>
    decode(attr(tags.find((tag) => attr(tag, key) === value && /^<meta/i.test(tag)) ?? "", "content"));
  const jsonLd = [...head.matchAll(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/gi)].map((m) => m[1]);
  return {
    title: /<title>([\s\S]*?)<\/title>/i.exec(head)?.[1]?.trim(),
    canonical: decode(attr(tags.find((tag) => /rel="canonical"/i.test(tag)) ?? "", "href")),
    alternates: tags
      .filter((tag) => /rel="alternate"/i.test(tag) && attr(tag, "hreflang"))
      .map((tag) => ({ lang: attr(tag, "hreflang"), href: decode(attr(tag, "href")) })),
    description: meta("name", "description"),
    ogTitle: meta("property", "og:title"),
    ogImage: meta("property", "og:image"),
    ogType: meta("property", "og:type"),
    robots: meta("name", "robots"),
    jsonLd,
  };
}

const expectedTypes = (pathname) => {
  const path = pathname.replace(/^\/(vi|en)/, "").replace(/\/$/, "");
  if (path === "") return ["Organization"];
  const types = ["BreadcrumbList"];
  if (/^\/events\/[^/]+$/.test(path)) types.push("Event");
  if (/^\/news\/[^/]+$/.test(path)) types.push("Article");
  return types;
};

export function checkPage(url, head, entry, publicBase) {
  const problems = [];
  const path = new URL(url).pathname;
  if (!head.title) problems.push("thiếu title");
  if (head.robots?.includes("noindex")) problems.push("trang trong sitemap lại noindex");
  if (head.canonical !== url) problems.push(`canonical=${head.canonical}`);
  if (!head.canonical?.startsWith(publicBase)) problems.push("canonical sai địa chỉ gốc");
  for (const alt of entry.alternates) {
    if (!head.alternates.some((a) => a.lang === alt.lang && a.href === alt.href))
      problems.push(`thiếu hreflang ${alt.lang}`);
  }
  if (!head.ogTitle) problems.push("thiếu og:title");
  if (!head.ogImage) problems.push("thiếu og:image");
  const types = [];
  for (const raw of head.jsonLd) {
    try {
      types.push(JSON.parse(raw)["@type"]);
    } catch {
      problems.push("JSON-LD không phân tích được");
    }
  }
  for (const type of expectedTypes(path)) {
    if (!types.includes(type)) problems.push(`thiếu JSON-LD ${type}`);
  }
  return { url, ok: problems.length === 0, problems, types };
}

async function get(base, path, fetchImpl) {
  const response = await fetchImpl(new URL(path, base));
  return { status: response.status, text: await response.text(), headers: response.headers };
}

export async function run(base, publicBase, fetchImpl = fetch) {
  const results = [];
  const sitemap = await get(base, "/sitemap.xml", fetchImpl);
  if (sitemap.status !== 200) return { fatal: `sitemap.xml trả ${sitemap.status}`, results };
  const entries = parseSitemap(sitemap.text);
  const robots = await get(base, "/robots.txt", fetchImpl);
  const images = new Map();
  for (const entry of entries) {
    if (!entry.loc.startsWith(publicBase)) {
      results.push({ url: entry.loc, ok: false, problems: ["sitemap sai địa chỉ gốc"], types: [] });
      continue;
    }
    const local = new URL(new URL(entry.loc).pathname, base).toString();
    const page = await get(base, local, fetchImpl);
    if (page.status !== 200) {
      results.push({ url: entry.loc, ok: false, problems: [`trang trả ${page.status}`], types: [] });
      continue;
    }
    const head = parseHead(page.text);
    const result = checkPage(entry.loc, head, entry, publicBase);
    if (head.ogImage) {
      if (!images.has(head.ogImage)) {
        const image = await fetchImpl(new URL(new URL(head.ogImage).pathname + new URL(head.ogImage).search, base));
        images.set(head.ogImage, image.status);
      }
      if (images.get(head.ogImage) !== 200) {
        result.ok = false;
        result.problems.push(`og:image trả ${images.get(head.ogImage)}`);
      }
    }
    results.push(result);
  }
  return { robots: robots.text, robotsStatus: robots.status, entries: entries.length, results };
}

export function render(report) {
  const lines = ["| Trang | Loại JSON-LD | Kết quả |", "| --- | --- | --- |"];
  for (const r of report.results) {
    lines.push(
      `| \`${r.url}\` | ${r.types.join(", ") || "—"} | ${r.ok ? "Đạt" : `Không đạt (${r.problems.join("; ")})`} |`,
    );
  }
  return lines.join("\n");
}

async function main() {
  const args = process.argv.slice(2);
  const option = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : null);
  const base = args.find((a) => /^https?:/.test(a) && a !== option("--public-base")) ?? "http://localhost:5180";
  const publicBase = option("--public-base") ?? "https://localhost:44397";
  const report = await run(base, publicBase);
  if (report.fatal) {
    console.log(`check-seo: ${report.fatal}`);
    process.exitCode = 1;
    return;
  }
  const failed = report.results.filter((r) => !r.ok);
  console.log(`check-seo: ${report.entries} URL trong sitemap, ${failed.length} không đạt.`);
  console.log(`robots.txt (${report.robotsStatus}): ${report.robots.replace(/\n/g, " | ")}`);
  for (const r of failed) console.log(`  KHÔNG ĐẠT ${r.url}: ${r.problems.join("; ")}`);
  const out = option("--out");
  if (out) fs.writeFileSync(out, `${render(report)}\n`);
  process.exitCode = failed.length ? 1 : 0;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
