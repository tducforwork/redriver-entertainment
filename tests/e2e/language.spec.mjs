// P10-T01: nút đổi ngôn ngữ dẫn đúng trang tương ứng (hai chiều).
import { expect, test } from "@playwright/test";

const pairs = [
  ["/vi/", "/en/"],
  ["/vi/about/", "/en/about/"],
  ["/vi/events/", "/en/events/"],
  ["/vi/events/new-year-gala/", "/en/events/new-year-gala/"],
  ["/vi/news/", "/en/news/"],
  ["/vi/contact/", "/en/contact/"],
];

for (const [vi, en] of pairs) {
  test(`đổi ngôn ngữ ${vi} ↔ ${en}`, async ({ page }) => {
    await page.goto(vi);
    await page.locator('a[hreflang="en"]:visible').first().click();
    await expect(page).toHaveURL(new RegExp(`${en}$`));
    await expect(page.locator("html")).toHaveAttribute("lang", /^en/);
    await page.locator('a[hreflang="vi"]:visible').first().click();
    await expect(page).toHaveURL(new RegExp(`${vi}$`));
    await expect(page.locator("html")).toHaveAttribute("lang", /^vi/);
  });
}
