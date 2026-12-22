// P10-T01: mọi trang trong sitemap trả 200, có đúng một <h1>, không lỗi console/JS. Chỉ chạy trên Chromium (chỉ đọc).
import { expect, test } from "@playwright/test";

async function sitemapPaths(request) {
  const xml = await (await request.get("/sitemap.xml")).text();
  return [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((match) => new URL(match[1]).pathname);
}

test("mọi URL trong sitemap: 200, một h1, không lỗi console", async ({ page, request }, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "Chỉ chạy một trình duyệt: đọc toàn bộ sitemap");
  test.setTimeout(240_000);
  const paths = await sitemapPaths(request);
  expect(paths.length).toBeGreaterThanOrEqual(50);
  const problems = [];
  page.on("console", (message) => message.type() === "error" && problems.push(`console: ${message.text()}`));
  page.on("pageerror", (error) => problems.push(`pageerror: ${error.message}`));
  for (const path of paths) {
    const response = await page.goto(path);
    if (response?.status() !== 200) problems.push(`${path}: HTTP ${response?.status()}`);
    const headings = await page.locator("h1").count();
    if (headings !== 1) problems.push(`${path}: ${headings} thẻ h1`);
  }
  expect(problems).toEqual([]);
});

test("trang không tồn tại trả 404 hai ngôn ngữ", async ({ request }) => {
  for (const path of ["/vi/khong-co-trang-nay/", "/en/no-such-page/"]) {
    const response = await request.get(path);
    expect(response.status(), path).toBe(404);
    expect(await response.text()).toContain("<h1");
  }
});
