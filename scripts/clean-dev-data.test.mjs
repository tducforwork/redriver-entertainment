import assert from "node:assert/strict";
import test from "node:test";
import {
  SQL_TABLES,
  assertSafeTarget,
  buildPlan,
  countQuery,
  deleteNodes,
  deleteStatements,
  describe,
  parseCounts,
} from "./clean-dev-data.mjs";
import { deletableNodes, sampleNodes } from "./demo-manifest.mjs";

const good = { baseUrl: "https://localhost:44397", instance: "(localdb)\\MSSQLLocalDB", database: "RedRiverEntDev" };

test("chỉ chạy với localhost, LocalDB và database development", () => {
  assert.doesNotThrow(() => assertSafeTarget(good));
  assert.throws(() => assertSafeTarget({ ...good, baseUrl: "https://staging.example.com" }));
  assert.throws(() => assertSafeTarget({ ...good, baseUrl: "http://localhost:5180" }));
  assert.throws(() => assertSafeTarget({ ...good, instance: "SQLPROD01" }));
  assert.throws(() => assertSafeTarget({ ...good, database: "RedRiverEntProd" }));
  assert.throws(() => assertSafeTarget({ ...good, database: "Master" }));
});

test("node mẫu: đều có tên bắt đầu MẪU, không có node cấu trúc", () => {
  const samples = sampleNodes();
  assert.ok(samples.length > 20);
  assert.ok(samples.every((node) => node.nameVi.startsWith("MẪU")));
  const ids = new Set(deletableNodes().map((node) => node.id));
  assert.equal(ids.size, deletableNodes().length, "id không trùng");
});

test("bảng xóa theo thứ tự con trước cha", () => {
  assert.ok(SQL_TABLES.indexOf("ticketing.BookingItems") < SQL_TABLES.indexOf("ticketing.Bookings"));
  assert.ok(SQL_TABLES.indexOf("ticketing.Bookings") < SQL_TABLES.indexOf("ticketing.TicketEvents"));
  assert.ok(SQL_TABLES.indexOf("ticketing.TicketTiers") < SQL_TABLES.indexOf("ticketing.TicketEvents"));
});

test("kế hoạch chỉ gồm node còn tồn tại và bảng có dòng; mô tả không chứa dữ liệu khách", () => {
  const nodes = deletableNodes();
  const existing = new Set(nodes.slice(0, 3).map((node) => node.id));
  const plan = buildPlan({
    nodes,
    existingIds: existing,
    counts: { "ticketing.Bookings": 4, "dbo.rrEmailOutbox": 0 },
    users: [{ name: "THU rrEditor" }],
  });
  assert.equal(plan.nodes.length, 3);
  assert.deepEqual(plan.tables, [{ table: "ticketing.Bookings", rows: 4 }]);
  const text = describe(plan);
  assert.match(text, /Node cần xóa: 3/);
  assert.match(text, /ticketing.Bookings: 4 dòng/);
  assert.doesNotMatch(text, /THU rrEditor/);
});

test("câu lệnh xóa chỉ nhắm đúng bảng có dòng, không có WHERE tự do", () => {
  const plan = { tables: [{ table: "ticketing.Bookings", rows: 2 }] };
  assert.deepEqual(deleteStatements(plan), ["DELETE FROM ticketing.Bookings;"]);
});

test("đọc số lượng từ sqlcmd", () => {
  assert.deepEqual(parseCounts("ticketing.Bookings=4\n\ndbo.rrEmailOutbox=0\nrác"), {
    "ticketing.Bookings": 4,
    "dbo.rrEmailOutbox": 0,
  });
  assert.match(countQuery(), /COUNT\(\*\)/);
});

test("deleteNodes: chuyển vào thùng rác, --permanent xóa hẳn, lỗi lạ dừng lại", async () => {
  const calls = [];
  const api = { request: async (method, url) => (calls.push(`${method} ${url}`), { status: 200 }) };
  const plan = { nodes: [{ id: "a", label: "A", kind: "mẫu", area: "document" }] };
  assert.equal(await deleteNodes(api, plan, { permanent: false }), 1);
  assert.deepEqual(calls, ["DELETE /document/a"]);
  calls.length = 0;
  await deleteNodes(api, plan, { permanent: true });
  assert.deepEqual(calls, ["DELETE /document/a", "DELETE /recycle-bin/document/a"]);
  const broken = { request: async () => ({ status: 500 }) };
  await assert.rejects(() => deleteNodes(broken, plan, { permanent: false }), /HTTP 500/);
});

test("pipeFrom đọc named pipe, trống khi LocalDB đang dừng", async () => {
  const { pipeFrom } = await import("./clean-dev-data.mjs");
  assert.equal(
    pipeFrom("State: Running\r\nInstance pipe name: np:\\\\.\\pipe\\LOCALDB#X\\tsql\\query\r\n"),
    "np:\\\\.\\pipe\\LOCALDB#X\\tsql\\query",
  );
  assert.equal(pipeFrom("State: Stopped\r\nInstance pipe name: \r\n"), null);
});

test("thư mục Media Demo nằm trong danh sách xóa và dùng đường dẫn media", async () => {
  const folder = deletableNodes().find((node) => node.area === "media");
  assert.equal(folder.label, "Demo");
  const calls = [];
  const api = { request: async (method, url) => (calls.push(`${method} ${url}`), { status: 200 }) };
  await deleteNodes(api, { nodes: [folder] }, { permanent: true });
  assert.deepEqual(calls, [`DELETE /media/${folder.id}`, `DELETE /recycle-bin/media/${folder.id}`]);
});
