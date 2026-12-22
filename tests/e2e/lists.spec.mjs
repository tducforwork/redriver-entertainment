// P10-T01: lọc, tab, trang không kết quả của danh sách sự kiện và tin tức (chỉ đọc).
import { expect, test } from "@playwright/test";

test("sự kiện: tab sắp tới và đã tổ chức khác nhau, thẻ đã qua có nhãn riêng", async ({ page }) => {
  await page.goto("/vi/events/");
  const upcoming = await page.locator(".event-card").count();
  expect(upcoming).toBeGreaterThan(0);
  expect(await page.locator(".event-card--past").count()).toBe(0);
  await page.goto("/vi/events/?tab=past");
  expect(await page.locator(".event-card").count()).toBeGreaterThan(0);
  expect(await page.locator(".event-card:not(.event-card--past)").count()).toBe(0);
});

test("sự kiện: trang quá số trang hoặc tham số lạ không gây lỗi", async ({ request }) => {
  for (const query of ["?page=999", "?page=-1", "?type=khong-co", "?tab=abc"]) {
    expect((await request.get(`/vi/events/${query}`)).status(), query).toBe(200);
  }
});

test("tin tức: lọc theo nhóm thu hẹp danh sách, tìm không có kết quả hiện thông báo", async ({ page }) => {
  await page.goto("/vi/news/");
  const all = await page.locator(".news-card").count();
  expect(all).toBeGreaterThan(0);
  await page.goto("/vi/news/?category=events");
  const filtered = await page.locator(".news-card").count();
  expect(filtered).toBeGreaterThan(0);
  expect(filtered).toBeLessThanOrEqual(all);
  await page.goto("/vi/news/?q=zzzzqqxx");
  await expect(page.locator(".news-empty")).toBeVisible();
  expect(await page.locator(".news-card").count()).toBe(0);
});

test("tin tức: tham số lạ không gây lỗi", async ({ request }) => {
  for (const query of ["?page=999", "?category=khong-co", "?q=%3Cscript%3E"]) {
    expect((await request.get(`/vi/news/${query}`)).status(), query).toBe(200);
  }
});

test("thư viện ảnh: danh sách và album mở được", async ({ request }) => {
  expect((await request.get("/vi/gallery/")).status()).toBe(200);
  expect((await request.get("/vi/gallery/autumn-concert/")).status()).toBe(200);
});
