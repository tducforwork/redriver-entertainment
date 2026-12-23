// Slide nền hero Trang chủ: tải dần, đổi cảnh, tạm dừng (WCAG 2.2.2), bỏ ảnh lỗi, chữ đủ tương phản trên mọi cảnh.
// Cần nội dung có "Ảnh slide" ở Trang chủ; đồng hồ của trang được điều khiển nên không phải chờ 6 giây thật.
import { expect, test } from "@playwright/test";
import { heroContrastFailures } from "./hero-contrast.mjs";

const SLIDE_MS = 6000;

async function openHome(page, path = "/vi/") {
  await page.clock.install({ time: new Date() });
  await page.goto(path);
  const total =
    1 + (await page.locator("[data-hero-slides]").evaluateAll((all) => all[0]?.content.children.length ?? 0));
  test.skip(total < 2, "Trang chủ chưa có Ảnh slide");
  await page.clock.pauseAt(new Date(Date.now() + 1000));
  return total;
}

// Thứ tự cảnh đang hiện trong các cảnh đã đưa vào trang.
const active = (page) =>
  page
    .locator(".hero__media > .hero__slide")
    .evaluateAll((slides) => slides.findIndex((slide) => slide.classList.contains("is-active")));

test("cảnh sau chỉ tải khi đến lượt, đổi hết rồi quay về cảnh đầu", async ({ page }) => {
  const total = await openHome(page);
  await expect(page.locator(".hero__media > .hero__slide")).toHaveCount(1);
  for (let step = 1; step <= total; step++) {
    await page.clock.runFor(SLIDE_MS);
    await expect.poll(() => active(page)).toBe(step % total);
    await expect(page.locator(".hero__media > .hero__slide")).toHaveCount(Math.min(step + 1, total));
  }
});

test("nút tạm dừng giữ nguyên cảnh, bấm lại thì chạy tiếp", async ({ page }) => {
  await openHome(page);
  const toggle = page.locator(".hero__toggle");
  await expect(toggle).toHaveAccessibleName("Tạm dừng ảnh nền");
  await toggle.click();
  await expect(toggle).toHaveAccessibleName("Chạy tiếp ảnh nền");
  await page.clock.runFor(3 * SLIDE_MS);
  await expect(page.locator(".hero__media > .hero__slide")).toHaveCount(1);
  await toggle.click();
  await expect(toggle).toHaveAccessibleName("Tạm dừng ảnh nền");
  await page.clock.runFor(SLIDE_MS);
  await expect.poll(() => active(page)).toBe(1);
});

test("ảnh slide lỗi thì bỏ qua, cảnh đầu vẫn hiện", async ({ page }) => {
  const total = await openHome(page);
  let blocked = 0;
  await page.route("**/media/**", (route) => {
    blocked += 1;
    return route.abort();
  });
  await page.clock.runFor(SLIDE_MS);
  await expect.poll(() => blocked).toBe(total - 1);
  await expect(page.locator(".hero__media > .hero__slide")).toHaveCount(1);
  await expect.poll(() => active(page)).toBe(0);
});

test("?motion=off: giữ cảnh đầu, không hiện nút", async ({ page }) => {
  await openHome(page, "/vi/?motion=off");
  await page.clock.runFor(2 * SLIDE_MS);
  await expect(page.locator(".hero__media > .hero__slide")).toHaveCount(1);
  await expect(page.locator(".hero__toggle")).toBeHidden();
});

for (const width of [390, 1440]) {
  test(`chữ đủ tương phản trên mọi cảnh @${width}`, async ({ page }, testInfo) => {
    test.skip(testInfo.project.name !== "chromium", "Đo trên Chromium như a11y.spec.mjs");
    test.setTimeout(120_000);
    await page.setViewportSize({ width, height: 900 });
    const total = await openHome(page);
    await page.addStyleTag({ content: ".hero__slide, .hero__slide img { transition: none !important; }" });
    const failures = [];
    for (let step = 1; step < total; step++) {
      await page.clock.runFor(SLIDE_MS);
      await expect.poll(() => active(page)).toBe(step);
      failures.push(...(await heroContrastFailures(page, `cảnh ${step + 1} @${width}`)));
    }
    expect(failures).toEqual([]);
  });
}
