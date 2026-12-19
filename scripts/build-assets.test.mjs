// Kiểm thử scripts/build-assets.mjs. Chạy: node --test scripts/*.test.mjs

import assert from "node:assert/strict";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import test from "node:test";
import { buildAssets } from "./build-assets.mjs";

const build = async (minify) => {
  const outdir = fs.mkdtempSync(path.join(os.tmpdir(), "rrent-assets-"));
  await buildAssets({ outdir, minify });
  return (name) => fs.readFileSync(path.join(outdir, name));
};

test("sinh site.css và site.js với tên cố định", async () => {
  const read = await build(false);
  assert.match(read("site.css").toString(), /box-sizing/);
  assert.ok(read("site.js").length > 0);
});

test("bản phát hành được minify", async () => {
  const dev = (await build(false))("site.css").toString();
  const prod = (await build(true))("site.css").toString();
  assert.ok(prod.length < dev.length);
});

test("chép font và logo, không kèm kiểu dáng của bộ mẫu", async () => {
  const read = await build(false);
  assert.ok(read("fonts/plusjakartasans.ttf").length > 0);
  assert.ok(read("brand/redriver-logo-horizontal.png").length > 0);
  assert.doesNotMatch(read("site.css").toString(), /review-note/);
});
