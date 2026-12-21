// Dọn dữ liệu development trước khi nhập nội dung thật (P09-T06). MẶC ĐỊNH CHỈ XEM TRƯỚC, không ghi gì.
// Chạy: node --use-system-ca scripts/clean-dev-data.mjs [https://localhost:44397] [--execute] [--permanent]
//   --execute   thực hiện (chỉ khi người dùng đã đồng ý trong chat ngay trước khi chạy)
//   --permanent xóa hẳn khỏi thùng rác sau khi chuyển (mặc định: chuyển vào thùng rác, khôi phục được)
// Xóa: node MẪU và node demo tạo mới (theo khóa trong demo-manifest); mọi đơn vé, hạng vé, tư vấn, thư xếp hàng trong
// database development. Không xóa: node cấu trúc cố định (chỉ báo cáo còn chữ mẫu), cấu hình, tài khoản Backoffice
// (chỉ liệt kê tài khoản thử còn lại). Không in dữ liệu khách; chỉ in số lượng và khóa.
import { execFileSync } from "node:child_process";
import { fileURLToPath } from "node:url";
import { deletableNodes } from "./demo-manifest.mjs";
import { connect, readAdminSecrets } from "./management-api.mjs";

export const SQL_TABLES = [
  // Thứ tự xóa tôn trọng khóa ngoại: bảng con trước.
  "ticketing.BookingEvents",
  "ticketing.BookingItems",
  "ticketing.Bookings",
  "ticketing.TicketTiers",
  "ticketing.TicketEvents",
  "dbo.rrConsultRequest",
  "dbo.rrEmailOutbox",
];

/** Chặn chạy ngoài development: địa chỉ localhost, database RedRiverEnt* và LocalDB. */
export function assertSafeTarget({ baseUrl, instance, database }) {
  const url = new URL(baseUrl);
  if (url.protocol !== "https:" || url.hostname !== "localhost")
    throw new Error("clean-dev-data chỉ chạy với https://localhost:<cổng>");
  if (!/^\(localdb\)\\/i.test(instance)) throw new Error("clean-dev-data chỉ chạy trên SQL Server LocalDB");
  if (!/^RedRiverEnt(Dev|Rebuild|Clean)?[A-Za-z0-9_]*$/.test(database) || /prod|stag/i.test(database))
    throw new Error("Tên database không phải development");
}

/** Gom kết quả xem trước thành kế hoạch: node còn tồn tại, bảng có dòng. */
export function buildPlan({ nodes, existingIds, counts, users }) {
  return {
    nodes: nodes.filter((node) => existingIds.has(node.id)),
    tables: SQL_TABLES.map((table) => ({ table, rows: counts[table] ?? 0 })).filter((entry) => entry.rows > 0),
    users,
  };
}

export function describe(plan) {
  const lines = [`Node cần xóa: ${plan.nodes.length}`];
  for (const kind of ["mẫu", "demo", "media demo"]) {
    const group = plan.nodes.filter((node) => node.kind === kind);
    if (group.length) lines.push(`  - ${kind}: ${group.length}`);
  }
  lines.push(`Bảng có dòng cần xóa: ${plan.tables.length}`);
  for (const entry of plan.tables) lines.push(`  - ${entry.table}: ${entry.rows} dòng`);
  lines.push(`Tài khoản thử còn lại (không xóa, chỉ liệt kê): ${plan.users.length}`);
  return lines.join("\n");
}

/** Chuyển node vào thùng rác (khôi phục được); --permanent thì xóa hẳn khỏi thùng rác. */
export async function deleteNodes(api, plan, { permanent }) {
  let moved = 0;
  for (const node of plan.nodes) {
    const response = await api.request("DELETE", `/${node.area}/${node.id}`);
    // 404: đã bị xóa cùng node cha; coi như xong.
    if (response.status !== 200 && response.status !== 404)
      throw new Error(`Không xóa được node ${node.kind} ${node.label}: HTTP ${response.status}`);
    moved++;
    if (permanent) {
      const bin = await api.request("DELETE", `/recycle-bin/${node.area}/${node.id}`);
      if (bin.status !== 200 && bin.status !== 404)
        throw new Error(`Không xóa hẳn được node ${node.label}: HTTP ${bin.status}`);
    }
  }
  return moved;
}

export function deleteStatements(plan) {
  return plan.tables.map((entry) => `DELETE FROM ${entry.table};`);
}

export function pipeFrom(info) {
  const line = info.split(/\r?\n/).find((text) => /Instance pipe name/i.test(text));
  return line?.split(/:\s+/, 2)[1]?.trim() || null;
}

// LocalDB tự dừng khi rảnh: chưa có named pipe thì khởi động rồi hỏi lại.
export function resolveLocalDbPipe(name = "MSSQLLocalDB") {
  const info = () => execFileSync("sqllocaldb", ["info", name], { encoding: "utf8" });
  let pipe = pipeFrom(info());
  if (!pipe) {
    execFileSync("sqllocaldb", ["start", name], { encoding: "utf8" });
    pipe = pipeFrom(info());
  }
  if (!pipe) throw new Error("Không tìm thấy named pipe của LocalDB.");
  return pipe;
}

/** Chạy sqlcmd (xác thực Windows) và trả về stdout. Không nhận dữ liệu từ người dùng ngoài tên bảng cố định. */
export function sqlcmd(pipe, database, query) {
  return execFileSync("sqlcmd", ["-S", pipe, "-E", "-C", "-d", database, "-b", "-h", "-1", "-W", "-Q", query], {
    encoding: "utf8",
  });
}

export function parseCounts(output) {
  const counts = {};
  for (const line of output.split(/\r?\n/)) {
    const match = /^(\S+)=(\d+)$/.exec(line.trim());
    if (match) counts[match[1]] = Number(match[2]);
  }
  return counts;
}

export function countQuery() {
  const parts = SQL_TABLES.map((table) => `SELECT '${table}='+CAST(COUNT(*) AS varchar) FROM ${table}`);
  return `SET NOCOUNT ON; ${parts.join("; ")};`;
}

async function main() {
  const args = process.argv.slice(2);
  const baseUrl = args.find((arg) => !arg.startsWith("--")) ?? "https://localhost:44397";
  const execute = args.includes("--execute");
  const database = "RedRiverEntDev";
  const instance = "(localdb)\\MSSQLLocalDB";
  assertSafeTarget({ baseUrl, instance, database });

  const api = await connect({ baseUrl, ...readAdminSecrets() });
  const nodes = deletableNodes();
  const existingIds = new Set();
  for (const node of nodes)
    if ((await api.request("GET", `/${node.area}/${node.id}`)).status === 200) existingIds.add(node.id);

  const pipe = resolveLocalDbPipe();
  const counts = parseCounts(sqlcmd(pipe, database, countQuery()));
  const userList = await api.request("GET", "/user?take=200");
  const users = (userList.data?.items ?? []).filter(
    (user) => /^thu-/i.test(user.email ?? "") || /^THU /.test(user.name ?? ""),
  );
  const plan = buildPlan({ nodes, existingIds, counts, users });

  console.log(describe(plan));
  if (!execute) {
    console.log("Đây là bản xem trước: chưa xóa gì. Thêm --execute để thực hiện (cần người dùng đồng ý).");
    return;
  }
  const moved = await deleteNodes(api, plan, { permanent: args.includes("--permanent") });
  console.log(`Đã chuyển ${moved} node vào thùng rác${args.includes("--permanent") ? " và xóa hẳn" : ""}.`);
  const statements = deleteStatements(plan);
  if (statements.length) {
    sqlcmd(pipe, database, `SET XACT_ABORT ON; BEGIN TRAN; ${statements.join(" ")} COMMIT;`);
    console.log(`Đã xóa dữ liệu ở ${statements.length} bảng.`);
  }
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
