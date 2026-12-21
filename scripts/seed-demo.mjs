// Dựng nội dung DEMO cho máy phát triển (P09-T01). MẶC ĐỊNH CHỈ XEM TRƯỚC, không ghi gì.
// Chạy: node --use-system-ca scripts/seed-demo.mjs [https://localhost:44397] [--execute] [--replace-samples]
//   --execute          tạo node demo, điền chữ vào node cấu trúc cố định, xuất bản, thêm hạng vé demo
//   --replace-samples  cũng chuyển 31 node "MẪU" vào thùng rác (xem trước trước, người dùng đồng ý trong chat)
// Điền vào node cấu trúc cố định chỉ thay ô còn trống hoặc còn chữ MẪU/SAMPLE/demo; không ghi đè chữ biên tập viên đã nhập.
// Hạng vé demo ghi bằng sqlcmd vào LocalDB (cần PowerShell; Bash không thấy LocalDB). Khóa theo ContentKey nên chạy lại an toàn.
import { fileURLToPath } from "node:url";
import { assertSafeTarget, deleteNodes, resolveLocalDbPipe, sqlcmd } from "./clean-dev-data.mjs";
import { FIXED } from "./demo-content/fixed.mjs";
import { DEMO_NODES, DEMO_TICKETS } from "./demo-content/nodes.mjs";
import { demoNodeId, sampleNodes } from "./demo-manifest.mjs";
import { connect, readAdminSecrets } from "./management-api.mjs";
import { nodeId, typeId, templateId } from "./seed-noi-dung.mjs";

const vi = "vi-VN";
const en = "en-US";
const pageTypes = new Set(["eventPage", "articlePage", "albumPage"]);
const invariantTypes = new Set(["dataFolder", "partner", "redirectRecord"]);
/** Ô trỏ tới node demo có thể chưa tồn tại lúc tạo: điền ở bước cập nhật. */
const LATER = new Set(["album", "relatedEvent", "pastItems", "newsItems", "featuredItems", "featuredArticle"]);

export const parentId = (parent) => (parent.startsWith("fixed:") ? nodeId(parent.slice(6)) : demoNodeId(parent));
const fixedId = (key) => nodeId(key);

const value = (alias, culture, v) => ({ alias, culture, segment: null, value: v });

/** Giá trị của một mục (node demo hoặc phần điền của node cố định). */
export function valuesOf(item) {
  const values = [];
  for (const [alias, v] of Object.entries({ ...item.shared, ...item.refs })) values.push(value(alias, null, v));
  for (const [alias, [inVi, inEn]] of Object.entries(item.localized ?? {}))
    values.push(value(alias, vi, inVi), value(alias, en, inEn));
  if (item.slug) values.push(value("umbracoUrlName", vi, item.slug), value("umbracoUrlName", en, item.slug));
  return values;
}

export function createBody(node, { withLater }) {
  const variant = (culture, name) => ({ culture, segment: null, name });
  const values = valuesOf(node).filter((v) => withLater || !LATER.has(v.alias));
  return {
    id: demoNodeId(node.key),
    parent: { id: parentId(node.parent) },
    documentType: { id: typeId(node.type) },
    template: pageTypes.has(node.type) ? { id: templateId(node.type) } : null,
    values,
    variants: invariantTypes.has(node.type)
      ? [variant(null, node.nameVi)]
      : [variant(vi, node.nameVi), variant(en, node.nameEn)],
  };
}

const isEmpty = (v) => v === undefined || v === null || v === "" || (Array.isArray(v) && v.length === 0);
const isSample = (v) => /MẪU|SAMPLE/.test(JSON.stringify(v ?? ""));

/** Trộn phần demo vào node cố định: thay ô trống hoặc còn chữ mẫu/demo; null khi không đổi gì. */
export function mergeFixed(document, item) {
  const same = (a, b) => a.alias === b.alias && (a.culture ?? null) === (b.culture ?? null);
  const replace = valuesOf(item).filter((demo) => {
    const current = document.values.find((x) => same(x, demo));
    return !current || isEmpty(current.value) || isSample(current.value) || item.force?.includes(demo.alias);
  });
  const changed = replace.filter((demo) => {
    const current = document.values.find((x) => same(x, demo));
    return !current || JSON.stringify(current.value) !== JSON.stringify(demo.value);
  });
  if (changed.length === 0) return null;
  return {
    ...document,
    values: [...document.values.filter((x) => !changed.some((demo) => same(x, demo))), ...changed],
  };
}

/** Câu SQL thêm cấu hình bán vé và hạng vé của một sự kiện, bỏ qua khi sự kiện đã có cấu hình. */
export function ticketSql(config) {
  const text = (s) => `N'${String(s ?? "").replaceAll("'", "''")}'`;
  const key = demoNodeId(config.event);
  const open = config.openFrom ? `'${config.openFrom}'` : "NULL";
  const tiers = config.tiers
    .map(
      (tier, i) =>
        `INSERT ticketing.TicketTiers (TicketEventId, NameVi, NameEn, DescriptionVi, DescriptionEn, Price, Capacity, SortOrder, IsActive) VALUES (@id, ${text(tier.nameVi)}, ${text(tier.nameEn)}, ${text(tier.descVi)}, ${text(tier.descEn)}, ${Number(tier.price)}, ${Number(tier.capacity)}, ${i + 1}, 1);`,
    )
    .join(" ");
  return (
    `IF NOT EXISTS (SELECT 1 FROM ticketing.TicketEvents WHERE ContentKey='${key}') BEGIN ` +
    `INSERT ticketing.TicketEvents (ContentKey, SalesEnabled, OpenFromUtc, CloseAtUtc, MaxPerBooking, PaymentNoteVi, PaymentNoteEn, CreatedUtc, UpdatedUtc) ` +
    `VALUES ('${key}', ${config.sales ? 1 : 0}, ${open}, NULL, ${Number(config.maxPerBooking)}, ${text(config.noteVi)}, ${text(config.noteEn)}, SYSUTCDATETIME(), SYSUTCDATETIME()); ` +
    `SET @id = SCOPE_IDENTITY(); ${tiers} END;`
  );
}

export const ticketScript = (configs) =>
  `SET XACT_ABORT ON; BEGIN TRAN; DECLARE @id int; ${configs.map(ticketSql).join(" ")} COMMIT;`;

async function publish(api, id, type) {
  const cultures = invariantTypes.has(type) ? [null] : [vi, en];
  const response = await api.request("PUT", `/document/${id}/publish`, {
    publishSchedules: cultures.map((culture) => ({ culture })),
  });
  if (response.status !== 200)
    throw new Error(`Không xuất bản được ${id}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
}

/** Tạo node demo còn thiếu (hai bước), xuất bản; trả số node tạo mới. */
export async function createDemoNodes(api, nodes = DEMO_NODES) {
  let created = 0;
  for (const node of nodes) {
    if ((await api.request("GET", `/document/${demoNodeId(node.key)}`)).status === 200) continue;
    const response = await api.request("POST", "/document", createBody(node, { withLater: false }));
    if (response.status !== 201)
      throw new Error(`Không tạo được ${node.nameVi}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
    created++;
  }
  for (const node of nodes) {
    const id = demoNodeId(node.key);
    const current = await api.request("GET", `/document/${id}`);
    const merged = mergeFixed(current.data, node);
    if (merged) {
      const response = await api.request("PUT", `/document/${id}`, {
        template: merged.template,
        values: merged.values,
        variants: merged.variants,
      });
      if (response.status !== 200)
        throw new Error(`Không cập nhật được ${node.nameVi}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
    }
    if (!current.data.variants.every((variant) => variant.state === "Published") || merged)
      await publish(api, id, node.type);
  }
  return created;
}

/** Điền chữ demo vào node cố định đã có và xuất bản lại; trả số node đã đổi. */
export async function fillFixedNodes(api, items = FIXED) {
  let changed = 0;
  for (const item of items) {
    const id = fixedId(item.key);
    const current = await api.request("GET", `/document/${id}`);
    if (current.status !== 200) continue;
    const merged = mergeFixed(current.data, item);
    if (!merged) continue;
    const response = await api.request("PUT", `/document/${id}`, {
      template: merged.template,
      values: merged.values,
      variants: merged.variants,
    });
    if (response.status !== 200)
      throw new Error(`Không điền được ${item.key}: HTTP ${response.status} ${JSON.stringify(response.data)}`);
    if (current.data.variants.every((variant) => variant.state === "Published"))
      await publish(api, id, current.data.documentType?.alias ?? "");
    changed++;
  }
  return changed;
}

export async function preview(api) {
  const missingDemo = [];
  for (const node of DEMO_NODES)
    if ((await api.request("GET", `/document/${demoNodeId(node.key)}`)).status !== 200) missingDemo.push(node.key);
  const fixed = [];
  const absent = [];
  for (const item of FIXED) {
    const current = await api.request("GET", `/document/${fixedId(item.key)}`);
    if (current.status !== 200) absent.push(item.key);
    else if (mergeFixed(current.data, item)) fixed.push(item.key);
  }
  const samples = [];
  for (const node of sampleNodes())
    if ((await api.request("GET", `/document/${node.id}`)).status === 200) samples.push(node);
  return { missingDemo, fixed, absent, samples };
}

async function main() {
  const args = process.argv.slice(2);
  const baseUrl = args.find((arg) => !arg.startsWith("--")) ?? "https://localhost:44397";
  const database = "RedRiverEntDev";
  const instance = "(localdb)\\MSSQLLocalDB";
  assertSafeTarget({ baseUrl, instance, database });
  const api = await connect({ baseUrl, ...readAdminSecrets() });
  const plan = await preview(api);
  console.log(`Node demo sẽ tạo: ${plan.missingDemo.length}/${DEMO_NODES.length}`);
  console.log(
    `Node cố định sẽ điền chữ demo: ${plan.fixed.length}/${FIXED.length} (${plan.fixed.join(", ") || "không"})`,
  );
  if (plan.absent.length) console.log(`Thiếu node cố định (chạy seed-noi-dung trước): ${plan.absent.join(", ")}`);
  console.log(`Cấu hình vé demo: ${DEMO_TICKETS.length} sự kiện (bỏ qua sự kiện đã có cấu hình)`);
  console.log(
    `Node MẪU còn lại: ${plan.samples.length}${args.includes("--replace-samples") ? " (sẽ chuyển vào thùng rác)" : ""}`,
  );
  if (!args.includes("--execute")) {
    console.log("Bản xem trước: chưa ghi gì. Thêm --execute để thực hiện (cần người dùng đồng ý).");
    return;
  }
  if (plan.absent.length) throw new Error("Chưa đủ node cố định; chạy seed-noi-dung.mjs --publish trước.");
  console.log(`Đã tạo ${await createDemoNodes(api)} node demo.`);
  console.log(`Đã điền chữ demo vào ${await fillFixedNodes(api)} node cố định.`);
  const pipe = resolveLocalDbPipe();
  sqlcmd(pipe, database, ticketScript(DEMO_TICKETS));
  console.log("Đã thêm cấu hình và hạng vé demo.");
  if (args.includes("--replace-samples")) {
    const nodes = plan.samples.map((node) => ({ id: node.id, label: node.nameVi, kind: "mẫu", area: "document" }));
    console.log(`Đã chuyển ${await deleteNodes(api, { nodes }, { permanent: false })} node MẪU vào thùng rác.`);
  }
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
