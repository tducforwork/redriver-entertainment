import assert from "node:assert/strict";
import { test } from "node:test";
import {
  SEED_NODES,
  SITE_SETTINGS_ID,
  blockList,
  bodyFor,
  completeSeeded,
  fillEmpty,
  plan,
  publishSeeded,
  templateId,
  typeId,
  valuesFor,
  withReadOnly,
  withTemplate,
} from "./seed-noi-dung.mjs";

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

const eventNode = (slug) => SEED_NODES.find((n) => n.slug === slug);

test("trang có template theo alias; node dữ liệu không có", () => {
  const page = eventNode("sample-concert");
  assert.equal(bodyFor(page).template.id, templateId("eventPage"));
  assert.equal(bodyFor(SEED_NODES.find((n) => n.type === "artist")).template, null);
});

test("đủ năm sự kiện mẫu cho bốn tình huống vé và một sự kiện thiếu dữ liệu", () => {
  assert.deepEqual(eventNode("sample-website").shared.ticketMode, ["Đặt chỗ trên website"]);
  assert.equal(eventNode("sample-external").shared.externalTicketUrl, "https://example.com/ve");
  assert.match(eventNode("sample-past").shared.startAt, /^2026-/);
  assert.deepEqual(eventNode("sample-past").shared.noTicketDisplay, ["Vào cửa tự do"]);
  const bare = eventNode("sample-bare");
  for (const alias of ["doorsAt", "artists"]) assert.equal(bare.shared[alias], undefined);
  assert.ok(bare.nameVi.length > 60);
  assert.equal(eventNode("sample-concert").poster, "sample-poster");
});

test("withTemplate chỉ điền chỗ trống, không đổi giá trị", () => {
  const document = { template: null, values: [{ alias: "summary", value: "đã sửa" }], variants: [] };
  const updated = withTemplate(document, "abc");
  assert.deepEqual(updated.template, { id: "abc" });
  assert.deepEqual(updated.values, document.values);
  assert.equal(withTemplate(updated, "abc"), null);
});

test("publishSeeded: chỉ node seed còn nháp, cả hai ngôn ngữ, bỏ qua đối tác", async () => {
  const published = new Set([SEED_NODES[0].id]);
  const calls = [];
  const api = {
    async request(method, url, body) {
      const id = url.split("/")[2];
      if (method === "GET")
        return { status: 200, data: { variants: [{ state: published.has(id) ? "Published" : "Draft" }] } };
      calls.push({ id, cultures: body.publishSchedules.map((s) => s.culture) });
      return { status: 200 };
    },
  };
  assert.equal(await publishSeeded(api), calls.length);
  const ids = calls.map((c) => c.id);
  assert.ok(!ids.includes(SEED_NODES[0].id));
  assert.ok(!ids.includes(SEED_NODES.find((n) => n.type === "partner").id));
  assert.deepEqual(calls.find((c) => c.id === eventNode("sample-concert").id).cultures, ["vi-VN", "en-US"]);
});

test("completeSeeded: node đã xuất bản sạch được xuất bản lại; node đang có bản nháp thì không", async () => {
  const home = SEED_NODES[0];
  const about = SEED_NODES.find((n) => n.slug === "about");
  const states = new Map([
    [home.id, "Published"],
    [about.id, "PublishedPendingChanges"],
  ]);
  const published = [];
  const api = {
    async request(method, url) {
      const [, kind, id, action] = url.split("/");
      if (kind === "media") return { status: 200 };
      if (method === "GET")
        return states.has(id)
          ? { status: 200, data: { template: null, values: [], variants: [{ state: states.get(id) }] } }
          : { status: 404 };
      if (action === "publish") published.push(id);
      return { status: 200 };
    },
  };
  assert.equal(await completeSeeded(api), 2);
  assert.deepEqual(published, [home.id]);
});

test("blockList: mỗi ngôn ngữ một giá trị, expose đủ hai", () => {
  const list = blockList("blockStat", [{ label: ["Sức chứa", "Capacity"], value: ["MẪU 1", "SAMPLE 1"] }]);
  const [block] = list.contentData;
  assert.equal(block.contentTypeKey, typeId("blockStat"));
  assert.deepEqual(
    block.values.filter((v) => v.alias === "label").map((v) => v.culture),
    ["vi-VN", "en-US"],
  );
  assert.equal(list.layout["Umbraco.BlockList"][0].contentKey, block.key);
  assert.deepEqual(
    list.expose.map((e) => e.culture),
    ["vi-VN", "en-US"],
  );
});

test("fillEmpty chỉ điền trường trống", () => {
  const node = SEED_NODES.find((n) => n.slug === "grand-hall");
  const summary = { alias: "summary", culture: "vi-VN", segment: null, value: "đã sửa" };
  const filled = fillEmpty({ values: [summary] }, node);
  assert.equal(filled.values.find((v) => v.alias === "summary" && v.culture === "vi-VN").value, "đã sửa");
  assert.ok(filled.values.some((v) => v.alias === "specs"));
  assert.equal(fillEmpty(filled, node), null);
});

test("một không gian đủ phần, các không gian khác gần trống", () => {
  const space = (slug) => valuesFor(SEED_NODES.find((n) => n.slug === slug)).map((v) => v.alias);
  for (const alias of ["description", "eventTypes", "specs", "amenities", "gallery", "faq", "ctaNeed"])
    assert.ok(space("grand-hall").includes(alias), alias);
  for (const alias of ["description", "specs", "gallery", "faq"]) assert.ok(!space("bar").includes(alias), alias);
});

test("liên kết tới node tạo sau chỉ điền ở bước bổ sung", () => {
  const byId = new Set();
  for (const node of SEED_NODES) {
    for (const value of bodyFor(node).values)
      for (const item of Array.isArray(value.value) ? value.value : [])
        if (item?.type === "document") assert.ok(byId.has(item.unique), `${node.nameVi}: ${value.alias}`);
    byId.add(node.id);
  }
});
