import assert from "node:assert/strict";
import fs from "node:fs";
import test from "node:test";
import { FIXED } from "./demo-content/fixed.mjs";
import { DEMO_NODES, DEMO_TICKETS } from "./demo-content/nodes.mjs";
import { DEMO_FILLED_KEYS, DEMO_NODE_KEYS, demoNodeId, findMarkers } from "./demo-manifest.mjs";
import { DEMO_IMAGES } from "./demo-images.mjs";
import { POLICIES } from "./demo-content/policies.mjs";
import { createBody, mergeFixed, parentId, ticketScript, valuesOf } from "./seed-demo.mjs";
import { SEED_NODES, nodeId, typeId } from "./seed-noi-dung.mjs";

const typesDir = new URL("../src/RedRiver.Entertainment.Web/uSync/v17/ContentTypes/", import.meta.url);
const knownAliases = new Set(
  fs
    .readdirSync(typesDir)
    .flatMap((file) =>
      [...fs.readFileSync(new URL(file, typesDir), "utf8").matchAll(/<Alias>([^<]+)<\/Alias>/g)].map((m) => m[1]),
    ),
);
const demoKeys = new Set(DEMO_NODES.map((node) => node.key));
const fixedKeys = new Set(SEED_NODES.map((node) => node.id));

/** Mọi chuỗi trong cây giá trị. */
const strings = (v) =>
  typeof v === "string" ? [v] : v && typeof v === "object" ? Object.values(v).flatMap(strings) : [];

test("danh sách khóa trong manifest khớp nội dung demo", () => {
  assert.deepEqual(
    DEMO_NODE_KEYS,
    DEMO_NODES.map((node) => node.key),
  );
  assert.deepEqual(
    DEMO_FILLED_KEYS,
    FIXED.map((item) => item.key),
  );
});

test("khóa node demo không trùng, cha tồn tại, loại và ô có trong uSync", () => {
  assert.equal(demoKeys.size, DEMO_NODES.length);
  for (const node of DEMO_NODES) {
    assert.ok(
      demoKeys.has(node.parent) || fixedKeys.has(parentId(node.parent)),
      `${node.key}: không có cha ${node.parent}`,
    );
    assert.ok(typeId(node.type), `${node.key}: loại ${node.type}`);
    for (const alias of [...Object.keys(node.shared), ...Object.keys(node.localized)])
      assert.ok(knownAliases.has(alias), `${node.key}: ô ${alias} không có trong uSync`);
  }
});

test("node cố định có thật và ô có trong uSync", () => {
  for (const item of FIXED) {
    assert.ok(fixedKeys.has(nodeId(item.key)), `${item.key}: không phải node cố định`);
    for (const alias of [
      ...Object.keys(item.shared ?? {}),
      ...Object.keys(item.localized ?? {}),
      ...Object.keys(item.refs ?? {}),
    ])
      assert.ok(knownAliases.has(alias), `${item.key}: ô ${alias} không có trong uSync`);
  }
});

test("slug không trùng giữa các node cùng cha", () => {
  const seen = new Set();
  for (const node of DEMO_NODES.filter((n) => n.slug)) {
    const id = `${node.parent}/${node.slug}`;
    assert.ok(!seen.has(id), `slug trùng: ${id}`);
    seen.add(id);
  }
});

test("mọi tham chiếu node demo và ảnh demo đều tồn tại", () => {
  const imageIds = new Set(DEMO_IMAGES.map((image) => nodeId(`media:demo:${image.key}`)));
  const demoIds = new Set(DEMO_NODES.map((node) => demoNodeId(node.key)));
  const check = (label, v) => {
    if (Array.isArray(v)) return v.forEach((x) => check(label, x));
    if (v?.mediaKey) assert.ok(imageIds.has(v.mediaKey), `${label}: ảnh demo không tồn tại`);
    if (v?.type === "document")
      assert.ok(demoIds.has(v.unique) || fixedKeys.has(v.unique), `${label}: node không tồn tại`);
    if (v?.contentData) v.contentData.forEach((block) => block.values.forEach((x) => check(label, x.value)));
  };
  for (const item of [...DEMO_NODES, ...FIXED]) for (const v of valuesOf(item)) check(item.key, v.value);
});

test("văn bản demo không có dấu hiệu MẪU và có đủ bản tiếng Anh", () => {
  for (const item of [...DEMO_NODES, ...FIXED]) {
    for (const [alias, pair] of Object.entries(item.localized ?? {})) {
      assert.equal(pair.length, 2, `${item.key}.${alias}: cần [vi, en]`);
      assert.ok(
        strings(pair[0]).join("").trim() && strings(pair[1]).join("").trim(),
        `${item.key}.${alias}: thiếu một ngôn ngữ`,
      );
    }
    const text = strings(valuesOf(item).map((v) => v.value)).join(" ");
    assert.ok(
      !findMarkers(text.replace(/Demo — chưa xác nhận/g, "")).filter((name) => name !== "ô chờ công ty").length,
      `${item.key}: còn dấu hiệu mẫu`,
    );
  }
});

test("sự kiện: đủ các chế độ vé, có sự kiện đã qua và chưa tới ngày", () => {
  const events = DEMO_NODES.filter((node) => node.type === "eventPage");
  const modes = new Set(events.map((e) => e.shared.ticketMode[0]));
  assert.deepEqual([...modes].sort(), ["Không bán vé", "Liên kết ngoài", "Đặt chỗ trên website"]);
  const starts = events.map((e) => e.shared.startAt.slice(0, 10)).sort();
  assert.ok(starts[0] < "2026-12-21" && starts.at(-1) > "2026-12-31");
  for (const e of events.filter((x) => x.shared.ticketMode[0] === "Liên kết ngoài"))
    assert.match(e.shared.externalTicketUrl, /^https:\/\//);
});

test("hạng vé demo trỏ sự kiện có bán vé trên website", () => {
  for (const config of DEMO_TICKETS) {
    const event = DEMO_NODES.find((node) => node.key === config.event);
    assert.equal(event.shared.ticketMode[0], "Đặt chỗ trên website");
    assert.ok(
      config.tiers.length >= 1 && config.tiers.every((t) => t.price >= 0 && t.capacity > 0 && t.nameVi.length <= 150),
    );
  }
});

test("thân tạo node: cha, loại, template và hai ngôn ngữ; bước đầu bỏ ô trỏ node chưa có", () => {
  const event = DEMO_NODES.find((node) => node.key === "event-autumn-night");
  const first = createBody(event, { withLater: false });
  assert.equal(first.parent.id, nodeId("events"));
  assert.ok(first.template);
  assert.deepEqual(
    first.variants.map((v) => v.culture),
    ["vi-VN", "en-US"],
  );
  assert.ok(!first.values.some((v) => v.alias === "album"));
  assert.ok(createBody(event, { withLater: true }).values.some((v) => v.alias === "album"));
  assert.equal(
    createBody(
      DEMO_NODES.find((n) => n.key === "type-gala"),
      { withLater: false },
    ).template,
    null,
  );
});

test("mergeFixed: thay ô trống và chữ mẫu, giữ chữ biên tập viên", () => {
  const item = { key: "x", shared: { a: "demo-a", b: "demo-b" }, localized: { t: ["Việt", "English"] } };
  const document = {
    values: [
      { alias: "a", culture: null, value: "MẪU cũ" },
      { alias: "b", culture: null, value: "chữ do biên tập viên nhập" },
      { alias: "t", culture: "vi-VN", value: "" },
    ],
  };
  const merged = mergeFixed(document, item);
  const get = (alias, culture = null) => merged.values.find((v) => v.alias === alias && v.culture === culture)?.value;
  assert.equal(get("a"), "demo-a");
  assert.equal(get("b"), "chữ do biên tập viên nhập");
  assert.equal(get("t", "vi-VN"), "Việt");
  assert.equal(get("t", "en-US"), "English");
  assert.equal(mergeFixed(merged, item), null);
});

test("SQL vé: khóa theo ContentKey, thoát dấu nháy, giao dịch", () => {
  const sql = ticketScript([{ ...DEMO_TICKETS[0], noteVi: "Tên d'Artagnan" }]);
  assert.match(sql, /IF NOT EXISTS \(SELECT 1 FROM ticketing\.TicketEvents WHERE ContentKey=/);
  assert.ok(sql.includes("d''Artagnan"));
  assert.ok(sql.startsWith("SET XACT_ABORT ON; BEGIN TRAN;") && sql.endsWith("COMMIT;"));
  assert.equal((ticketScript(DEMO_TICKETS).match(/DECLARE @id/g) ?? []).length, 1);
  assert.equal((sql.match(/INSERT ticketing\.TicketTiers/g) ?? []).length, DEMO_TICKETS[0].tiers.length);
});

test("chính sách nháp: đủ VI/EN, có mục lục, ô chờ công ty hai ngôn ngữ, không khẳng định đã duyệt", () => {
  for (const policy of POLICIES) {
    const [vi, en] = policy.localized.body.map((v) => v.markup);
    for (const html of [vi, en]) assert.ok((html.match(/<h2>/g) ?? []).length >= 3, `${policy.key}: cần ít nhất 3 mục`);
    assert.match(vi, /\[chờ công ty: /);
    assert.match(en, /\[pending company: /);
    assert.deepEqual(findMarkers(vi).sort(), ["ô chờ công ty"]);
    assert.deepEqual(findMarkers(en).sort(), ["ô chờ công ty"]);
    assert.ok(policy.force.includes("updatedOn") && policy.shared.updatedOn);
  }
  const privacy = POLICIES.find((p) => p.key === "privacy").localized.body[0].markup;
  for (const data of ["họ tên", "email", "số điện thoại", "đặt chỗ"])
    assert.ok(privacy.includes(data), `privacy thiếu: ${data}`);
  assert.ok(POLICIES.find((p) => p.key === "terms").localized.body[0].markup.includes("Hủy, đổi vé"));
});

test("mergeFixed: ô trong force được ghi đè dù đã có giá trị", () => {
  const item = { key: "x", shared: { updatedOn: "2026-12-21 00:00:00" }, force: ["updatedOn"] };
  const merged = mergeFixed({ values: [{ alias: "updatedOn", culture: null, value: "2026-12-19 00:00:00" }] }, item);
  assert.equal(merged.values.find((v) => v.alias === "updatedOn").value, "2026-12-21 00:00:00");
});
