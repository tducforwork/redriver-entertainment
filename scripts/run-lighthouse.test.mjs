import assert from "node:assert/strict";
import test from "node:test";
import { THRESHOLDS, evaluate, median, pagesFor } from "./run-lighthouse.mjs";

test("trung vị: số lượng lẻ, chẵn, một phần tử, không đổi thứ tự đầu vào", () => {
  assert.equal(median([3, 1, 2]), 2);
  assert.equal(median([4, 1, 3, 2]), 2.5);
  assert.equal(median([7]), 7);
  const input = [9, 1, 5];
  median(input);
  assert.deepEqual(input, [9, 1, 5]);
  assert.throws(() => median([]), /rỗng/);
});

const good = { performance: 90, lcp: 2500, cls: 0.1, tbt: 100 };

test("ngưỡng biên: 90 đạt, 89 không", () => {
  assert.equal(evaluate(good, THRESHOLDS).pass, true);
  const result = evaluate({ ...good, performance: 89 }, THRESHOLDS);
  assert.equal(result.pass, false);
  assert.match(result.failures.join(" "), /performance/i);
});

test("ngưỡng biên: LCP 2500 đạt, 2501 không", () => {
  assert.equal(evaluate({ ...good, lcp: 2500 }, THRESHOLDS).pass, true);
  const result = evaluate({ ...good, lcp: 2501 }, THRESHOLDS);
  assert.equal(result.pass, false);
  assert.match(result.failures.join(" "), /LCP/);
});

test("ngưỡng biên: CLS 0,1 đạt, 0,11 không", () => {
  assert.equal(evaluate({ ...good, cls: 0.1 }, THRESHOLDS).pass, true);
  const result = evaluate({ ...good, cls: 0.11 }, THRESHOLDS);
  assert.equal(result.pass, false);
  assert.match(result.failures.join(" "), /CLS/);
});

test("nhiều chỉ số vượt ngưỡng thì liệt kê đủ; TBT chỉ ghi nhận, không làm trượt", () => {
  const result = evaluate({ performance: 50, lcp: 9000, cls: 0.5, tbt: 99999 }, THRESHOLDS);
  assert.equal(result.failures.length, 3);
  assert.equal(evaluate({ ...good, tbt: 99999 }, THRESHOLDS).pass, true);
});

test("thiếu chỉ số thì không được tính là đạt", () => {
  const result = evaluate({ performance: 95, lcp: undefined, cls: 0 }, THRESHOLDS);
  assert.equal(result.pass, false);
  assert.match(result.failures.join(" "), /LCP/);
});

test("danh sách trang: dựng từ sitemap, hai ngôn ngữ cho Trang chủ và Chi tiết sự kiện", () => {
  const sitemap = [
    "/vi/",
    "/en/",
    "/vi/events/",
    "/vi/events/new-year-gala/",
    "/en/events/new-year-gala/",
    "/vi/news/",
    "/vi/news/a/",
    "/vi/gallery/",
    "/vi/gallery/x/",
    "/vi/spaces/",
    "/vi/spaces/grand-hall/",
    "/vi/contact/",
    "/vi/privacy/",
    "/en/news/",
  ];
  const pages = pagesFor(sitemap);
  for (const must of [
    "/vi/",
    "/en/",
    "/vi/events/",
    "/vi/events/new-year-gala/",
    "/en/events/new-year-gala/",
    "/vi/news/",
    "/vi/gallery/",
    "/vi/spaces/",
    "/vi/contact/",
  ])
    assert.ok(pages.includes(must), must);
  assert.ok(!pages.includes("/vi/privacy/"), "trang chính sách không thuộc trang chính");
  assert.equal(new Set(pages).size, pages.length);
});
