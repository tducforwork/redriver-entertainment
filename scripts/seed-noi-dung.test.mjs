import assert from "node:assert/strict";
import { test } from "node:test";
import { SEED_NODES, SITE_SETTINGS_ID, plan, typeId, valuesFor, withReadOnly } from "./seed-noi-dung.mjs";

test("database trống: đủ node, cha đứng trước con", () => {
  const nodes = plan(new Set());
  assert.equal(nodes.length, SEED_NODES.length);
  const seen = new Set();
  for (const node of nodes) {
    if (node.parentId) assert.ok(seen.has(node.parentId), `${node.nameVi} đứng trước cha`);
    seen.add(node.id);
  }
});

test("chạy lại: không tạo gì; chỉ tạo phần còn thiếu", () => {
  assert.deepEqual(plan(new Set(SEED_NODES.map((n) => n.id))), []);
  const [first, ...rest] = SEED_NODES;
  assert.deepEqual(plan(new Set(rest.map((n) => n.id))), [first]);
});

test("không trùng id và không trùng slug trong cùng nhánh", () => {
  assert.equal(new Set(SEED_NODES.map((n) => n.id)).size, SEED_NODES.length);
  const slugs = SEED_NODES.map((n) => `${n.parentId}/${n.slug ?? n.nameVi}`);
  assert.equal(new Set(slugs).size, slugs.length);
  assert.ok(SEED_NODES.some((n) => n.id === SITE_SETTINGS_ID && n.type === "siteSettings"));
});

test("đường dẫn khớp kế hoạch website mục 2.2", () => {
  const byId = new Map(SEED_NODES.map((n) => [n.id, n]));
  const route = (n) => (n.type === "homePage" ? [] : [...route(byId.get(n.parentId)), n.slug]);
  const routes = SEED_NODES.filter((n) => n.fixedRoute).map((n) => route(n).join("/"));
  assert.deepEqual(routes.sort(), [
    "",
    "about",
    "contact",
    "events",
    "gallery",
    "news",
    "privacy",
    "spaces",
    "spaces/bar",
    "spaces/equipment",
    "spaces/grand-hall",
    "spaces/vip-rooms",
    "terms",
  ]);
});

test("dữ liệu mẫu ghi rõ MẪU và giá trị theo đúng ngôn ngữ", () => {
  const event = SEED_NODES.find((n) => n.type === "eventPage");
  assert.match(event.nameVi, /^MẪU/);
  const values = valuesFor(event);
  assert.deepEqual(
    values.filter((v) => v.alias === "umbracoUrlName").map((v) => v.culture),
    ["vi-VN", "en-US"],
  );
  assert.equal(values.find((v) => v.alias === "ticketMode").culture, null);
  assert.match(typeId("eventPage"), /^[0-9a-f-]{36}$/);
});

test("khóa Cấu hình website: chỉ đọc, chạy lại không đổi", () => {
  const other = { $type: "DocumentPermissionPresentationModel", document: { id: "a" }, verbs: ["Umb.Document.Update"] };
  const group = { alias: "rrEditor", permissions: [other] };
  const locked = withReadOnly(group, "b");
  assert.deepEqual(locked.permissions[0], other);
  assert.deepEqual(locked.permissions[1].verbs, ["Umb.Document.Read", "Umb.Document.PropertyValue.Read"]);
  assert.equal(withReadOnly(locked, "b"), null);
});
