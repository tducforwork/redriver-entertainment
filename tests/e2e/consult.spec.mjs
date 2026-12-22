// P10-T01: form tư vấn. Ca gửi hợp lệ GHI vào database development (dữ liệu giả, miền example.test), chỉ chạy trên Chromium.
import { expect, test } from "@playwright/test";

async function fillValid(page) {
  await page.locator("#contact-name").fill("Kiem thu E2E");
  await page.locator("#contact-email").fill("e2e@example.test");
  await page.locator("#contact-need").selectOption({ index: 1 });
  await page
    .locator("#contact-message")
    .fill(`Yeu cau tu van thu tu dong E2E (du lieu gia) ${Date.now()}-${Math.random()}.`);
  await page.locator("#contact-consent").check();
}

test("thiếu trường bắt buộc: báo lỗi, không rời trang", async ({ page }) => {
  await page.goto("/vi/contact/");
  await page.locator(".contact-submit").click();
  await expect(page).toHaveURL(/\/vi\/contact\/(#.*)?$/);
  await expect(page.locator("#contact-name-error")).not.toBeEmpty();
});

test("email sai: báo lỗi ở ô email", async ({ page }) => {
  await page.goto("/vi/contact/");
  await fillValid(page);
  await page.locator("#contact-email").fill("khong-phai-email");
  await page.locator(".contact-submit").click();
  await expect(page.locator("#contact-email-error")).not.toBeEmpty();
});

test("ô bẫy spam được điền: báo thành công, lưu ở trạng thái Spam, không gửi thư (ghi 1 dòng Spam)", async ({
  page,
}, testInfo) => {
  test.skip(
    testInfo.project.name !== "chromium",
    "Ghi database và bị giới hạn tốc độ: chỉ chạy một lần, trên Chromium",
  );
  await page.goto("/vi/contact/");
  await fillValid(page);
  await page.locator("#contact-extra").evaluate((input) => (input.value = "bot"));
  await page.locator(".contact-submit").click();
  await expect(page.getByRole("alert").filter({ hasText: "Đã nhận yêu cầu" })).toBeVisible();
});

test("gửi hợp lệ: được ghi nhận (ghi database dev)", async ({ page }, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "Ghi database: chỉ chạy một lần, trên Chromium");
  await page.goto("/vi/contact/");
  await fillValid(page);
  await page.locator(".contact-submit").click();
  await expect(page.getByRole("alert").filter({ hasText: "Đã nhận yêu cầu" })).toBeVisible();
});

test.describe("không JavaScript", () => {
  test.use({ javaScriptEnabled: false });

  test("gửi hợp lệ khi tắt script: máy chủ ghi nhận và dựng lại trang có thông báo (ghi database dev)", async ({
    page,
  }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Ghi database và bị giới hạn tốc độ: chỉ chạy trên Chromium");
    await page.goto("/vi/contact/");
    await fillValid(page);
    await page.locator(".contact-submit").click();
    await expect(page.getByRole("alert").filter({ hasText: "Đã nhận yêu cầu" })).toBeVisible();
  });
});
