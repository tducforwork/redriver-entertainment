// P10-T03: đo INP bằng PerformanceObserver kiểu "event" trên các tương tác chính; chỉ đọc, không ghi dữ liệu.
// Lighthouse không đo INP trực tiếp nên đây là số đo chính thức (ngưỡng 200 ms). Chạy trên Chromium, viewport điện thoại.
import { expect, test } from "@playwright/test";
import { BOOKING_OFF, bookingOff } from "./booking-switch.mjs";

const LIMIT_MS = 200;

async function arm(page) {
  await page.evaluate(() => {
    window.__inp = [];
    new PerformanceObserver((list) => {
      for (const entry of list.getEntries()) if (entry.interactionId) window.__inp.push(entry.duration);
    }).observe({ type: "event", durationThreshold: 16, buffered: false });
  });
}

async function worst(page) {
  await page.waitForTimeout(500); // chờ khung hình kế tiếp: duration chỉ ghi sau khi vẽ xong
  return page.evaluate(() => Math.max(0, ...window.__inp));
}

test.use({ viewport: { width: 390, height: 844 }, hasTouch: true, isMobile: true });

test.beforeEach(({}, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "INP chỉ đo trên Chromium (PerformanceObserver kiểu event)");
});

const results = [];
test.afterAll(() => {
  console.log("INP (ms) theo tương tác:", JSON.stringify(results));
});

async function measure(page, name, action) {
  await arm(page);
  await action();
  const value = await worst(page);
  results.push({ name, ms: Math.round(value) });
  expect(value, `${name}: INP ${Math.round(value)} ms`).toBeLessThanOrEqual(LIMIT_MS);
}

test("INP: mở menu di động", async ({ page }) => {
  await page.goto("/vi/");
  await measure(page, "mở menu", () => page.locator(".bar .menu-button--js").click());
});

// Chuyển ngôn ngữ không đo ở đây: nút là liên kết thường, bấm là chuyển trang (không có JavaScript xử lý) nên không còn trang
// cũ để đọc số đo. Chi phí của nó là tải trang đích, đã nằm trong Lighthouse (/en/ và /en/events/...).

test("INP: mở ảnh trong lightbox", async ({ page }) => {
  await page.goto("/vi/gallery/autumn-concert/");
  await measure(page, "mở lightbox", () => page.locator("a[data-lightbox]").first().click());
});

test("INP: chọn số lượng hạng vé", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  test.skip(await bookingOff(page), BOOKING_OFF);
  const qty = page.locator(".booking-qty").first();
  await qty.scrollIntoViewIfNeeded();
  // Bấm vào ô rồi gõ phím: sự kiện chuột và bàn phím thật mới được tính là tương tác (fill() không tạo ra).
  await measure(page, "chọn hạng vé", async () => {
    await qty.click();
    await page.keyboard.press("ArrowUp");
    await page.keyboard.press("ArrowUp");
  });
});
