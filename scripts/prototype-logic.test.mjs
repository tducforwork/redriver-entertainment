// Test logic TypeScript của bộ mẫu Phase 1: esbuild gộp module vào thư mục tạm rồi import.
import assert from "node:assert/strict";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import test from "node:test";
import { pathToFileURL } from "node:url";
import * as esbuild from "esbuild";

const tsRoot = path.resolve(import.meta.dirname, "../docs/phase-1/prototype/src/ts");
const tempDir = fs.mkdtempSync(path.join(os.tmpdir(), "rre-prototype-"));

async function load(name) {
  const result = await esbuild.build({
    entryPoints: [path.join(tsRoot, `${name}.ts`)],
    bundle: true,
    format: "esm",
    platform: "neutral",
    write: false,
  });
  const file = path.join(tempDir, `${name}.mjs`);
  fs.writeFileSync(file, result.outputFiles[0].text);
  return import(pathToFileURL(file).href);
}

test.after(() => fs.rmSync(tempDir, { recursive: true, force: true }));

test("countdownParts: còn 1 ngày 2 giờ 3 phút", async () => {
  const { countdownParts } = await load("countdown");
  assert.deepEqual(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-19T10:57:00Z")), {
    days: 1,
    hours: 2,
    minutes: 3,
  });
});

test("countdownParts: đúng giờ bắt đầu → null", async () => {
  const { countdownParts } = await load("countdown");
  assert.equal(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-20T13:00:00Z")), null);
});

test("countdownParts: đã qua → null; còn dưới 1 phút → 1 phút, không hiện 00/00/00", async () => {
  const { countdownParts } = await load("countdown");
  assert.equal(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-21T00:00:00Z")), null);
  assert.deepEqual(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-20T12:59:30Z")), {
    days: 0,
    hours: 0,
    minutes: 1,
  });
});

test("nextTickDelay: cập nhật đúng lúc đổi phút và đúng giờ bắt đầu", async () => {
  const { nextTickDelay } = await load("countdown");
  const start = "2026-12-20T20:00:00+07:00";
  assert.equal(nextTickDelay([start], new Date("2026-12-20T12:59:30Z")), 30_000);
  assert.equal(nextTickDelay([start], new Date("2026-12-20T12:58:00Z")), 60_000);
  assert.equal(nextTickDelay([start, "2026-12-20T21:00:10+07:00"], new Date("2026-12-20T12:59:30Z")), 30_000);
  assert.equal(nextTickDelay([start], new Date("2026-12-20T13:00:00Z")), null);
});

test("countdownParts: chuỗi ngày sai → null", async () => {
  const { countdownParts } = await load("countdown");
  assert.equal(countdownParts("không phải ngày", new Date("2026-12-20T00:00:00Z")), null);
});

test("bookingTotal: 2×450000 + 1×300000", async () => {
  const { bookingTotal } = await load("booking");
  assert.deepEqual(
    bookingTotal(
      [
        { price: 450000, qty: 2 },
        { price: 300000, qty: 1 },
      ],
      10,
    ),
    { total: 1200000, count: 3, error: null },
  );
});

test("bookingTotal: 11 vé, tối đa 10 → over-max; đúng 10 → hợp lệ", async () => {
  const { bookingTotal } = await load("booking");
  assert.equal(bookingTotal([{ price: 1, qty: 11 }], 10).error, "over-max");
  assert.equal(bookingTotal([{ price: 1, qty: 10 }], 10).error, null);
});

test("bookingTotal: ô trống → 0, hợp lệ; số âm, số lẻ, chữ → invalid-qty dù dòng khác hợp lệ", async () => {
  const { bookingTotal } = await load("booking");
  assert.equal(
    bookingTotal(
      [
        { price: 100, qty: 2 },
        { price: 100, qty: "" },
      ],
      10,
    ).error,
    null,
  );
  for (const qty of ["2.5", "-1", "abc", Number.NaN]) {
    assert.deepEqual(
      bookingTotal(
        [
          { price: 100, qty: 2 },
          { price: 100, qty },
        ],
        10,
      ),
      {
        total: 200,
        count: 2,
        error: "invalid-qty",
      },
    );
  }
});

test("stepQuantity: về số nguyên kế tiếp, chặn 0 và tối đa", async () => {
  const { stepQuantity } = await load("booking");
  assert.equal(stepQuantity("2.5", 1, 10), 3);
  assert.equal(stepQuantity("2.5", -1, 10), 2);
  assert.equal(stepQuantity("", 1, 10), 1);
  assert.equal(stepQuantity("-3", 1, 10), 0);
  assert.equal(stepQuantity("0", -1, 10), 0);
  assert.equal(stepQuantity("10", 1, 10), 10);
});

test("bookingTotal: qty -1, '', 1.5, NaN → tính 0, báo invalid-qty", async () => {
  const { bookingTotal } = await load("booking");
  assert.deepEqual(
    bookingTotal(
      [
        { price: 100, qty: -1 },
        { price: 100, qty: "" },
        { price: 100, qty: 1.5 },
        { price: 100, qty: Number.NaN },
      ],
      10,
    ),
    { total: 0, count: 0, error: "invalid-qty" },
  );
});

test("contactPrefill: need trong danh sách, topic là khóa hợp lệ", async () => {
  const { contactPrefill } = await load("contact-prefill");
  assert.deepEqual(contactPrefill("?need=hall&topic=hoi-truong-lon"), { need: "hall", topic: "hoi-truong-lon" });
  assert.deepEqual(contactPrefill("?need=ticket-support"), { need: "ticket-support", topic: null });
});

test("contactPrefill: giá trị lạ bị bỏ qua", async () => {
  const { contactPrefill } = await load("contact-prefill");
  assert.deepEqual(contactPrefill("?need=admin&topic=<script>"), { need: null, topic: null });
  assert.deepEqual(contactPrefill("?need=HALL&topic=" + "a".repeat(81)), { need: null, topic: null });
  assert.deepEqual(contactPrefill(""), { need: null, topic: null });
});

test("topicName: khóa lạ và khóa thừa kế của object → null", async () => {
  const { topicName } = await load("contact-prefill");
  assert.equal(topicName("hoi-truong-lon", "en"), "Grand Hall");
  assert.equal(topicName("phong-vip", "vi"), "Phòng VIP");
  for (const key of ["constructor", "khong-co", null]) assert.equal(topicName(key, "vi"), null);
});
