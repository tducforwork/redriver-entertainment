// Kiểm thử phần logic của giao diện website thật (Frontend/ts). Chạy: node --test scripts/*.test.mjs
import assert from "node:assert/strict";
import { fileURLToPath } from "node:url";
import test from "node:test";
import * as esbuild from "esbuild";

const source = fileURLToPath(new URL("../src/RedRiver.Entertainment.Web/Frontend/ts/", import.meta.url));

async function load(name) {
  const built = await esbuild.build({
    entryPoints: [`${source}${name}.ts`],
    format: "esm",
    write: false,
    bundle: true,
  });
  return import(`data:text/javascript,${encodeURIComponent(built.outputFiles[0].text)}`);
}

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

test("countdownParts: còn dưới 1 phút → 1 phút", async () => {
  const { countdownParts } = await load("countdown");
  assert.deepEqual(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-20T12:59:30Z")), {
    days: 0,
    hours: 0,
    minutes: 1,
  });
});

test("video mở đầu: không tải khi giảm chuyển động hoặc ?motion=off", async () => {
  const { heroVideoAllowed } = await load("hero-video");
  assert.equal(heroVideoAllowed(false, false), true);
  assert.equal(heroVideoAllowed(true, false), false);
  assert.equal(heroVideoAllowed(false, true), false);
});

test("video mở đầu không tải được thì gỡ, còn lại ảnh chờ", async () => {
  const children = [];
  const holder = { dataset: { heroVideo: "/media/loi.mp4" }, append: (node) => children.push(node) };
  globalThis.document = {
    querySelector: () => holder,
    createElement: () => {
      const video = { addEventListener: (_, handler) => (video.fail = handler) };
      video.remove = () => children.splice(children.indexOf(video), 1);
      return video;
    },
  };
  globalThis.window = { matchMedia: () => ({ matches: false }), location: { search: "" } };
  try {
    const { initHeroVideo } = await load("hero-video");
    initHeroVideo();
    assert.equal(children.length, 1);
    children[0].fail();
    assert.equal(children.length, 0);
  } finally {
    delete globalThis.document;
    delete globalThis.window;
  }
});

test("countText: chỉ chạy phần số, giữ phần đi kèm và dấu phân nhóm", async () => {
  const { countText } = await load("count-up");
  assert.equal(countText("60+", 0), "0+");
  assert.equal(countText("60+", 0.5), "30+");
  assert.equal(countText("60+", 1), "60+");
  assert.equal(countText("2.400", 0.5), "1.200");
  assert.equal(countText("2.400", 0.1), "240");
  assert.equal(countText("4,5", 0.5), "4,5");
  assert.equal(countText("Tầng 6", 0.5), "Tầng 6");
  assert.equal(countText("Miễn phí", 0.5), "Miễn phí");
});

test("swipeStep: vuốt trái sang ảnh sau, vuốt phải về ảnh trước, vuốt ngắn hoặc dọc thì bỏ qua", async () => {
  const { swipeStep } = await load("swipe");
  assert.equal(swipeStep(-60, 5), 1);
  assert.equal(swipeStep(60, 5), -1);
  assert.equal(swipeStep(30, 0), 0);
  assert.equal(swipeStep(50, 80), 0);
  assert.equal(swipeStep(-60, 5, 1.5), 0);
  assert.equal(swipeStep(-60, 5, 1), 1);
});

test("booking subtotal: nhiều hạng, số lượng 0, giá 0, dữ liệu sai", async () => {
  const { subtotal } = await load("booking");
  assert.equal(subtotal([]), 0);
  assert.equal(
    subtotal([
      { price: 350000, quantity: 2 },
      { price: 100000, quantity: 3 },
      { price: 999, quantity: 0 },
    ]),
    1000000,
  );
  assert.equal(subtotal([{ price: 0, quantity: 4 }]), 0);
  assert.equal(
    subtotal([
      { price: 100, quantity: -1 },
      { price: 100, quantity: 1.5 },
      { price: Number.NaN, quantity: 1 },
    ]),
    0,
  );
});

test("booking checkBooking: cùng quy tắc máy chủ", async () => {
  const { checkBooking } = await load("booking");
  const ok = { name: "A", phone: "0912 345 678", email: "a@b.vn", note: "", consent: true, quantities: [1, 0] };
  assert.deepEqual(checkBooking(ok, 10), {});
  assert.equal(checkBooking({ ...ok, quantities: [0, 0] }, 10).tickets, "required");
  assert.equal(checkBooking({ ...ok, quantities: [6, 5] }, 10).tickets, "range");
  assert.equal(checkBooking({ ...ok, quantities: [-1] }, 10).tickets, "range");
  assert.equal(checkBooking({ ...ok, phone: "123" }, 10).phone, "short");
  assert.equal(checkBooking({ ...ok, phone: "abc12345678" }, 10).phone, "format");
  assert.equal(checkBooking({ ...ok, email: "a@b" }, 10).email, "format");
  assert.equal(checkBooking({ ...ok, email: "" }, 10).email, "required");
  assert.equal(checkBooking({ ...ok, consent: false }, 10).consent, "required");
  assert.equal(checkBooking({ ...ok, name: "x".repeat(101) }, 10).name, "long");
  assert.equal(checkBooking({ ...ok, note: "x".repeat(1001) }, 10).note, "long");
});
