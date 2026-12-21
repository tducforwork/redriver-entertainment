import assert from "node:assert/strict";
import test from "node:test";
import { checkPage, parseHead, parseSitemap, run } from "./check-seo.mjs";

const BASE = "https://x.vn";
const sitemap = `<?xml version="1.0" encoding="utf-8"?><urlset xmlns:xhtml="http://www.w3.org/1999/xhtml"><url><loc>${BASE}/vi/events/a/</loc>
<xhtml:link rel="alternate" hreflang="vi" href="${BASE}/vi/events/a/" /><xhtml:link rel="alternate" hreflang="en" href="${BASE}/en/events/a/" /></url></urlset>`;

function page({ canonical = `${BASE}/vi/events/a/`, ld = true, noindex = false } = {}) {
  const crumbs = JSON.stringify({ "@type": "BreadcrumbList" });
  const event = JSON.stringify({ "@type": "Event" });
  return `<html><head><title>A | X</title><meta name="description" content="d" />
${noindex ? '<meta name="robots" content="noindex, nofollow" />' : ""}
<link rel="canonical" href="${canonical}" />
<link rel="alternate" hreflang="vi" href="${BASE}/vi/events/a/" /><link rel="alternate" hreflang="en" href="${BASE}/en/events/a/" />
<meta property="og:title" content="A" /><meta property="og:image" content="${BASE}/img.jpg?x=1&amp;y=2" />
${ld ? `<script type="application/ld+json">${crumbs}</script><script type="application/ld+json">${event}</script>` : ""}
</head><body></body></html>`;
}

test("parseSitemap đọc loc và hreflang", () => {
  const [entry] = parseSitemap(sitemap);
  assert.equal(entry.loc, `${BASE}/vi/events/a/`);
  assert.deepEqual(
    entry.alternates.map((a) => a.lang),
    ["vi", "en"],
  );
});

test("parseHead đọc canonical, hreflang, og và JSON-LD", () => {
  const head = parseHead(page());
  assert.equal(head.canonical, `${BASE}/vi/events/a/`);
  assert.equal(head.alternates.length, 2);
  assert.equal(head.ogImage, `${BASE}/img.jpg?x=1&y=2`);
  assert.equal(head.jsonLd.length, 2);
});

test("checkPage đạt khi đủ thẻ và JSON-LD đúng loại", () => {
  const [entry] = parseSitemap(sitemap);
  assert.deepEqual(checkPage(entry.loc, parseHead(page()), entry, BASE).problems, []);
});

test("checkPage bắt canonical sai, thiếu JSON-LD Event và noindex", () => {
  const [entry] = parseSitemap(sitemap);
  const bad = checkPage(
    entry.loc,
    parseHead(page({ canonical: `${BASE}/vi/`, ld: false, noindex: true })),
    entry,
    BASE,
  );
  assert.ok(bad.problems.some((p) => p.startsWith("canonical=")));
  assert.ok(bad.problems.includes("thiếu JSON-LD Event"));
  assert.ok(bad.problems.includes("trang trong sitemap lại noindex"));
});

test("run: trang đạt, ảnh 200 và robots được đọc", async () => {
  const fetchImpl = async (url) => {
    const { pathname } = new URL(url);
    if (pathname === "/sitemap.xml") return new Response(sitemap);
    if (pathname === "/robots.txt") return new Response("User-agent: *\nDisallow: /\n");
    if (pathname === "/img.jpg") return new Response("img");
    return new Response(page());
  };
  const report = await run("http://local", BASE, fetchImpl);
  assert.equal(report.entries, 1);
  assert.equal(
    report.results.every((r) => r.ok),
    true,
  );
});

test("run: ảnh chia sẻ 404 bị bắt", async () => {
  const fetchImpl = async (url) => {
    const { pathname } = new URL(url);
    if (pathname === "/sitemap.xml") return new Response(sitemap);
    if (pathname === "/robots.txt") return new Response("");
    if (pathname === "/img.jpg") return new Response("no", { status: 404 });
    return new Response(page());
  };
  const report = await run("http://local", BASE, fetchImpl);
  assert.ok(report.results[0].problems.includes("og:image trả 404"));
});
