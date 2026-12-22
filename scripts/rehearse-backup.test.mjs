import assert from "node:assert/strict";
import test from "node:test";
import { assertRestoreTarget, formatSteps, sampleFiles } from "./rehearse-backup.mjs";

test("chỉ phục hồi vào RedRiverEntDev_Restore", () => {
  assert.doesNotThrow(() => assertRestoreTarget("RedRiverEntDev_Restore"));
});

test("từ chối ghi đè database đang dùng hoặc tên lạ", () => {
  for (const name of [
    "RedRiverEntDev",
    "RedRiverEntClean",
    "master",
    "",
    "RedRiverEntDev_Restore2",
    "redriverentdev_restore; DROP",
  ])
    assert.throws(() => assertRestoreTarget(name), /đích phục hồi/i, name);
});

test("lấy mẫu tệp: ổn định, có thứ tự và không vượt số lượng", () => {
  const files = ["c", "a", "e", "b", "d"];
  assert.deepEqual(sampleFiles(files, 3), ["a", "b", "c"]);
  assert.deepEqual(sampleFiles(files, 10), ["a", "b", "c", "d", "e"]);
  assert.deepEqual(sampleFiles([], 3), []);
});

test("bảng bước: có tên, giây và tổng", () => {
  const out = formatSteps([
    { name: "BACKUP", seconds: 1.234, detail: "12 MB" },
    { name: "RESTORE", seconds: 2, detail: "" },
  ]);
  assert.match(out, /BACKUP\s*\|\s*1\.2\s*\|\s*12 MB/);
  assert.match(out, /Tổng\s*\|\s*3\.2/);
});
