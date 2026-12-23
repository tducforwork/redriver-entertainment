// Trang chủ: khung Không gian & Dịch vụ đổi ảnh theo cột, con số đếm lên, chữ trên ảnh đủ tương phản.
import { expect, test } from "@playwright/test";
import { heroContrastFailures } from "./hero-contrast.mjs";

const activeVenue = (page) =>
  page
    .locator(".venues__list > li")
    .evaluateAll((items) =>
      items.map((item, index) => (item.classList.contains("is-active") ? index : -1)).filter((i) => i >= 0),
    );

test("không gian: rê chuột hoặc focus vào cột nào thì hiện ảnh cột đó, không xô lệch trang", async ({ page }) => {
  await page.setViewportSize({ width: 1440, height: 900 });
  await page.goto("/vi/");
  const items = page.locator(".venues__list > li");
  const total = await items.count();
  expect(total).toBeGreaterThan(1);
  expect(await activeVenue(page)).toEqual([0]);
  await page.locator(".venues").scrollIntoViewIfNeeded();
  const before = await page.locator(".venues").evaluate((el) => el.offsetHeight);
  for (let index = total - 1; index >= 0; index--) {
    await items.nth(index).hover();
    expect(await activeVenue(page)).toEqual([index]);
    await expect(items.nth(index).locator(".venue__media")).toHaveCSS("opacity", "1");
  }
  await items.nth(1).locator("a").focus();
  expect(await activeVenue(page)).toEqual([1]);
  expect(await page.locator(".venues").evaluate((el) => el.offsetHeight)).toBe(before);
});

test("con số: đếm từ 0 lên đúng giá trị, trình đọc màn hình nhận giá trị thật", async ({ page }) => {
  await page.goto("/vi/");
  const first = page.locator("[data-count]").first();
  const face = first.locator("[aria-hidden]");
  const value = (await first.locator(".visually-hidden").textContent()) ?? "";
  expect(value).toMatch(/^\d/);
  await expect(face).not.toHaveText(value);
  await first.scrollIntoViewIfNeeded();
  await expect(face).toHaveText(value);
});

test("con số: ?motion=off thì hiện sẵn", async ({ page }) => {
  await page.goto("/vi/?motion=off");
  await expect(page.locator("[data-count]").first()).toHaveText(/^\s*[1-9]/);
  await expect(page.locator("[data-count] [aria-hidden]")).toHaveCount(0);
});

for (const width of [390, 1440]) {
  test(`chữ trên ảnh Không gian và Liên hệ đủ tương phản @${width}`, async ({ page }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Đo trên Chromium như a11y.spec.mjs");
    test.setTimeout(120_000);
    await page.setViewportSize({ width, height: 900 });
    await page.goto("/vi/?motion=off");
    await page.addStyleTag({ content: ".venue__media { transition: none !important; }" });
    for (const image of await page.locator(".venue__media img, .cta-band img").all()) {
      await image.scrollIntoViewIfNeeded();
      await expect.poll(() => image.evaluate((el) => el.complete && el.naturalWidth > 0)).toBe(true);
    }
    const failures = [];
    const items = page.locator(".venues__list > li");
    const steps = width >= 1024 ? await items.count() : 1; // Điện thoại: mỗi thẻ có ảnh riêng, đo một lượt là đủ.
    for (let index = 0; index < steps; index++) {
      if (width >= 1024) await items.nth(index).hover();
      await page.evaluate(() => window.scrollTo({ top: 0, behavior: "instant" }));
      failures.push(
        ...(await heroContrastFailures(page, `không gian ${index + 1} @${width}`, [".venues__head", ".venue__body"])),
      );
    }
    failures.push(...(await heroContrastFailures(page, `liên hệ @${width}`, [".cta-band .wrap"])));
    expect(failures).toEqual([]);
  });
}
