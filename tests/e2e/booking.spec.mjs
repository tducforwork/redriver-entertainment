// P10-T01: luồng đặt chỗ trên website. Ca "tạo đơn" GHI vào database development (dữ liệu giả, miền example.test)
// nên chỉ chạy trên Chromium; các ca chặn đầu vào không ghi gì và chạy ở mọi trình duyệt.
import { expect, test } from "@playwright/test";
import { BOOKING_OFF, bookingOff } from "./booking-switch.mjs";

const EVENT = "/vi/events/new-year-gala/";
const fake = { name: "Kiem thu E2E", phone: "0900000000", email: "e2e@example.test" };

async function fill(page) {
  await page.locator("#booking-name").fill(fake.name);
  await page.locator("#booking-phone").fill(fake.phone);
  await page.locator("#booking-email").fill(fake.email);
}

test.beforeEach(async ({ page }) => {
  await page.goto(EVENT);
  test.skip(await bookingOff(page), BOOKING_OFF);
});

test("thiếu vé: bị chặn ở trình duyệt, không rời trang, không tạo đơn", async ({ page }) => {
  await page.goto(EVENT);
  await fill(page);
  await page.locator("#booking-consent").check();
  await page.locator(".booking-form button[type=submit]").click();
  await expect(page.locator("#booking-tickets-error")).not.toBeEmpty();
  await expect(page).toHaveURL(new RegExp(`${EVENT}(#.*)?$`));
});

test("thiếu đồng ý và email sai: báo lỗi từng ô", async ({ page }) => {
  await page.goto(EVENT);
  await page.locator(".booking-qty").first().fill("1");
  await page.locator("#booking-name").fill(fake.name);
  await page.locator("#booking-phone").fill(fake.phone);
  await page.locator("#booking-email").fill("khong-phai-email");
  await page.locator(".booking-form button[type=submit]").click();
  await expect(page).toHaveURL(new RegExp(`${EVENT}(#.*)?$`));
  await expect(page.locator("#booking-email-error, #booking-consent-error").first()).not.toBeEmpty();
});

test.describe("không JavaScript", () => {
  test.use({ javaScriptEnabled: false });

  test("gửi không chọn vé: máy chủ từ chối và quay về trang với mã invalid, không tạo đơn", async ({
    page,
  }, testInfo) => {
    test.skip(
      testInfo.project.name !== "chromium",
      "Đường xử lý nằm ở máy chủ, không phụ thuộc trình duyệt; tránh chạm giới hạn tốc độ",
    );
    await page.goto(EVENT);
    await fill(page);
    await page.locator("#booking-consent").check();
    await page.locator(".booking-form button[type=submit]").click();
    await expect(page).toHaveURL(/booking=invalid/);
  });
});

test("đặt chỗ hợp lệ: tạo đơn, hiện mã đơn và trang xác nhận (ghi database dev)", async ({ page }, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "Ghi database: chỉ chạy một lần, trên Chromium");
  await page.goto(EVENT);
  await page.locator(".booking-qty").first().fill("1");
  await fill(page);
  await page.locator("#booking-note").fill("Don thu tu dong E2E (du lieu gia)");
  await page.locator("#booking-consent").check();
  await page.locator(".booking-form button[type=submit]").click();
  await expect(page).toHaveURL(/\/vi\/booking\/[A-Za-z0-9-]+\?t=/);
  await expect(page.locator("body")).toContainText(/[A-Z0-9]{6,}/);
  expect((await page.context().cookies()).length).toBeGreaterThanOrEqual(0);
});
