import assert from "node:assert/strict";
import test from "node:test";
import { DEMO_IMAGES, mediaName, missingSources, validate } from "./demo-images.mjs";

test("bảng ảnh demo hợp lệ: đủ alt VI/EN, chú thích, điểm lấy nét", () => {
  assert.deepEqual(validate(DEMO_IMAGES), []);
  assert.equal(DEMO_IMAGES.length, 14);
});

test("tệp nguồn tồn tại (nếu thư mục dữ liệu cũ có trên máy)", () => {
  assert.deepEqual(missingSources(DEMO_IMAGES), []);
});

test("validate bắt lỗi", () => {
  const bad = [
    {
      key: "a",
      source: "x/a.jpg",
      altVi: "",
      altEn: "e",
      captionVi: "c",
      captionEn: "c",
      focal: { left: 0.5, top: 0.5 },
    },
    {
      key: "a",
      source: "../a.jpg",
      altVi: "v",
      altEn: "x".repeat(130),
      captionVi: "c",
      captionEn: "c",
      focal: { left: 2, top: 0.5 },
    },
  ];
  const problems = validate(bad);
  assert.ok(problems.includes("a: thiếu altVi"));
  assert.ok(problems.includes("a: khóa trùng"));
  assert.ok(problems.includes("a: altEn dài hơn 125 ký tự"));
  assert.ok(problems.includes("a: điểm lấy nét ngoài [0,1]"));
  assert.ok(problems.includes("a: đường dẫn nguồn không hợp lệ"));
});

test("tên Media có tiền tố demo", () => assert.equal(mediaName("stage-wide"), "demo-stage-wide"));
