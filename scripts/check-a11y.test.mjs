import assert from "node:assert/strict";
import test from "node:test";
import { TAGS, summarizeViolations } from "./check-a11y.mjs";

const violation = (id, impact, nodes = 1) => ({ id, impact, nodes: Array.from({ length: nodes }, () => ({})) });

test("critical và serious vào blocking; moderate, minor và không rõ mức vào other", () => {
  const result = summarizeViolations([
    { url: "/vi/", violations: [violation("a", "critical"), violation("b", "serious"), violation("c", "moderate")] },
    { url: "/en/", violations: [violation("d", "minor"), violation("e", null)] },
  ]);
  assert.deepEqual(
    result.blocking.map((v) => v.id),
    ["a", "b"],
  );
  assert.deepEqual(
    result.other.map((v) => v.id),
    ["c", "d", "e"],
  );
});

test("mỗi mục ghi trang chứa lỗi và số phần tử", () => {
  const result = summarizeViolations([{ url: "/vi/contact/", violations: [violation("label", "serious", 3)] }]);
  assert.equal(result.blocking[0].url, "/vi/contact/");
  assert.equal(result.blocking[0].nodes, 3);
});

test("danh sách rỗng hoặc trang không lỗi trả hai mảng rỗng", () => {
  assert.deepEqual(summarizeViolations([]), { blocking: [], other: [] });
  assert.deepEqual(summarizeViolations([{ url: "/vi/", violations: [] }]), { blocking: [], other: [] });
});

test("quét theo WCAG 2.2 AA: đủ thẻ A, AA, 2.1 AA, 2.2 AA", () => {
  for (const tag of ["wcag2a", "wcag2aa", "wcag21aa", "wcag22aa"]) assert.ok(TAGS.includes(tag), tag);
});
