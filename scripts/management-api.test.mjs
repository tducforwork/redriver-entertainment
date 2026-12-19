import assert from "node:assert/strict";
import { test } from "node:test";
import { assertLocalhost, connect } from "./management-api.mjs";

test("chỉ nhận https://localhost", () => {
  assert.equal(assertLocalhost("https://localhost:44397").port, "44397");
  for (const url of [
    "http://localhost:5180",
    "https://localhost.example.com",
    "https://staging.example.com",
    "https://x@example.com",
  ])
    assert.throws(() => assertLocalhost(url));
});

test("connect dừng trước khi gửi mật khẩu khi máy chủ không phải localhost", async (t) => {
  const fetchMock = t.mock.method(globalThis, "fetch", async () => new Response(""));
  await assert.rejects(connect({ baseUrl: "https://staging.example.com", email: "a@b.c", password: "x" }));
  assert.equal(fetchMock.mock.callCount(), 0);
});
