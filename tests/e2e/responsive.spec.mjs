// P10-T02: responsive. Mỗi kích thước × trang chính × ngôn ngữ: không cuộn ngang; menu, lightbox, form tư vấn, ô đặt chỗ dùng được.
// Chụp ảnh vào artifacts/phase-10/screens/ (ngoài Git). Chỉ đọc, không gửi form.
import fs from "node:fs";
import path from "node:path";
import { expect, test } from "@playwright/test";
import { BOOKING_OFF, bookingOff } from "./booking-switch.mjs";
import { pagesFor } from "../../scripts/run-lighthouse.mjs";

const SIZES = [
  [360, 740],
  [390, 844],
  [768, 1024],
  [1024, 768],
  [1440, 900],
  [1920, 1080],
];
// Zoom 200% ở màn hình 1280 tương đương viewport 640 CSS px; 320 px là mốc reflow của WCAG 1.4.10.
const ZOOM = [640, 400];
const REFLOW = [320, 640];
const SCREENS = path.resolve("artifacts/phase-10/screens");

let pages = [];
test.beforeAll(async ({ request }) => {
  const xml = await (await request.get("/sitemap.xml")).text();
  const paths = [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => new URL(m[1]).pathname);
  pages = [...pagesFor(paths), "/en/contact/", "/en/news/"];
});

async function noHorizontalScroll(page, label) {
  const { scroll, client } = await page.evaluate(() => ({
    scroll: document.documentElement.scrollWidth,
    client: document.documentElement.clientWidth,
  }));
  expect(scroll, `${label}: cuộn ngang ${scroll} > ${client}`).toBeLessThanOrEqual(client);
}

function shot(page, projectName, width, pagePath) {
  fs.mkdirSync(SCREENS, { recursive: true });
  const slug = pagePath.replace(/[^a-z0-9]+/gi, "_").replace(/^_|_$/g, "") || "home";
  return page.screenshot({
    path: path.join(SCREENS, `${projectName}-${width}-${slug}.jpg`),
    type: "jpeg",
    quality: 55,
  });
}

for (const [width, height] of [...SIZES, ZOOM, REFLOW]) {
  test.describe(`${width}×${height}`, () => {
    test.use({ viewport: { width, height } });

    test("mọi trang chính không cuộn ngang", async ({ page }, testInfo) => {
      test.skip(
        testInfo.project.name === "msedge" && ![360, 1440].includes(width),
        "Edge chỉ kiểm hai kích thước (cùng nhân Chromium với Chrome)",
      );
      test.setTimeout(120_000);
      for (const pagePath of pages) {
        await page.goto(pagePath);
        await noHorizontalScroll(page, `${pagePath} @${width}`);
        if (!REFLOW.includes(width) || width === 320) await shot(page, testInfo.project.name, width, pagePath);
      }
    });

    test("menu: dùng được ở kích thước này", async ({ page }) => {
      await page.goto("/vi/");
      const opener = page.locator(".bar .menu-button--js");
      if (await opener.isVisible()) {
        await opener.click();
        const drawer = page.locator(".drawer");
        await expect(drawer).toBeVisible();
        await expect(drawer.getByRole("link", { name: "Sự kiện" }).first()).toBeVisible();
        await page.keyboard.press("Escape");
        await expect(drawer).toBeHidden();
      } else {
        await expect(
          page.getByRole("navigation", { name: "Menu chính" }).getByRole("link", { name: "Sự kiện" }),
        ).toBeVisible();
      }
    });

    test("lightbox: mở bằng ảnh và đóng bằng Escape", async ({ page }) => {
      await page.goto("/vi/gallery/autumn-concert/");
      await page.locator("a[data-lightbox]").first().click();
      const dialog = page.locator("dialog.lightbox");
      await expect(dialog).toBeVisible();
      const image = dialog.locator("img");
      // Ảnh lớn chỉ tải khi mở; đo trước khi tải xong thì khung là 0×0.
      await expect.poll(() => image.evaluate((el) => el.complete && el.naturalWidth > 0)).toBe(true);
      const box = await image.boundingBox();
      expect(box.width, "ảnh lightbox có bề rộng").toBeGreaterThan(0);
      expect(box.x, "ảnh lightbox lệch trái").toBeGreaterThanOrEqual(0);
      expect(box.x + box.width, "ảnh lightbox tràn phải").toBeLessThanOrEqual(width);
      await page.keyboard.press("Escape");
      await expect(dialog).toBeHidden();
    });

    test("form tư vấn và ô đặt chỗ: hiển thị đủ, nút gửi tới được", async ({ page }) => {
      const expectForm = async () => {
        for (const id of ["#contact-name", "#contact-message", "#contact-consent", ".contact-submit"]) {
          const element = page.locator(id).first();
          await element.scrollIntoViewIfNeeded();
          await expect(element, `${id} @${width}`).toBeVisible();
          const box = await element.boundingBox();
          expect(box.x, `${id} lệch trái`).toBeGreaterThanOrEqual(0);
          expect(box.x + box.width, `${id} tràn phải`).toBeLessThanOrEqual(width + 1);
        }
      };
      await page.goto("/vi/contact/");
      await expectForm();
      await page.goto("/vi/events/new-year-gala/");
      if (await bookingOff(page)) {
        await expectForm();
        return;
      }
      const qty = page.locator(".booking-qty").first();
      await qty.scrollIntoViewIfNeeded();
      await expect(qty).toBeVisible();
      await qty.fill("1");
      await expect(page.locator(".booking-form button[type=submit]")).toBeVisible();
    });
  });
}
