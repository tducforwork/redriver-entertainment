// Kiểm thử scripts/check-razor-format.mjs — chứng minh Razor nhiều cấp lồng nhau được xử lý.
// Chạy: node --test scripts/

import assert from "node:assert/strict";
import test from "node:test";
import { checkRazorText } from "./check-razor-format.mjs";

const rules = (text) => checkRazorText(text).map((problem) => problem.rule);

test("thẻ con không thụt dòng phải bị chặn dù indent là bội số 4", () => {
  assert.ok(rules("<section>\n<div>\n<p>Red River</p>\n</div>\n</section>\n").includes("child-indent"));
});

test("article và link con không được dồn trên cùng dòng", () => {
  assert.ok(rules('<article><a href="/vi/news">Tin tức</a></article>\n').includes("one-block-per-line"));
});

test("thẻ mở xuống dòng thuộc tính vẫn được ghép với thẻ đóng đúng", () => {
  const source = '<section>\n    <div\n        class="content">\n        <p>Red River</p>\n    </div>\n</section>\n';
  assert.deepEqual(checkRazorText(source), []);
});

// Razor 5 cấp lồng nhau, có directive, khối C#, vòng lặp, điều kiện và phần tử inline.
const GOOD = `@using Umbraco.Cms.Web.Common.PublishedModels
@inherits Umbraco.Cms.Web.Common.Views.UmbracoViewPage<HomePage>
@{
    Layout = "_Layout.cshtml";
    var linhVuc = Model.LinhVucNoiBat ?? Enumerable.Empty<LinhVuc>();
}

<section class="home-businesses">
    <div class="container">
        <h2 class="home-businesses__title">@Model.TieuDeLinhVuc</h2>
        @if (linhVuc.Any())
        {
            <ul class="home-businesses__grid">
                @foreach (var item in linhVuc)
                {
                    <li class="home-businesses__item">
                        <a href="@item.Url()" class="home-businesses__link">
                            <span class="home-businesses__name">@item.Ten</span>
                            <p class="home-businesses__desc">Xem <strong>chi tiết</strong> lĩnh vực.</p>
                        </a>
                    </li>
                }
            </ul>
        }
        else
        {
            <p class="home-businesses__empty">Chưa có lĩnh vực nào được công bố.</p>
        }
    </div>
</section>
`;

test("file Razor nhiều cấp đúng quy chuẩn thì không báo lỗi", () => {
  assert.deepEqual(checkRazorText(GOOD), []);
});

test("bắt lỗi dồn nhiều phần tử dạng khối vào một dòng", () => {
  const bad = `<div class="a"><div class="b"><p>Red River</p></div></div>\n`;
  assert.ok(rules(bad).includes("one-block-per-line"));
});

// Không có thẻ container, nên chỉ luật đếm phần tử khối bắt được trường hợp này.
test("bắt lỗi hai phần tử khối không phải container trên cùng dòng", () => {
  assert.deepEqual(rules("<p>Một</p><p>Hai</p>\n"), ["one-block-per-line"]);
});

test("cho phép phần tử inline nằm trong dòng văn bản", () => {
  const ok = `<p>Red River là <strong>doanh nghiệp</strong> đa ngành, xem <a href="/vi/about">giới thiệu</a>.</p>\n`;
  assert.deepEqual(checkRazorText(ok), []);
});

test("bắt lỗi thụt dòng không phải bội số của 4", () => {
  const bad = `<div>\n  <p>Hai dấu cách</p>\n</div>\n`;
  assert.ok(rules(bad).includes("indent"));
});

test("bắt lỗi tab", () => {
  const bad = `<div>\n\t<p>Tab</p>\n</div>\n`;
  assert.ok(rules(bad).includes("tab"));
});

test("bắt lỗi khoảng trắng cuối dòng", () => {
  assert.ok(rules(`<div>   \n</div>\n`).includes("trailing-space"));
});

test("bắt lỗi thiếu dòng trống cuối file", () => {
  assert.ok(rules(`<div>\n</div>`).includes("final-newline"));
});

test("bắt lỗi dòng quá dài", () => {
  const bad = `<div class="${"x".repeat(140)}">\n</div>\n`;
  assert.ok(rules(bad).includes("line-length"));
});

test("không báo lỗi dòng dài do URL không thể tách", () => {
  const ok = `<link rel="canonical" href="https://redriverco.com/vi/businesses/commercial-leasing/toa-nha-song-hong-gamuda-ha-noi" />\n`;
  assert.ok(!rules(ok).includes("line-length"));
});

test("bắt lỗi khối @{ } bị dồn một dòng", () => {
  assert.ok(rules(`@{ var x = 1; Layout = null; }\n`).includes("razor-block"));
});

test("bắt lỗi khối điều kiện bị dồn một dòng", () => {
  assert.ok(rules(`@if (Model.Hien) { <p>Có</p> }\n`).includes("razor-block"));
});

test("bắt lỗi thẻ đóng không căn cùng cấp với thẻ mở", () => {
  const bad = `<section>\n    <div>\n        <p>Nội dung</p>\n        </div>\n</section>\n`;
  assert.ok(rules(bad).includes("close-tag-indent"));
});

test("bắt lỗi thụt dư cấp", () => {
  const bad = "<section>\n    <div>\n            <p>A</p>\n    </div>\n</section>\n";
  assert.ok(rules(bad).includes("over-indent"));
});

test("bắt lỗi dấu đóng khối C# lệch cấp", () => {
  const bad = "@{\n    var a = 1;\n    }\n<p>A</p>\n";
  assert.ok(rules(bad).includes("brace-indent"));
});

test("bắt lỗi ký tự UTF-8 hỏng", () => {
  assert.ok(rules(`<p>Sông H�ng</p>\n`).includes("utf8"));
});

test("bỏ qua nội dung trong khối comment Razor", () => {
  const ok = `@*\n    <div><div>Ghi chú: markup cũ dồn một dòng, không tính lỗi.</div></div>\n*@\n<div>\n    <p>Thật</p>\n</div>\n`;
  assert.deepEqual(checkRazorText(ok), []);
});

test("thẻ void không bị tính là phần tử khối mở", () => {
  const ok = `<div class="row">\n    <input type="text" name="hoTen" />\n    <hr />\n</div>\n`;
  assert.deepEqual(checkRazorText(ok), []);
});
