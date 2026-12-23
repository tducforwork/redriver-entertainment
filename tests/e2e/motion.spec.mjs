// Chuyển động khi cuộn: mọi mục nội dung đều có, cuộn hết trang thì không khối nào còn bị giấu, tắt được bằng ?motion=off.
import { expect, test } from "@playwright/test";

const PAGES = [
  "/vi/",
  "/vi/about/",
  "/vi/spaces/",
  "/vi/spaces/grand-hall/",
  "/vi/events/",
  "/vi/events/new-year-gala/",
  "/vi/news/",
  "/vi/news/banquet-checklist/",
  "/vi/gallery/",
  "/vi/gallery/autumn-concert/",
  "/vi/contact/",
];

// Mục nội dung: mọi section trong main trừ banner, hero (đã có hiệu ứng mở trang) và thanh lọc.
const missed = () =>
  [...document.querySelectorAll("main section:not(.page-hero, .hero)")]
    .filter((section) => section.getBoundingClientRect().height > 0)
    .filter((section) => !section.matches("[data-anim], .is-in"))
    .filter((section) => !section.querySelector("[data-anim], .is-in"))
    .map((section) => section.className || section.id || section.outerHTML.slice(0, 80));

for (const width of [390, 1440]) {
  test(`mọi mục đều có chuyển động và hiện đủ khi cuộn hết trang @${width}`, async ({ page }) => {
    test.setTimeout(120_000);
    await page.setViewportSize({ width, height: 900 });
    for (const path of PAGES) {
      await page.goto(path);
      await expect(page.locator("html"), path).toHaveClass(/motion/);
      expect(await page.evaluate(missed), `${path}: mục chưa có chuyển động`).toEqual([]);
      await page.evaluate(async () => {
        for (let y = 0; y < document.documentElement.scrollHeight; y += 450) {
          window.scrollTo({ top: y, behavior: "instant" });
          await new Promise((done) => setTimeout(done, 60));
        }
      });
      await expect(page.locator("[data-anim]"), `${path}: khối còn bị giấu`).toHaveCount(0);
      const wide = await page.evaluate(
        () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
      );
      expect(wide, `${path}: tràn ngang`).toBeLessThanOrEqual(0);
    }
  });
}

test("khối chưa cuộn tới: giấu trước, nhận focus thì hiện ngay", async ({ page }) => {
  await page.goto("/vi/");
  const card = page.locator(".news > li").last();
  await expect(card).toHaveCSS("opacity", "0");
  await card.locator("a").evaluate((link) => link.focus({ preventScroll: true }));
  await expect(card).toHaveCSS("opacity", "1");
});

test("nhảy thẳng xuống cuối trang: khối bị nhảy qua không còn giấu", async ({ page }) => {
  await page.goto("/vi/");
  await expect(page.locator("[data-anim]")).not.toHaveCount(0);
  await page.evaluate(() => window.scrollTo({ top: document.documentElement.scrollHeight, behavior: "instant" }));
  await expect(page.locator("[data-anim]")).toHaveCount(0);
});

test("đi bằng phím Tab: mọi khối hiện sẵn", async ({ page }) => {
  await page.goto("/vi/");
  await expect(page.locator("[data-anim]")).not.toHaveCount(0);
  await page.keyboard.press("Tab");
  await expect(page.locator("[data-anim]")).toHaveCount(0);
  await expect(page.locator(".news > li").last()).toHaveCSS("opacity", "1");
});

test("bấm nút khi khối đang trượt vẫn ăn", async ({ page }) => {
  await page.goto("/vi/contact/");
  const field = page.locator(".contact-field:has(.contact-submit)");
  await page
    .locator(".contact-submit")
    .evaluate((button) => button.scrollIntoView({ block: "center", behavior: "instant" }));
  await expect(field).toHaveClass(/is-in/);
  // Chờ nút bắt đầu hiện rồi nhấn, nhả bằng chuột thật lúc nút còn đang trượt.
  await expect
    .poll(() => field.evaluate((el) => Number(getComputedStyle(el).opacity)), { intervals: [10] })
    .toBeGreaterThan(0.1);
  const box = await page.locator(".contact-submit").boundingBox();
  await page.mouse.move(box.x + 40, box.y + box.height / 2);
  await page.mouse.down();
  await page.mouse.up();
  await expect(page.locator("#contact-name-error")).not.toBeEmpty();
});

test("?motion=off: không giấu khối nào", async ({ page }) => {
  await page.goto("/vi/?motion=off");
  await expect(page.locator("[data-anim]")).toHaveCount(0);
  await expect(page.locator(".news > li").last()).toHaveCSS("opacity", "1");
});
