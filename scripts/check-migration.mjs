// Kiểm tra migration trên database tạm (P10-T04). MẶC ĐỊNH CHỈ XEM TRƯỚC, không tạo gì.
// Chạy (PowerShell, đã `. ./scripts/Initialize-Environment.ps1`):
//   node scripts/check-migration.mjs --scenario empty|data|script [--execute]
//   empty:  database trống → khởi động website → schema, nhóm quyền, ngôn ngữ, lịch sử EF đủ.
//   data:   bản sao RedRiverEntDev (BACKUP COPY_ONLY, chỉ đọc) → khởi động hai lần → số dòng không đổi.
//   script: `dotnet ef migrations script --idempotent` áp lên database trống và database có dữ liệu.
// Chỉ làm việc với RedRiverEntMigEmpty, RedRiverEntMigData trên LocalDB; xóa chúng và tệp tạm khi xong.
// Không in chuỗi kết nối, mật khẩu hay dữ liệu khách; chỉ in số lượng.
import { execFileSync, spawn } from "node:child_process";
import { randomBytes } from "node:crypto";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { assertLocalTarget } from "./test-target.mjs";

export const SCENARIOS = ["empty", "data", "script"];
const TEMP_DATABASES = new Set(["RedRiverEntMigEmpty", "RedRiverEntMigData"]);
const SOURCE_DATABASE = "RedRiverEntDev";
const INSTANCE = "(localdb)\\MSSQLLocalDB";
const SITE_PORT = 5192;
const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

export function assertTempDatabase(name) {
  if (!TEMP_DATABASES.has(name)) throw new Error(`"${name}" không phải database tạm được phép của kiểm tra migration`);
}

/** Trả danh sách khác biệt dạng "bảng: trước → sau"; rỗng nếu giống hệt. */
export function compareCounts(before, after) {
  const diffs = [];
  for (const table of Object.keys(before)) {
    if (!(table in after)) diffs.push(`${table}: ${before[table]} → (mất)`);
    else if (before[table] !== after[table]) diffs.push(`${table}: ${before[table]} → ${after[table]}`);
  }
  for (const table of Object.keys(after)) if (!(table in before)) diffs.push(`${table}: (mới) → ${after[table]}`);
  return diffs;
}

/** Chặn so sánh rỗng: không đọc được bảng nào thì không được báo đạt. */
export function requireCounts(counts) {
  if (Object.keys(counts).length === 0) throw new Error("Không đọc được số dòng của bảng nào");
  return counts;
}

export function parseArgs(argv) {
  const index = argv.indexOf("--scenario");
  const scenario = index >= 0 ? argv[index + 1] : undefined;
  if (!SCENARIOS.includes(scenario)) throw new Error(`Cần --scenario ${SCENARIOS.join("|")}`);
  return { scenario, execute: argv.includes("--execute") };
}

// ---- Phần chạy thật (cần LocalDB, sqlcmd, dotnet) ----

function localDbPipe() {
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

function makeSql(pipe) {
  return (query, { database = "master" } = {}) =>
    execFileSync("sqlcmd", ["-S", pipe, "-E", "-C", "-b", "-d", database, "-h", "-1", "-W", "-s", "|", "-Q", query], {
      encoding: "utf8",
    }).trim();
}

const COUNT_TABLES = [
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

function readCounts(sql, database) {
  const counts = {};
  for (const table of COUNT_TABLES) {
    const exists = sql(`SET NOCOUNT ON; SELECT CASE WHEN OBJECT_ID(N'${table}') IS NULL THEN 0 ELSE 1 END`, {
      database,
    });
    if (exists === "1") counts[table] = Number(sql(`SET NOCOUNT ON; SELECT COUNT_BIG(*) FROM ${table}`, { database }));
  }
  return counts;
}

function startSite(database, log) {
  const env = {
    ...process.env,
    ASPNETCORE_ENVIRONMENT: "Development",
    ConnectionStrings__umbracoDbDSN: `Server=${INSTANCE};Database=${database};Integrated Security=true;TrustServerCertificate=true`,
    ConnectionStrings__umbracoDbDSN_ProviderName: "Microsoft.Data.SqlClient",
    Umbraco__CMS__Unattended__InstallUnattended: "true",
    Umbraco__CMS__Unattended__UnattendedUserName: "Migration Check",
    Umbraco__CMS__Unattended__UnattendedUserEmail: "migration@redriver-entertainment.local",
    Umbraco__CMS__Unattended__UnattendedUserPassword: `Rr!9${randomBytes(18).toString("base64")}`,
    Umbraco__CMS__Unattended__UnattendedTelemetryLevel: "Minimal",
    Umbraco__CMS__Imaging__HMACSecretKey: randomBytes(64).toString("base64"),
  };
  const child = spawn(
    "dotnet",
    [
      "run",
      "--project",
      "src/RedRiver.Entertainment.Web",
      "-c",
      "Release",
      "--no-build",
      "--no-launch-profile",
      "--urls",
      `http://localhost:${SITE_PORT}`,
    ],
    { cwd: ROOT, env, stdio: ["ignore", "pipe", "pipe"] },
  );
  const sink = fs.createWriteStream(log, { flags: "a" });
  child.stdout.pipe(sink);
  child.stderr.pipe(sink);
  return child;
}

function stopSite(child) {
  if (!child || child.exitCode !== null) return;
  try {
    execFileSync("taskkill", ["/PID", String(child.pid), "/T", "/F"], { stdio: "ignore" });
  } catch {
    /* đã thoát */
  }
}

async function waitReady(sql, database, child, timeoutMs = 240_000) {
  const start = Date.now();
  while (Date.now() - start < timeoutMs) {
    if (child.exitCode !== null) throw new Error(`Website thoát sớm (mã ${child.exitCode})`);
    try {
      const ready = sql(
        "SET NOCOUNT ON; SELECT CASE WHEN OBJECT_ID(N'ticketing.__EFMigrationsHistory') IS NULL THEN 0 ELSE (SELECT COUNT(*) FROM ticketing.__EFMigrationsHistory) END",
        { database },
      );
      if (Number(ready) > 0) return;
    } catch {
      /* database chưa có bảng */
    }
    await new Promise((resolve) => setTimeout(resolve, 3000));
  }
  throw new Error("Hết thời gian chờ website sẵn sàng");
}

async function httpStatus(pathname) {
  const url = new URL(pathname, assertLocalTarget(`http://localhost:${SITE_PORT}`));
  return (await fetch(url, { redirect: "manual" })).status;
}

function checkRows(label, ok, detail) {
  console.log(`${ok ? "ĐẠT   " : "KHÔNG ĐẠT"} ${label}${detail ? ` — ${detail}` : ""}`);
  return ok;
}

async function runEmpty(sql, work) {
  const database = "RedRiverEntMigEmpty";
  assertTempDatabase(database);
  sql(`IF DB_ID(N'${database}') IS NOT NULL DROP DATABASE [${database}]; CREATE DATABASE [${database}];`);
  const child = startSite(database, path.join(work, "empty-site.log"));
  let ok = true;
  try {
    await waitReady(sql, database, child);
    const q = (query) => sql(`SET NOCOUNT ON; ${query}`, { database });
    const tables = q("SELECT COUNT(*) FROM sys.tables WHERE schema_id IN (SCHEMA_ID('ticketing'))");
    ok =
      checkRows("schema ticketing có 6 bảng (5 + __EFMigrationsHistory)", Number(tables) === 6, `${tables} bảng`) && ok;
    ok =
      checkRows(
        "EF có InitialTicketing",
        q("SELECT COUNT(*) FROM ticketing.__EFMigrationsHistory WHERE MigrationId LIKE '%InitialTicketing'") === "1",
      ) && ok;
    ok =
      checkRows(
        "bảng tư vấn và hàng đợi thư",
        q("SELECT COUNT(*) FROM sys.tables WHERE name IN ('rrConsultRequest','rrEmailOutbox')") === "2",
      ) && ok;
    const groups = q(
      "SELECT COUNT(*) FROM umbracoUserGroup WHERE userGroupAlias IN ('rrReviewer','rrEditor','rrTicketManager','rrTicketViewer')",
    );
    ok = checkRows("bốn nhóm quyền rr*", groups === "4", `${groups}/4`) && ok;
    const langs = q("SELECT COUNT(*) FROM umbracoLanguage");
    ok = checkRows("có ít nhất hai ngôn ngữ (uSync Settings)", Number(langs) >= 2, `${langs}`) && ok;
    const status = await httpStatus("/umbraco");
    ok = checkRows("/umbraco không lỗi 5xx", status < 500, `HTTP ${status}`) && ok;
  } finally {
    stopSite(child);
    sql(
      `IF DB_ID(N'${database}') IS NOT NULL BEGIN ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${database}]; END`,
    );
  }
  return ok;
}

async function runData(sql, work) {
  const database = "RedRiverEntMigData";
  assertTempDatabase(database);
  const bak = path.join(work, "source.bak").replaceAll("\\", "/");
  sql(`BACKUP DATABASE [${SOURCE_DATABASE}] TO DISK = N'${bak}' WITH COPY_ONLY, INIT, CHECKSUM`);
  const files = sql(`SET NOCOUNT ON; RESTORE FILELISTONLY FROM DISK = N'${bak}'`)
    .split(/\r?\n/)
    .map((line) => line.split("|"))
    .filter((cols) => cols.length > 3);
  // Tệp dữ liệu đặt cạnh tệp mặc định của LocalDB (thư mục tạm của Windows bị từ chối: lỗi 5105).
  const dataDir = sql(
    "SET NOCOUNT ON; SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(260))",
  ).replace(/[\\/]+$/, "");
  const moves = files
    .map(
      ([logical, , type], i) => `MOVE N'${logical}' TO N'${dataDir}\\${database}_${i}.${type === "L" ? "ldf" : "mdf"}'`,
    )
    .join(", ");
  sql(
    `IF DB_ID(N'${database}') IS NOT NULL DROP DATABASE [${database}]; RESTORE DATABASE [${database}] FROM DISK = N'${bak}' WITH ${moves}, REPLACE`,
  );
  let ok = true;
  try {
    const before = requireCounts(readCounts(sql, database));
    console.log("Số dòng trước:", JSON.stringify(before));
    for (const round of [1, 2]) {
      const child = startSite(database, path.join(work, `data-site-${round}.log`));
      try {
        await waitReady(sql, database, child);
        await new Promise((resolve) => setTimeout(resolve, 8000));
        const diffs = compareCounts(before, readCounts(sql, database));
        ok = checkRows(`lần khởi động ${round}: số dòng không đổi`, diffs.length === 0, diffs.join("; ")) && ok;
        const status = await httpStatus("/vi/");
        ok = checkRows(`lần khởi động ${round}: /vi/ không lỗi 5xx`, status < 500, `HTTP ${status}`) && ok;
      } finally {
        stopSite(child);
      }
      await new Promise((resolve) => setTimeout(resolve, 3000));
    }
    applyScript(database, generateScript(work));
    const diffs = compareCounts(before, readCounts(sql, database));
    ok =
      checkRows(
        "script EF idempotent áp lên bản có dữ liệu: số dòng không đổi",
        diffs.length === 0,
        diffs.join("; "),
      ) && ok;
  } finally {
    sql(
      `IF DB_ID(N'${database}') IS NOT NULL BEGIN ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${database}]; END`,
    );
  }
  return ok;
}

function generateScript(work) {
  const file = path.join(work, "ticketing-schema.sql");
  execFileSync(
    "dotnet",
    [
      "ef",
      "migrations",
      "script",
      "--idempotent",
      "--project",
      "src/RedRiver.Entertainment.Ticketing",
      "--startup-project",
      "tools/TicketingDesign",
      "--output",
      file,
    ],
    { cwd: ROOT, stdio: "ignore" },
  );
  return file;
}

function applyScript(database, file) {
  assertTempDatabase(database);
  execFileSync("sqlcmd", ["-S", localDbPipe(), "-E", "-C", "-b", "-d", database, "-i", file], { stdio: "ignore" });
}

async function runScript(sql, work) {
  const file = generateScript(work);
  let ok = true;
  for (const database of ["RedRiverEntMigEmpty"]) {
    assertTempDatabase(database);
    sql(`IF DB_ID(N'${database}') IS NOT NULL DROP DATABASE [${database}]; CREATE DATABASE [${database}];`);
    try {
      for (const round of [1, 2]) {
        applyScript(database, file);
        const tables = sql("SET NOCOUNT ON; SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID('ticketing')", {
          database,
        });
        ok = checkRows(`${database}: áp script lần ${round}`, Number(tables) === 6, `${tables} bảng`) && ok;
      }
      const outbox = sql("SET NOCOUNT ON; SELECT CASE WHEN OBJECT_ID(N'dbo.rrEmailOutbox') IS NULL THEN 1 ELSE 0 END", {
        database,
      });
      ok = checkRows(`${database}: script không tạo dbo.rrEmailOutbox`, outbox === "1") && ok;
    } finally {
      sql(
        `IF DB_ID(N'${database}') IS NOT NULL BEGIN ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${database}]; END`,
      );
    }
  }
  return ok;
}

async function main() {
  const { scenario, execute } = parseArgs(process.argv.slice(2));
  const plan = {
    empty: [
      "Tạo RedRiverEntMigEmpty",
      "Khởi động website bản Release trên http://localhost:5192 (cài Umbraco tự động, uSync Settings)",
      "Kiểm tra schema, nhóm quyền, ngôn ngữ, lịch sử EF",
      "Xóa database tạm",
    ],
    data: [
      `BACKUP COPY_ONLY ${SOURCE_DATABASE} (chỉ đọc) sang tệp tạm`,
      "RESTORE thành RedRiverEntMigData",
      "Khởi động website hai lần, rồi áp script EF idempotent; so số dòng các bảng",
      "Xóa database tạm và tệp tạm",
    ],
    script: [
      "Sinh script EF idempotent",
      "Áp hai lần lên RedRiverEntMigEmpty (bản có dữ liệu được kiểm ở kịch bản data)",
      "Xóa database tạm",
    ],
  }[scenario];
  console.log(`Kịch bản: ${scenario}${execute ? "" : " (XEM TRƯỚC, thêm --execute để chạy thật)"}`);
  plan.forEach((step, i) => console.log(`  ${i + 1}. ${step}`));
  if (!execute) return;
  const sql = makeSql(localDbPipe());
  const work = fs.mkdtempSync(path.join(os.tmpdir(), "rre-migration-"));
  try {
    const run = { empty: runEmpty, data: runData, script: runScript }[scenario];
    const ok = await run(sql, work);
    console.log(ok ? "KẾT QUẢ: ĐẠT" : "KẾT QUẢ: KHÔNG ĐẠT");
    process.exitCode = ok ? 0 : 1;
  } finally {
    fs.rmSync(work, { recursive: true, force: true });
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
