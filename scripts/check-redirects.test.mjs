import assert from "node:assert/strict";
import fs from "node:fs";
import test from "node:test";
import { TABLE_FILE, check, parseTable, render, variants } from "./check-redirects.mjs";

const rows = parseTable(fs.readFileSync(TABLE_FILE, "utf8"));

test("đọc đủ bảng Phase 0: 18 dòng 301 và /login 410", () => {
  assert.equal(rows.length, 19);
  assert.equal(rows.filter((r) => r.status === 301).length, 18);
  assert.deepEqual(
    rows.find((r) => r.old === "/login"),
    { old: "/login", status: 410, target: null },
  );
  assert.equal(rows.find((r) => r.old === "/intro/gioi-thieu.introduce").target, "/vi/about");
});

test("mỗi dòng có ba cách thử", () => {
  assert.equal(variants(rows[1]).length, 3);
});

function fakeServer(table, broken = new Set()) {
  return async (url) => {
    const path = new URL(url).pathname.toLowerCase().replace(/(.)\/$/, "$1");
    if (broken.has(path)) return new Response(null, { status: 302, headers: { location: "/x" } });
    const row = table.find((r) => r.old.toLowerCase() === path);
    if (row?.status === 301) return new Response(null, { status: 301, headers: { location: row.target } });
    if (row) return new Response(null, { status: row.status });
    return new Response("ok", { status: 200 });
  };
}

test("máy chủ đúng bảng: mọi lượt đạt", async () => {
  const results = await check("http://x", rows, fakeServer(rows));
  assert.equal(results.filter((r) => !r.ok).length, 0);
  assert.equal(results.length, rows.length * 3);
});

test("máy chủ chuyển sai: bị bắt", async () => {
  const results = await check("http://x", rows, fakeServer(rows, new Set(["/intro/dich-vu.services"])));
  assert.ok(results.some((r) => !r.ok && r.old === "/intro/dich-vu.services"));
  assert.match(render(results), /Không đạt/);
});

test("đích 301 không trả 200 thì không đạt", async () => {
  const fetchImpl = async (url) => {
    const path = new URL(url).pathname;
    if (path === "/vi/about") return new Response("no", { status: 404 });
    return fakeServer(rows)(url);
  };
  const results = await check("http://x", [rows.find((r) => r.old === "/intro/gioi-thieu.introduce")], fetchImpl);
  assert.ok(results.every((r) => !r.ok && /đích trả 404/.test(r.note)));
});
