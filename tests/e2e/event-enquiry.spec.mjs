// Trang sự kiện khi website tắt đặt vé: form liên hệ thay bảng giá, gửi vào cùng hệ thống tư vấn với trang Liên hệ.
// Hai ca gửi hợp lệ GHI vào database development (dữ liệu giả, miền example.test), chỉ chạy trên Chromium.
import { expect, test } from "@playwright/test";
import { bookingOff } from "./booking-switch.mjs";

const EVENT = "/vi/events/acoustic-night/";
const UPCOMING = ["new-year-gala", "acoustic-night", "spring-concert", "open-day", "customer-gala"];

test.beforeEach(async ({ page }) => {
  await page.goto(EVENT);
  test.skip(!(await bookingOff(page)), "Website đang mở đặt vé: trang sự kiện không có form liên hệ");
});

async function fillValid(page) {
  await page.locator("#contact-name").fill("Kiem thu E2E");
  await page.locator("#contact-email").fill("e2e@example.test");
  await page
    .locator("#contact-message")
    .fill(`Hoi ve su kien tu dong E2E (du lieu gia) ${Date.now()}-${Math.random()}.`);
  await page.locator("#contact-consent").check();
}

test("mọi sự kiện sắp tới có form liên hệ, không có giá hay ô chọn vé", async ({ page }) => {
  for (const culture of ["vi", "en"]) {
    for (const slug of UPCOMING) {
      await page.goto(`/${culture}/events/${slug}/`);
      await expect(page.locator("#dat-ve [data-contact]"), slug).toBeVisible();
      await expect(page.locator(".ticket-tier, .booking-form"), slug).toHaveCount(0);
      expect(await page.locator("main").innerText(), slug).not.toMatch(/₫|VND/);
    }
  }
});

test("form điền sẵn nhu cầu, tên và ngày sự kiện; nút ở đầu trang dẫn tới form", async ({ page }) => {
  await expect(page.locator("#contact-need")).toHaveValue("ticket-support");
  await expect(page.locator("#contact-topic")).toHaveValue("Đêm nhạc acoustic tháng Giêng");
  await expect(page.locator("input[name=preferredDate]")).toHaveValue("2027-01-23");
  await page.locator(".event-hero a.btn").click();
  await expect(page.locator("#contact-heading")).toBeInViewport();
});

test("sự kiện đã qua không có form", async ({ page }) => {
  await page.goto("/vi/events/autumn-night/");
  await expect(page.locator("[data-contact]")).toHaveCount(0);
});

test("thiếu trường bắt buộc: báo lỗi, không rời trang", async ({ page }) => {
  await page.locator(".contact-submit").click();
  await expect(page.locator("#contact-name-error")).not.toBeEmpty();
  await expect(page).toHaveURL(new RegExp(`${EVENT}(#.*)?$`));
});

test("gửi hợp lệ: được ghi nhận (ghi database dev)", async ({ page }, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "Ghi database: chỉ chạy một lần, trên Chromium");
  await fillValid(page);
  await page.locator(".contact-submit").click();
  await expect(page.getByRole("alert").filter({ hasText: "Đã nhận yêu cầu" })).toBeVisible();
});

test.describe("không JavaScript", () => {
  test.use({ javaScriptEnabled: false });

  test("gửi hợp lệ khi tắt script: quay lại đúng trang sự kiện, có thông báo (ghi database dev)", async ({
    page,
  }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Ghi database: chỉ chạy một lần, trên Chromium");
    await fillValid(page);
    await page.locator(".contact-submit").click();
    await expect(page).toHaveURL(new RegExp(`${EVENT}#dat-ve$`));
    await expect(page.getByRole("alert").filter({ hasText: "Đã nhận yêu cầu" })).toBeVisible();
  });
});
