// P10-T01: lọc, tab, trang không kết quả của danh sách sự kiện và tin tức (chỉ đọc).
import { expect, test } from "@playwright/test";

test("sự kiện: tab sắp tới và đã tổ chức khác nhau, thẻ không gắn nhãn thừa", async ({ page }) => {
  await page.goto("/vi/events/");
  const upcoming = await page.locator(".event-card").count();
  expect(upcoming).toBeGreaterThan(0);
  expect(await page.locator(".event-card--past").count()).toBe(0);
  await expect(page.locator(".event-card .ticket-badge--open")).toHaveCount(0); // mở đặt chỗ là bình thường, không gắn nhãn
  await page.goto("/vi/events/?tab=past");
  expect(await page.locator(".event-card").count()).toBeGreaterThan(0);
  expect(await page.locator(".event-card:not(.event-card--past)").count()).toBe(0);
  await expect(page.locator(".event-card .ticket-badge")).toHaveCount(0);
});

test("sự kiện: các loại cộng lại đủ danh sách, không loại nào mở ra trang trống", async ({ page }) => {
  for (const path of ["/vi/events/", "/vi/events/?tab=past"]) {
    await page.goto(path);
    const total = await page.locator(".event-card").count();
    expect(total, path).toBeLessThan(9); // chưa sang trang 2 nên đếm thẻ là đủ
    const [, ...types] = await page.locator(".event-tabs__types a").evaluateAll((links) => links.map((a) => a.href));
    if (types.length === 0) continue; // tab chỉ có một loại thì không hiện bộ lọc loại
    let sum = 0;
    for (const url of types) {
      await page.goto(url);
      await expect(page.locator('.event-tabs__types a[aria-current="true"]'), url).toHaveCount(1);
      const count = await page.locator(".event-card").count();
      expect(count, url).toBeGreaterThan(0);
      sum += count;
    }
    expect(sum, path).toBe(total);
  }
});

test("sự kiện: trang quá số trang hoặc tham số lạ không gây lỗi", async ({ request }) => {
  for (const query of ["?page=999", "?page=-1", "?type=khong-co", "?tab=abc"]) {
    expect((await request.get(`/vi/events/${query}`)).status(), query).toBe(200);
  }
});

test("tin tức: lọc theo nhóm thu hẹp danh sách, tìm không có kết quả hiện thông báo", async ({ page }) => {
  await page.goto("/vi/news/");
  const all = await page.locator(".news-card").count();
  expect(all).toBeGreaterThan(0);
  await page.goto("/vi/news/?category=events");
  const filtered = await page.locator(".news-card").count();
  expect(filtered).toBeGreaterThan(0);
  expect(filtered).toBeLessThanOrEqual(all);
  await page.goto("/vi/news/?q=zzzzqqxx");
  await expect(page.locator(".news-empty")).toBeVisible();
  expect(await page.locator(".news-card").count()).toBe(0);
});

test("tin tức: tham số lạ không gây lỗi", async ({ request }) => {
  for (const query of ["?page=999", "?category=khong-co", "?q=%3Cscript%3E"]) {
    expect((await request.get(`/vi/news/${query}`)).status(), query).toBe(200);
  }
});

test("thư viện ảnh: danh sách và album mở được", async ({ request }) => {
  expect((await request.get("/vi/gallery/")).status()).toBe(200);
  expect((await request.get("/vi/gallery/autumn-concert/")).status()).toBe(200);
});

test("tin tức: bài nổi bật không lặp lại, mọi thẻ có nhóm tin và chữ không bị cắt", async ({ page }) => {
  for (const width of [390, 1024, 1440]) {
    await page.setViewportSize({ width, height: 900 });
    await page.goto("/vi/news/?motion=off");
    const urls = await page.locator(".news-featured, .news-card").evaluateAll((links) => links.map((a) => a.href));
    expect(urls.length, `${width}px`).toBeGreaterThan(1);
    expect(new Set(urls).size, `${width}px: bài lặp`).toBe(urls.length);
    await expect(page.locator(".news-meta__category")).toHaveCount(urls.length);
    const cut = await page.locator(".news-featured, .news-card").evaluateAll((cards) =>
      cards
        .filter((card) => {
          const box = card.getBoundingClientRect();
          const text = card.querySelector(".news-card__body, .news-featured__text").getBoundingClientRect();
          return text.top < box.top - 1 || text.bottom > box.bottom + 1;
        })
        .map((card) => card.href),
    );
    expect(cut, `${width}px: chữ tràn khỏi thẻ`).toEqual([]);
  }
});

test("bài viết: mục lục trỏ đúng tiêu đề, bài gợi ý không lặp và không gồm bài đang đọc", async ({ page }) => {
  await page.goto("/vi/news/?motion=off");
  const urls = await page.locator(".news-featured, .news-card").evaluateAll((links) => links.map((a) => a.href));
  expect(urls.length).toBeGreaterThan(0);
  for (const url of urls) {
    await page.goto(`${url}?motion=off`);
    await expect(page.locator("h1"), url).toHaveCount(1);
    const suggested = await page
      .locator(".article-latest a, .article__related .news-card")
      .evaluateAll((links) => links.map((a) => a.href));
    expect(new Set(suggested).size, `${url}: bài lặp`).toBe(suggested.length);
    expect(suggested, url).not.toContain(url);
    const missing = await page
      .locator(".toc a")
      .evaluateAll((links) => links.map((a) => a.hash.slice(1)).filter((id) => !document.getElementById(id)));
    expect(missing, url).toEqual([]);
  }
});

test("thư viện ảnh: tường ảnh kín hàng, mọi ô mở được và chữ không tràn khỏi ô", async ({ page }) => {
  test.setTimeout(90_000);
  await page.goto("/vi/gallery/?motion=off");
  const albums = await page.locator(".photo-tile").evaluateAll((links) => links.map((a) => a.pathname));
  expect(albums.length).toBeGreaterThan(0);
  for (const width of [390, 800, 1440]) {
    await page.setViewportSize({ width, height: 900 });
    for (const path of ["/vi/gallery/", ...albums]) {
      await page.goto(`${path}?motion=off`);
      const walls = await page.locator(".photo-wall").evaluateAll((all) =>
        all.map((wall) => {
          const box = wall.getBoundingClientRect();
          const gap = parseFloat(getComputedStyle(wall).columnGap);
          const cells = [...wall.children].map((cell) => cell.getBoundingClientRect());
          // Diện tích các ô cộng khe phải bằng diện tích tường: thiếu là hở ô, thừa là chồng ô.
          const filled = cells.reduce((sum, c) => sum + (c.width + gap) * (c.height + gap), 0);
          const spill = [...wall.querySelectorAll(".photo-tile__text, .caption")].filter(
            (text) => text.getBoundingClientRect().top < text.closest("a").getBoundingClientRect().top - 1,
          ).length;
          return { ratio: filled / ((box.width + gap) * (box.height + gap)), spill };
        }),
      );
      expect(walls.length, path).toBeGreaterThan(0);
      for (const wall of walls) {
        expect(wall.ratio, `${path} @${width}`).toBeCloseTo(1, 1);
        expect(wall.spill, `${path} @${width}: chữ tràn`).toBe(0);
      }
    }
  }
});
