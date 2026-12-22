// P10-T01: quyền truy cập khu quản lý vé, trang xác nhận đơn và trạng thái sự kiện (chỉ đọc).
import { expect, test } from "@playwright/test";

test("khu quản lý vé: người chưa đăng nhập không xem được nội dung quản lý", async ({ request }) => {
  const response = await request.get("/quan-ly-ve", { maxRedirects: 0 });
  expect([301, 302, 303, 307, 308, 401, 403, 404]).toContain(response.status());
  const body = response.status() < 300 ? await response.text() : "";
  expect(body).not.toMatch(/Đơn đặt|Danh sách đơn|BookingList/i);
});

test("trang xác nhận đơn: mã hoặc token sai trả 404", async ({ request }) => {
  const response = await request.get("/vi/booking/KHONGCO?t=sai-token");
  expect(response.status()).toBe(404);
});

test("đếm ngược: sự kiện sắp tới có, sự kiện đã qua không có và hiện nhãn đã tổ chức", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  await expect(page.getByRole("list", { name: "Thời gian còn lại" })).toBeVisible();
  await page.goto("/vi/events/autumn-night/");
  await expect(page.getByRole("list", { name: "Thời gian còn lại" })).toHaveCount(0);
  await expect(page.locator(".ticket-badge--past").first()).toBeVisible();
});
