// Diễn tập sao lưu và phục hồi database + Media (P10-T05). MẶC ĐỊNH CHỈ XEM TRƯỚC, không tạo gì.
// Chạy (PowerShell, đã `. ./scripts/Initialize-Environment.ps1`): node scripts/rehearse-backup.mjs [--execute]
// Quy trình: BACKUP COPY_ONLY RedRiverEntDev (chỉ đọc) → RESTORE VERIFYONLY → RESTORE thành RedRiverEntDev_Restore
// (KHÔNG ghi đè database đang dùng) → khởi động website trên bản phục hồi → so số dòng → nén/giải nén Media và so
// tổng kiểm tra mẫu → xóa bản phục hồi và tệp tạm. Chỉ in số lượng, giây và kích thước; không in dữ liệu khách.
import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { httpStatus, startSite, stopSite, waitHttp, waitReady } from "./dev-site.mjs";
import { ROOT, dropDatabaseSql, localDbPipe, makeSql, readCounts, restoreSql } from "./localdb.mjs";

const SOURCE_DATABASE = "RedRiverEntDev";
const RESTORE_DATABASE = "RedRiverEntDev_Restore";
const SITE_PORT = 5193;
const MEDIA_DIR = path.join(ROOT, "src", "RedRiver.Entertainment.Web", "wwwroot", "media");

export function assertRestoreTarget(name) {
  if (name !== RESTORE_DATABASE)
    throw new Error(`"${name}" không phải đích phục hồi được phép (chỉ ${RESTORE_DATABASE})`);
}

/** Lấy n tệp đầu theo thứ tự chữ cái (ổn định giữa các lần chạy). */
export function sampleFiles(files, n) {
  return [...files].sort().slice(0, n);
}

/** Bảng văn bản: bước | giây | ghi chú, kèm tổng. */
export function formatSteps(steps) {
  const total = steps.reduce((sum, step) => sum + step.seconds, 0);
  const rows = [...steps, { name: "Tổng", seconds: total, detail: "" }];
  return rows.map((row) => `${row.name.padEnd(34)} | ${row.seconds.toFixed(1).padStart(6)} | ${row.detail}`).join("\n");
}

function walk(dir) {
  return fs.readdirSync(dir, { withFileTypes: true }).flatMap((entry) => {
    const full = path.join(dir, entry.name);
    return entry.isDirectory() ? walk(full) : [full];
  });
}

const sha256 = (file) => createHash("sha256").update(fs.readFileSync(file)).digest("hex");
const megabytes = (bytes) => `${(bytes / 1024 / 1024).toFixed(1)} MB`;

async function execute() {
  assertRestoreTarget(RESTORE_DATABASE);
  const sql = makeSql(localDbPipe());
  const work = fs.mkdtempSync(path.join(os.tmpdir(), "rre-backup-"));
  const steps = [];
  const timed = async (name, fn) => {
    const start = performance.now();
    const detail = (await fn()) ?? "";
    steps.push({ name, seconds: (performance.now() - start) / 1000, detail });
  };
  const bak = path.join(work, "dev.bak");
  const bakSql = bak.replaceAll("\\", "/");
  let ok = true;
  const check = (label, pass, detail = "") => {
    console.log(`${pass ? "ĐẠT   " : "KHÔNG ĐẠT"} ${label}${detail ? ` — ${detail}` : ""}`);
    ok = ok && pass;
  };
  let child;
  try {
    const before = readCounts(sql, SOURCE_DATABASE);
    if (Object.keys(before).length === 0) throw new Error("Không đọc được số dòng của database nguồn");
    await timed("BACKUP (COPY_ONLY, CHECKSUM)", () => {
      sql(`BACKUP DATABASE [${SOURCE_DATABASE}] TO DISK = N'${bakSql}' WITH COPY_ONLY, INIT, CHECKSUM`);
      return `tệp ${megabytes(fs.statSync(bak).size)}`;
    });
    await timed("RESTORE VERIFYONLY (CHECKSUM)", () => {
      sql(`RESTORE VERIFYONLY FROM DISK = N'${bakSql}' WITH CHECKSUM`);
    });
    await timed(`RESTORE thành ${RESTORE_DATABASE}`, () => {
      sql(`IF DB_ID(N'${RESTORE_DATABASE}') IS NOT NULL ${dropDatabaseSql(RESTORE_DATABASE)}`);
      sql(restoreSql(sql, bakSql, RESTORE_DATABASE));
    });
    const after = readCounts(sql, RESTORE_DATABASE);
    const diffs = Object.keys(before).filter((table) => before[table] !== after[table]);
    check(
      "số dòng bản phục hồi bằng bản nguồn",
      diffs.length === 0,
      `${Object.keys(before).length} bảng; khác: ${diffs.join(", ") || "không"}`,
    );

    await timed("Website khởi động trên bản phục hồi", async () => {
      child = startSite(RESTORE_DATABASE, path.join(work, "site.log"), SITE_PORT);
      await waitReady(sql, RESTORE_DATABASE, child);
      await waitHttp(SITE_PORT, child);
      const status = await httpStatus(SITE_PORT, "/vi/");
      check("/vi/ trên bản phục hồi không lỗi 5xx", status < 500, `HTTP ${status}`);
      return `HTTP ${status}`;
    });
    stopSite(child);

    const zip = path.join(work, "media.zip");
    const extracted = path.join(work, "media-restored");
    await timed("Nén Media", () => {
      execFileSync(
        "pwsh",
        ["-NoProfile", "-Command", `Compress-Archive -Path '${MEDIA_DIR}\\*' -DestinationPath '${zip}' -Force`],
        { stdio: "ignore" },
      );
      return `tệp ${megabytes(fs.statSync(zip).size)}`;
    });
    await timed("Giải nén Media sang thư mục tạm", () => {
      execFileSync(
        "pwsh",
        ["-NoProfile", "-Command", `Expand-Archive -Path '${zip}' -DestinationPath '${extracted}' -Force`],
        { stdio: "ignore" },
      );
    });
    const original = walk(MEDIA_DIR).map((file) => path.relative(MEDIA_DIR, file));
    const restored = walk(extracted).map((file) => path.relative(extracted, file));
    check(
      "số tệp Media bằng nhau",
      original.length === restored.length && original.length > 0,
      `${original.length} tệp`,
    );
    const sample = sampleFiles(original, 10);
    const same = sample.filter(
      (rel) =>
        fs.existsSync(path.join(extracted, rel)) &&
        sha256(path.join(MEDIA_DIR, rel)) === sha256(path.join(extracted, rel)),
    );
    check("tổng kiểm tra mẫu Media khớp", same.length === sample.length, `${same.length}/${sample.length} tệp mẫu`);
  } finally {
    stopSite(child);
    sql(dropDatabaseSql(RESTORE_DATABASE));
    fs.rmSync(work, { recursive: true, force: true });
  }
  console.log(`\n${formatSteps(steps)}`);
  console.log(ok ? "KẾT QUẢ: ĐẠT" : "KẾT QUẢ: KHÔNG ĐẠT");
  process.exitCode = ok ? 0 : 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (process.argv.includes("--execute")) await execute();
  else {
    console.log("Diễn tập sao lưu/phục hồi (XEM TRƯỚC, thêm --execute để chạy thật)");
    [
      `BACKUP COPY_ONLY ${SOURCE_DATABASE} (chỉ đọc) sang tệp tạm, có CHECKSUM`,
      "RESTORE VERIFYONLY",
      `RESTORE thành ${RESTORE_DATABASE} (không ghi đè ${SOURCE_DATABASE})`,
      "Khởi động website trên bản phục hồi (cổng 5193), so số dòng",
      `Nén Media (${path.relative(ROOT, MEDIA_DIR)}), giải nén sang thư mục tạm, so số tệp và tổng kiểm tra mẫu`,
      `Xóa ${RESTORE_DATABASE} và tệp tạm; in thời gian từng bước`,
    ].forEach((step, i) => console.log(`  ${i + 1}. ${step}`));
  }
}
