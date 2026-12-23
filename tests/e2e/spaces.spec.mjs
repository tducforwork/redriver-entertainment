// Không gian & Dịch vụ: đủ các phần ở hai ngôn ngữ, ảnh tải được, bản tiếng Anh không lẫn tiếng Việt, chữ trên ảnh đủ
// tương phản.
import { expect, test } from "@playwright/test";
import { heroContrastFailures } from "./hero-contrast.mjs";

const SPACES = ["grand-hall", "vip-rooms", "bar", "equipment"];
const VIETNAMESE = /[ăâđêôơưạảấầẩẫậắằẳẵặẹẻẽếềểễệỉịọỏốồổỗộớờởỡợụủứừửữự]/i;

async function loadImages(page) {
  for (const image of await page.locator("main img").all()) {
    await image.scrollIntoViewIfNeeded();
    await expect.poll(() => image.evaluate((el) => el.complete && el.naturalWidth > 0)).toBe(true);
  }
}

for (const lang of ["vi", "en"]) {
  test(`/${lang}/spaces/: bốn không gian có ảnh, thông số và mở đúng trang`, async ({ page }) => {
    await page.goto(`/${lang}/spaces/?motion=off`);
    const cards = page.locator(".space-card");
    await expect(cards).toHaveCount(SPACES.length);
    await expect(cards.locator("img")).toHaveCount(SPACES.length);
    for (const [index, slug] of SPACES.entries()) {
      await expect(cards.nth(index).locator("dd").first()).toHaveText(/\S/);
      await expect(cards.nth(index).locator("h2 a")).toHaveAttribute("href", `/${lang}/spaces/${slug}/`);
    }
    await expect(page.locator(".space-services > li img")).toHaveCount(3);
    await loadImages(page);
  });

  for (const slug of SPACES) {
    test(`/${lang}/spaces/${slug}/: đủ các phần`, async ({ page }) => {
      await page.goto(`/${lang}/spaces/${slug}/?motion=off`);
      for (const id of ["gioi-thieu-khong-gian", "thong-so", "tien-ich", "faq-khong-gian", "khong-gian-khac"])
        await expect(page.locator(`main #${id}`), id).toHaveText(/\S/);
      await expect(page.locator(".space-photos a[data-lightbox]")).toHaveCount(5);
      await expect(page.locator(".space-others a")).toHaveCount(SPACES.length - 1);
      if (lang === "en") {
        const text = await page.locator(".space-intro, .space-highlights, .faq, .space-others").allInnerTexts();
        expect(text.join(" ")).not.toMatch(VIETNAMESE);
      }
      await loadImages(page);
    });
  }
}

for (const width of [390, 1440]) {
  test(`chữ trên ảnh đủ tương phản @${width}`, async ({ page }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Đo trên Chromium như a11y.spec.mjs");
    await page.setViewportSize({ width, height: 900 });
    for (const path of ["", ...SPACES.map((slug) => `${slug}/`)]) {
      await page.goto(`/vi/spaces/${path}?motion=off`);
      await loadImages(page);
      await page.evaluate(() => window.scrollTo({ top: 0, behavior: "instant" }));
      const label = `${path || "tổng quan"} @${width}`;
      expect(await heroContrastFailures(page, label, [".page-hero__text", ".cta-band .wrap"]), label).toEqual([]);
    }
  });
}
