import assert from "node:assert/strict";
import test from "node:test";
import { SCENARIOS, assertTempDatabase, compareCounts, parseArgs, requireCounts } from "./check-migration.mjs";

test("chỉ nhận hai database tạm", () => {
  assert.doesNotThrow(() => assertTempDatabase("RedRiverEntMigEmpty"));
  assert.doesNotThrow(() => assertTempDatabase("RedRiverEntMigData"));
});

test("từ chối database dev, production và tên lạ", () => {
  for (const name of [
    "RedRiverEntDev",
    "RedRiverEntProd",
    "RedRiverEntStaging",
    "master",
    "",
    "RedRiverEntMigEmpty; DROP",
    "redriverentmigempty2",
  ])
    assert.throws(() => assertTempDatabase(name), /database tạm/i, name);
});

test("so sánh số dòng: giống nhau thì không có khác biệt", () => {
  const before = { "dbo.umbracoNode": 120, "ticketing.Bookings": 3 };
  assert.deepEqual(compareCounts(before, { ...before }), []);
});

test("so sánh số dòng: báo bảng thiếu, thừa hoặc đổi", () => {
  const diffs = compareCounts({ a: 1, b: 2, c: 3 }, { a: 1, b: 5, d: 9 });
  assert.deepEqual(diffs.sort(), ["b: 2 → 5", "c: 3 → (mất)", "d: (mới) → 9"].sort());
});

test("tham số: mặc định xem trước, --execute mới chạy thật", () => {
  assert.deepEqual(parseArgs(["--scenario", "empty"]), { scenario: "empty", execute: false });
  assert.deepEqual(parseArgs(["--scenario", "data", "--execute"]), { scenario: "data", execute: true });
  assert.throws(() => parseArgs(["--scenario", "lạ"]), /scenario/);
  assert.throws(() => parseArgs([]), /scenario/);
  assert.deepEqual(SCENARIOS, ["empty", "data", "script"]);
});

test("số dòng rỗng không được coi là đạt", () => {
  assert.throws(() => requireCounts({}), /không đọc được/i);
  assert.deepEqual(requireCounts({ "dbo.umbracoNode": 1 }), { "dbo.umbracoNode": 1 });
});
