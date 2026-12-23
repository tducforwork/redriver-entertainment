// P10-T02: axe-core WCAG 2.2 AA trên các trạng thái tương tác (menu mở, lightbox, form lỗi, bước đặt chỗ, trang tiếng Anh).
// Quét tĩnh toàn bộ sitemap do scripts/check-a11y.mjs làm. Chỉ chạy trên Chromium; không gửi form.
import { expect, test } from "@playwright/test";
import { BOOKING_OFF, bookingOff } from "./booking-switch.mjs";
import { scanPage, summarizeViolations } from "../../scripts/check-a11y.mjs";
import { heroContrastFailures } from "./hero-contrast.mjs";

test.beforeEach(({}, testInfo) => {
  test.skip(testInfo.project.name !== "chromium", "axe-core chạy trên Chromium");
});

async function expectNoBlocking(page, label) {
  const { blocking } = summarizeViolations([await scanPage(page, label)]);
  expect(
    blocking.map((v) => `${v.id} (${v.nodes}): ${v.targets[0]}`),
    label,
  ).toEqual([]);
}

test("menu di động đang mở", async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto("/vi/");
  await page.locator(".bar .menu-button--js").click();
  await expect(page.locator(".drawer")).toBeVisible();
  await expectNoBlocking(page, "menu mở");
});

test("lightbox đang mở", async ({ page }) => {
  await page.goto("/vi/gallery/autumn-concert/");
  await page.locator("a[data-lightbox]").first().click();
  await expect(page.locator("dialog.lightbox")).toBeVisible();
  await expectNoBlocking(page, "lightbox");
});

test("form tư vấn đang hiện lỗi", async ({ page }) => {
  await page.goto("/vi/contact/");
  await page.locator(".contact-submit").click();
  await expect(page.locator("#contact-name-error")).not.toBeEmpty();
  await expectNoBlocking(page, "form tư vấn lỗi");
});

test("form liên hệ ở trang sự kiện đang hiện lỗi", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  test.skip(!(await bookingOff(page)), "Website đang mở đặt vé: trang sự kiện không có form liên hệ");
  await page.locator(".contact-submit").click();
  await expect(page.locator("#contact-name-error")).not.toBeEmpty();
  await expectNoBlocking(page, "form ở trang sự kiện lỗi");
});

test("bước đặt chỗ: chọn vé và báo lỗi thiếu thông tin", async ({ page }) => {
  await page.goto("/vi/events/new-year-gala/");
  test.skip(await bookingOff(page), BOOKING_OFF);
  await page.locator(".booking-qty").first().fill("1");
  await page.locator(".booking-form button[type=submit]").click();
  await expectNoBlocking(page, "đặt chỗ lỗi");
});

test("trang tiếng Anh: trang chủ, sự kiện, liên hệ", async ({ page }) => {
  for (const path of ["/en/", "/en/events/new-year-gala/", "/en/contact/"]) {
    await page.goto(path);
    await expectNoBlocking(page, path);
  }
});

// Đo trên cảnh đầu (?motion=off); các cảnh sau của Trang chủ do slides.spec.mjs đo.
const HERO_PAGES = [
  "/vi/",
  "/vi/events/",
  "/vi/events/new-year-gala/",
  "/vi/about/",
  "/vi/spaces/",
  "/vi/spaces/grand-hall/",
  "/vi/news/",
  "/vi/news/banquet-checklist/",
  "/vi/news/winter-drinks/",
  "/vi/gallery/",
  "/vi/gallery/quay-tiec-tra/",
  "/vi/gallery/tiec-cuoi-hoa-trang-2026/",
];

for (const width of [390, 1440]) {
  test(`chữ trên ảnh hero đủ tương phản @${width}`, async ({ browser }) => {
    test.setTimeout(120_000);
    const context = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion: "reduce" });
    const page = await context.newPage();
    const failures = [];
    for (const path of HERO_PAGES) {
      await page.goto(`${path}?motion=off`);
      failures.push(...(await heroContrastFailures(page, `${path} @${width}`)));
    }
    // Trang Liên hệ: chữ nằm trên ảnh nửa trái; đo cả với ảnh trắng để thay ảnh nào cũng đọc được.
    await page.goto("/vi/contact/?motion=off");
    failures.push(...(await heroContrastFailures(page, `/vi/contact/ @${width}`, [".contact-page__text"])));
    await page.reload();
    await page.addStyleTag({ content: ".contact-page__photo { filter: brightness(0) invert(1); }" });
    failures.push(...(await heroContrastFailures(page, `/vi/contact/ ảnh trắng @${width}`, [".contact-page__text"])));
    await context.close();
    expect(failures).toEqual([]);
  });
}

for (const width of [390, 1440]) {
  test(`chữ trên tường ảnh đủ tương phản @${width}`, async ({ browser }) => {
    test.setTimeout(120_000);
    const context = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion: "reduce" });
    const page = await context.newPage();
    const failures = [];
    // Danh sách album và hai album có ảnh sáng nhất.
    for (const path of ["/vi/gallery/", "/vi/gallery/quay-tiec-tra/", "/vi/gallery/tiec-cuoi-hoa-trang-2026/"]) {
      const response = await page.goto(`${path}?motion=off`);
      if (response.status() === 404) continue; // album chỉ có trong database development
      await page.evaluate(async () => {
        // Nút gọi nổi là lớp cố định, có thể nằm đè lên chú thích đúng lúc đo; bỏ ra để đo chữ trên ảnh.
        document.querySelector(".contact-dock")?.remove();
        for (const image of document.querySelectorAll(".photo-wall img")) {
          image.loading = "eager";
          await image.decode();
        }
      });
      failures.push(...(await heroContrastFailures(page, `${path} @${width}`, [".photo-tile", ".gallery__item"])));
    }
    await context.close();
    expect(failures).toEqual([]);
  });
}

// Bàn phím: đi hết các điểm dừng Tab; mỗi điểm phải có dấu hiệu focus nhìn thấy (2.4.7) và không bị lớp cố định (header) che
// hoàn toàn (2.4.11). Vùng chạm tối thiểu 24×24 CSS px (2.5.8), trừ liên kết nằm trong đoạn văn.
const KEYBOARD_PAGES = ["/vi/", "/vi/events/new-year-gala/", "/vi/contact/", "/vi/gallery/autumn-concert/"];

for (const width of [390, 1440]) {
  test(`bàn phím: focus nhìn thấy và không bị che @${width}`, async ({ page }) => {
    test.setTimeout(180_000);
    await page.setViewportSize({ width, height: 900 });
    const problems = [];
    for (const path of KEYBOARD_PAGES) {
      await page.goto(path);
      const seen = new Set();
      for (let step = 0; step < 120; step++) {
        await page.keyboard.press("Tab");
        const info = await page.evaluate(() => {
          const el = document.activeElement;
          if (!el || el === document.body) return null;
          const rect = el.getBoundingClientRect();
          const style = getComputedStyle(el);
          const hasRing =
            (style.outlineStyle !== "none" && parseFloat(style.outlineWidth) > 0) ||
            (style.boxShadow !== "none" && style.boxShadow !== "");
          const cx = Math.min(Math.max(rect.x + rect.width / 2, 0), innerWidth - 1);
          const cy = Math.min(Math.max(rect.y + rect.height / 2, 0), innerHeight - 1);
          const top = document.elementFromPoint(cx, cy);
          return {
            key: el.outerHTML.slice(0, 80),
            visible: rect.width > 0 && rect.height > 0,
            inView: rect.bottom > 0 && rect.top < innerHeight,
            hasRing,
            covered: !!top && top !== el && !el.contains(top) && !top.contains(el),
          };
        });
        if (!info) break;
        if (seen.has(info.key)) break;
        seen.add(info.key);
        if (!info.visible || !info.inView) continue;
        if (!info.hasRing) problems.push(`${path} @${width}: không có dấu hiệu focus: ${info.key}`);
        if (info.covered) problems.push(`${path} @${width}: focus bị che: ${info.key}`);
      }
      expect(seen.size, `${path}: có điểm dừng Tab`).toBeGreaterThan(5);
    }
    expect(problems).toEqual([]);
  });

  test(`vùng chạm tối thiểu 24×24 @${width}`, async ({ page }) => {
    await page.setViewportSize({ width, height: 900 });
    const small = [];
    for (const path of KEYBOARD_PAGES) {
      await page.goto(path);
      const found = await page.evaluate(() =>
        [...document.querySelectorAll("a[href], button, input:not([type=hidden]), select, textarea, summary")]
          .filter((el) => {
            const r = el.getBoundingClientRect();
            const s = getComputedStyle(el);
            if (r.width === 0 || r.height === 0 || s.visibility === "hidden") return false;
            if (el.closest("[hidden], [aria-hidden=true], dialog:not([open])")) return false;
            // Liên kết nằm giữa chữ trong đoạn văn được miễn (2.5.8 ngoại lệ "inline").
            const inline = el.tagName === "A" && s.display === "inline" && el.closest("p, li, dd, figcaption, .prose");
            return !inline && (r.width < 24 || r.height < 24);
          })
          .map(
            (el) =>
              `${el.tagName.toLowerCase()}.${el.className || ""} "${(el.textContent || el.getAttribute("aria-label") || "").trim().slice(0, 20)}" ${Math.round(el.getBoundingClientRect().width)}×${Math.round(el.getBoundingClientRect().height)}`,
          ),
      );
      small.push(...found.map((item) => `${path} @${width}: ${item}`));
    }
    expect(small).toEqual([]);
  });
}
