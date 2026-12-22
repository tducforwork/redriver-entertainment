// Tiện ích LocalDB dùng chung cho công cụ kiểm thử Phase 10 (check-migration, rehearse-backup).
// Chỉ nói chuyện với LocalDB `MSSQLLocalDB` trên máy này; không in chuỗi kết nối.
import { execFileSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

export const INSTANCE = "(localdb)\\MSSQLLocalDB";
export const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

/** Khởi động LocalDB nếu đang dừng và trả tên named pipe của instance. */
export function localDbPipe() {
  const exe = fs
    .readdirSync("C:/Program Files/Microsoft SQL Server")
    .map((v) => `C:/Program Files/Microsoft SQL Server/${v}/Tools/Binn/SqlLocalDB.exe`)
    .find((file) => fs.existsSync(file));
  if (!exe) throw new Error("Không tìm thấy SqlLocalDB.exe");
  execFileSync(exe, ["start", "MSSQLLocalDB"], { stdio: "ignore" });
  const info = execFileSync(exe, ["info", "MSSQLLocalDB"], { encoding: "utf8" });
  const pipe = /Instance pipe name:\s*(\S+)/.exec(info)?.[1];
  if (!pipe) throw new Error("LocalDB chưa có named pipe");
  return pipe;
}

/** Trả hàm `sql(query, { database })` chạy bằng sqlcmd, đầu ra gọn (không tiêu đề). */
export function makeSql(pipe) {
  return (query, { database = "master" } = {}) =>
    execFileSync("sqlcmd", ["-S", pipe, "-E", "-C", "-b", "-d", database, "-h", "-1", "-W", "-s", "|", "-Q", query], {
      encoding: "utf8",
    }).trim();
}

export const COUNT_TABLES = [
  "dbo.umbracoNode",
  "dbo.umbracoContentVersion",
  "dbo.umbracoUser",
  "dbo.rrConsultRequest",
  "dbo.rrEmailOutbox",
  "ticketing.TicketEvents",
  "ticketing.TicketTiers",
  "ticketing.Bookings",
  "ticketing.BookingItems",
  "ticketing.BookingEvents",
];

/** Số dòng các bảng chính (chỉ số lượng, không đọc dữ liệu). Bảng chưa có thì bỏ qua. */
export function readCounts(sql, database) {
  const counts = {};
  for (const table of COUNT_TABLES) {
    const exists = sql(`SET NOCOUNT ON; SELECT CASE WHEN OBJECT_ID(N'${table}') IS NULL THEN 0 ELSE 1 END`, {
      database,
    });
    if (exists === "1") counts[table] = Number(sql(`SET NOCOUNT ON; SELECT COUNT_BIG(*) FROM ${table}`, { database }));
  }
  return counts;
}

/** Thư mục tệp dữ liệu mặc định của LocalDB, dấu `\`, không có dấu phân cách cuối. */
export function defaultDataPath(sql) {
  return sql("SET NOCOUNT ON; SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(260))").replace(
    /[\\/]+$/,
    "",
  );
}

/** Câu lệnh xóa database an toàn (đóng kết nối đang mở). Người gọi phải kiểm tên trước. */
export function dropDatabaseSql(name) {
  return `IF DB_ID(N'${name}') IS NOT NULL BEGIN ALTER DATABASE [${name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${name}]; END`;
}

/** Câu `RESTORE ... WITH MOVE` cho mọi tệp trong bản lưu, đặt tên theo database đích. */
export function restoreSql(sql, bak, database) {
  const files = sql(`SET NOCOUNT ON; RESTORE FILELISTONLY FROM DISK = N'${bak}'`)
    .split(/\r?\n/)
    .map((line) => line.split("|"))
    .filter((cols) => cols.length > 3);
  const dataDir = defaultDataPath(sql);
  const moves = files
    .map(
      ([logical, , type], i) => `MOVE N'${logical}' TO N'${dataDir}\\${database}_${i}.${type === "L" ? "ldf" : "mdf"}'`,
    )
    .join(", ");
  return `RESTORE DATABASE [${database}] FROM DISK = N'${bak}' WITH ${moves}, REPLACE`;
}
