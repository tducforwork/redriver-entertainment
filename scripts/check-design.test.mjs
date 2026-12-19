import { test } from "node:test";
import assert from "node:assert/strict";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import {
  checkContrast,
  checkForbidden,
  checkPage,
  checkTokensCss,
  checkTranslations,
  contrastRatio,
} from "./check-design.mjs";

const tokens = (pairs, extra = {}) => ({
  color: { a: { value: "#E51A28" }, b: { value: "#202320" }, w: { value: "#FFFFFF" }, ...extra },
  contrastPairs: pairs,
});

test("contrastRatio khớp số redriverco", () => {
  assert.equal(contrastRatio("#202320", "#FFFFFF"), 15.88);
  assert.equal(contrastRatio("#BE1622", "#FFFFFF"), 6.31);
});

test("checkContrast: brand-red trên than dưới 4,5 → lỗi nêu cặp", () => {
  const errors = checkContrast(tokens([{ fg: "a", bg: "b", min: 4.5, use: "x" }]));
  assert.equal(errors.length, 1);
  assert.ok(errors[0].includes("a/b"));
});

test("checkContrast: đạt ngưỡng → []", () => {
  assert.deepEqual(checkContrast(tokens([{ fg: "w", bg: "b", min: 4.5, use: "x" }])), []);
});

test("checkContrast: token không tồn tại → lỗi", () => {
  const errors = checkContrast(tokens([{ fg: "khong-co", bg: "b", min: 4.5, use: "x" }]));
  assert.ok(errors[0].includes("khong-co"));
});

test("checkContrast: token lồng trong nhóm dark vẫn tìm được", () => {
  const t = { color: { b: { value: "#202320" } }, dark: { "dark-text": { value: "#FFFFFF" } } };
  t.contrastPairs = [{ fg: "dark-text", bg: "b", min: 4.5, use: "x" }];
  assert.deepEqual(checkContrast(t), []);
});

test("checkTranslations: thiếu hoặc rỗng → lỗi; đủ → []", () => {
  assert.equal(checkTranslations('<p data-vi="Xin chào">Xin chào</p>').length, 1);
  assert.equal(checkTranslations('<p data-vi="Xin chào" data-en="">Xin chào</p>').length, 1);
  assert.equal(checkTranslations('<p data-en="Hello">Hello</p>').length, 1);
  assert.deepEqual(checkTranslations('<p data-vi="Xin chào" data-en="Hello">Xin chào</p>'), []);
});

function tempRoot() {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), "check-design-"));
  fs.writeFileSync(path.join(root, "a.css"), "");
  fs.writeFileSync(path.join(root, "khac.html"), '<h1 id="dau">x</h1>');
  return root;
}

test("checkPage: trang hợp lệ → []", () => {
  const root = tempRoot();
  const html = '<h1 id="x">A</h1><link href="a.css"><a href="khac.html#dau">b</a><a href="#x">c</a>';
  assert.deepEqual(checkPage("t.html", html, root), []);
});

test("checkPage: hai H1, ID trùng, file thiếu, anchor thiếu → bốn lỗi", () => {
  const root = tempRoot();
  const html =
    '<h1 id="x">A</h1><h1>B</h1><p id="x"></p><img src="khong-co.png"><a href="#dat-ve">d</a><a href="khac.html#khong">e</a>';
  const errors = checkPage("t.html", html, root);
  assert.ok(errors.some((e) => e.includes("H1")));
  assert.ok(errors.some((e) => e.includes("ID trùng")));
  assert.ok(errors.some((e) => e.includes("khong-co.png")));
  assert.ok(errors.some((e) => e.includes("#dat-ve")));
  assert.ok(errors.some((e) => e.includes("khac.html#khong")));
});

test("checkPage: link fonts.googleapis.com hoặc CDN → lỗi", () => {
  const root = tempRoot();
  assert.ok(checkPage("t.html", '<h1>A</h1><link href="https://fonts.googleapis.com/css">', root).length > 0);
  assert.ok(checkPage("t.html", '<h1>A</h1><script src="https://cdn.jsdelivr.net/x.js"></script>', root).length > 0);
});

test("checkTokensCss: lệch giá trị → lỗi nêu token; khớp → []", () => {
  const t = { color: { a: { value: "#FFFFFF", css: "--rr-a" } } };
  assert.deepEqual(checkTokensCss(t, ":root { --rr-a: #ffffff; }"), []);
  assert.ok(checkTokensCss(t, ":root { --rr-a: #000000; }")[0].includes("--rr-a"));
  assert.ok(checkTokensCss(t, ":root {}")[0].includes("--rr-a"));
});

test("checkForbidden: giá Tier cũ và tên đối tác cũ → lỗi; giá đơn lẻ → []", () => {
  assert.equal(checkForbidden("<td>Tier 1</td><td>100.000đ</td>").length, 1);
  assert.equal(checkForbidden("<p>Sheraton</p>").length, 1);
  assert.deepEqual(checkForbidden("<p>450.000đ</p>"), []);
});

test("assemblePage: chèn partial, đánh dấu mục đang xem, báo partial thiếu", async () => {
  const { assemblePage } = await import("./build-prototype.mjs");
  const partials = {
    header:
      '<a href="a" data-nav="events">E</a><button class="nav__trigger" type="button" data-nav="spaces">S</button>',
  };
  const out = assemblePage("<body><!-- include: header current=events --></body>", partials);
  assert.ok(out.includes('aria-current="page" data-nav="events"'));
  assert.ok(!out.includes("is-current"));
  const spaces = assemblePage("<!-- include: header current=spaces -->", partials);
  assert.ok(spaces.includes('class="nav__trigger is-current"'));
  assert.throws(() => assemblePage("<!-- include: footer -->", partials), /footer/);
});
