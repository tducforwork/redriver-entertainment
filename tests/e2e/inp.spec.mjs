// P10-T03: đo INP bằng PerformanceObserver kiểu "event" trên các tương tác chính; chỉ đọc, không ghi dữ liệu.
// Lighthouse không đo INP trực tiếp nên đây là số đo chính thức (ngưỡng 200 ms). Chạy trên Chromium, viewport điện thoại.
import { expect, test } from "@playwright/test";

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

test("INP: chuyển ngôn ngữ", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  await measure(page, "đổi ngôn ngữ", () => page.locator('a[hreflang="en"]:visible').first().click());
});

test("INP: mở ảnh trong lightbox", async ({ page }) => {
  await page.goto("/vi/gallery/autumn-concert/");
  await measure(page, "mở lightbox", () => page.locator("a[data-lightbox]").first().click());
});

test("INP: chọn số lượng hạng vé", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  await measure(page, "chọn hạng vé", async () => {
    const qty = page.locator(".booking-qty").first();
    await qty.scrollIntoViewIfNeeded();
    await qty.fill("2");
  });
});
