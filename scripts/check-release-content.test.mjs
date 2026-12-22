import assert from "node:assert/strict";
import test from "node:test";
import {
  checkHtml,
  crawl,
  imagesWithoutAlt,
  jsonLdText,
  remainingNodes,
  visibleText,
} from "./check-release-content.mjs";
import { deletableNodes, findMarkers } from "./demo-manifest.mjs";

test("findMarkers bắt MẪU, SAMPLE, nguồn demo và ô chờ công ty; không bắt chữ thường", () => {
  assert.deepEqual(findMarkers("MẪU Đêm nhạc"), ["MẪU"]);
  assert.deepEqual(findMarkers("SAMPLE Event"), ["SAMPLE"]);
  assert.deepEqual(findMarkers("Nguồn: Demo — chưa xác nhận"), ["nguồn demo"]);
  assert.deepEqual(findMarkers("Lưu [chờ công ty: thời hạn] ngày"), ["ô chờ công ty"]);
  assert.deepEqual(findMarkers("Retain [pending company: term]"), ["ô chờ công ty"]);
  assert.deepEqual(findMarkers("Một mẫu thử khác và samples"), []);
});

test("trang sạch đạt; script và style không bị tính là nội dung hiển thị", () => {
  const html = `<html><head><script>var a="MẪU"</script><style>/*MẪU*/</style></head><body><img src="a" alt="Ảnh"><img src="b" alt=""></body></html>`;
  assert.equal(visibleText(html).includes("MẪU"), false);
  assert.deepEqual(checkHtml("/vi/", html).problems, []);
});

test("bắt chữ mẫu hiển thị, JSON-LD còn dấu hiệu và ảnh thiếu alt", () => {
  const html = `<head><script type="application/ld+json">{"name":"MẪU Đêm"}</script></head><body><h1>MẪU Tin</h1><img src="x"></body>`;
  const problems = checkHtml("/vi/news", html).problems;
  assert.ok(problems.includes("còn dấu hiệu MẪU"));
  assert.ok(problems.includes("JSON-LD còn dấu hiệu MẪU"));
  assert.ok(problems.includes("1 ảnh thiếu thuộc tính alt"));
  assert.equal(imagesWithoutAlt('<img alt=""><IMG src="y">'), 1);
  assert.match(jsonLdText(html), /MẪU Đêm/);
});

test("crawl đọc sitemap và báo trang lỗi hoặc còn dấu hiệu", async () => {
  const sitemap =
    "<urlset><url><loc>https://x.vn/vi/</loc></url><url><loc>https://x.vn/vi/a?x=1&amp;y=2</loc></url><url><loc>https://x.vn/en/</loc></url></urlset>";
  const fetchImpl = async (url) => {
    const { pathname } = new URL(url);
    if (pathname === "/sitemap.xml") return new Response(sitemap);
    if (pathname === "/vi/") return new Response("<body>Chào</body>");
    if (pathname === "/vi/a") return new Response("<body>SAMPLE</body>");
    return new Response("", { status: 500 });
  };
  const results = await crawl("http://local", fetchImpl);
  assert.deepEqual(
    results.map((r) => r.problems.length),
    [0, 1, 1],
  );
  assert.ok(results[2].problems[0].includes("500"));
});

test("remainingNodes liệt kê node còn tồn tại", async () => {
  const all = deletableNodes();
  const keep = new Set(all.slice(0, 2).map((n) => n.id));
  const api = { request: async (_m, url) => ({ status: keep.has(url.split("/").pop()) ? 200 : 404 }) };
  assert.equal((await remainingNodes(api)).length, 2);
});
