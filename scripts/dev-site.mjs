// Khởi động/dừng website development bản Release trên một database LocalDB chỉ định (công cụ kiểm thử Phase 10).
// Chuỗi kết nối và tài khoản tạm chỉ nằm trong biến môi trường của tiến trình con; không ghi ra tệp hay log.
import { execFileSync, spawn } from "node:child_process";
import { randomBytes } from "node:crypto";
import fs from "node:fs";
import { INSTANCE, ROOT } from "./localdb.mjs";
import { assertLocalTarget } from "./test-target.mjs";

export function startSite(database, log, port) {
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
      `http://localhost:${port}`,
    ],
    { cwd: ROOT, env, stdio: ["ignore", "pipe", "pipe"] },
  );
  const sink = fs.createWriteStream(log, { flags: "a" });
  child.stdout.pipe(sink);
  child.stderr.pipe(sink);
  return child;
}

export function stopSite(child) {
  if (!child || child.exitCode !== null) return;
  try {
    execFileSync("taskkill", ["/PID", String(child.pid), "/T", "/F"], { stdio: "ignore" });
  } catch {
    /* đã thoát */
  }
}

/** Chờ đến khi migration đặt vé đã ghi lịch sử EF (website đã khởi động xong phần dữ liệu). */
export async function waitReady(sql, database, child, timeoutMs = 240_000) {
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

export async function httpStatus(port, pathname) {
  const url = new URL(pathname, assertLocalTarget(`http://localhost:${port}`));
  return (await fetch(url, { redirect: "manual" })).status;
}

/** Chờ website nghe cổng và trả lời (bản phục hồi đã có lịch sử EF nên waitReady trả về ngay, trước khi Kestrel sẵn sàng). */
export async function waitHttp(port, child, timeoutMs = 180_000) {
  const start = Date.now();
  while (Date.now() - start < timeoutMs) {
    if (child.exitCode !== null) throw new Error(`Website thoát sớm (mã ${child.exitCode})`);
    try {
      await httpStatus(port, "/umbraco");
      return;
    } catch {
      /* chưa nghe cổng */
    }
    await new Promise((resolve) => setTimeout(resolve, 2000));
  }
  throw new Error("Hết thời gian chờ website nghe cổng");
}
