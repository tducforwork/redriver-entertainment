import assert from "node:assert/strict";
import test from "node:test";
import { assertLocalTarget } from "./test-target.mjs";

test("chấp nhận địa chỉ máy phát triển", () => {
  assert.equal(assertLocalTarget("https://localhost:44397").hostname, "localhost");
  assert.equal(assertLocalTarget("http://127.0.0.1:5180").hostname, "127.0.0.1");
  assert.equal(assertLocalTarget("http://[::1]:5180").hostname, "[::1]");
});

test("từ chối địa chỉ ngoài máy phát triển", () => {
  for (const url of [
    "https://example.com",
    "https://redriver-entertainment.com.vn",
    "https://localhost.evil.com",
    "https://evil.com/localhost",
    "https://user@evil.com",
  ])
    assert.throws(() => assertLocalTarget(url), /localhost|địa chỉ/i, url);
});

test("từ chối chuỗi không phải URL", () => {
  assert.throws(() => assertLocalTarget("không phải url"), /địa chỉ/i);
  assert.throws(() => assertLocalTarget(""), /địa chỉ/i);
});
