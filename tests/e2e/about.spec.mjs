// Giới thiệu: đủ các phần ở hai ngôn ngữ, ảnh tải được, chữ trên ảnh đủ tương phản.
import { expect, test } from "@playwright/test";
import { heroContrastFailures } from "./hero-contrast.mjs";

const SECTIONS = ["dinh-vi", "loai-su-kien", "nang-luc", "tieu-bieu"];

async function loadImages(page) {
  for (const image of await page.locator("main img").all()) {
    await image.scrollIntoViewIfNeeded();
    await expect.poll(() => image.evaluate((el) => el.complete && el.naturalWidth > 0)).toBe(true);
  }
}

for (const path of ["/vi/about/", "/en/about/"]) {
  test(`${path}: đủ các phần, mỗi loại sự kiện và năng lực có ảnh`, async ({ page }) => {
    await page.goto(`${path}?motion=off`);
    for (const id of SECTIONS) await expect(page.locator(`main #${id}`), id).toHaveText(/\S/);
    for (const list of [".occasions__wall > li", ".about-strengths__list > li"]) {
      const total = await page.locator(list).count();
      expect(total, list).toBeGreaterThan(1);
      await expect(page.locator(`${list} img[alt]:not([alt=""])`), list).toHaveCount(total);
    }
    await loadImages(page);
  });
}

test("bản tiếng Anh không lẫn tiếng Việt trong phần giới thiệu và năng lực", async ({ page }) => {
  await page.goto("/en/about/");
  const text = await page.locator(".about-intro__body, .about-strengths, .occasion__body").allInnerTexts();
  expect(text.join(" ")).not.toMatch(/[ăâđêôơưạảấầẩẫậắằẳẵặẹẻẽếềểễệỉịọỏốồổỗộớờởỡợụủứừửữự]/i);
});

for (const width of [390, 1440]) {
  test(`chữ trên ảnh đủ tương phản @${width}`, async ({ page }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Đo trên Chromium như a11y.spec.mjs");
    await page.setViewportSize({ width, height: 900 });
    await page.goto("/vi/about/?motion=off");
    await loadImages(page);
    await page.evaluate(() => window.scrollTo({ top: 0, behavior: "instant" }));
    expect(
      await heroContrastFailures(page, `giới thiệu @${width}`, [
        ".page-hero__text",
        ".occasion__body",
        ".cta-band .wrap",
      ]),
    ).toEqual([]);
  });
}
