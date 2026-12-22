// Kiểm tra chuyển URL cũ trên website đang chạy theo bảng ở docs/phase-0/chuyen-url-va-du-lieu-cho.md (P09-T05).
// Chạy: node --use-system-ca scripts/check-redirects.mjs [https://localhost:44397] [--url-list <url-cu.txt>] [--out <tệp.md>]
// Mỗi dòng bảng kiểm: mã trả về, Location, và (với 301) địa chỉ đích trả 200; thêm biến thể hoa/thường, dấu "/" cuối,
// chuỗi truy vấn. Thoát mã 1 nếu có dòng sai. Không in dữ liệu khách (chỉ có đường dẫn công khai).
import fs from "node:fs";
import { fileURLToPath } from "node:url";

export const TABLE_FILE = new URL("../docs/phase-0/chuyen-url-va-du-lieu-cho.md", import.meta.url);

// Đọc bảng "URL cũ | Kết quả | URL mới" của tài liệu Phase 0.
export function parseTable(markdown) {
  const rows = [];
  for (const line of markdown.split(/\r?\n/)) {
    const cells = line.split("|").map((cell) => cell.trim());
    if (cells.length < 5) continue;
    const old = /^`(\/[^`]*)`$/.exec(cells[1]);
    if (!old || !/^\d{3}$/.test(cells[2])) continue;
    const target = /^`(\/[^`]*)`$/.exec(cells[3]);
    rows.push({ old: old[1], status: Number(cells[2]), target: target ? target[1] : null });
  }
  return rows;
}

// Mỗi dòng sinh ba lần thử: nguyên văn, hoa/thường + dấu "/" cuối, kèm chuỗi truy vấn.
export function variants(row) {
  const upper = row.old.length > 1 ? `${row.old.toUpperCase()}/` : row.old;
  return [
    { label: "nguyên văn", path: row.old },
    { label: "hoa/thường, dấu / cuối", path: upper },
    { label: "kèm chuỗi truy vấn", path: `${row.old}?utm_source=cu` },
  ];
}

async function fetchManual(base, path, fetchImpl) {
  const response = await fetchImpl(new URL(path, base), { redirect: "manual" });
  return { status: response.status, location: response.headers.get("location") };
}

export async function check(base, rows, fetchImpl = fetch) {
  const results = [];
  for (const row of rows) {
    for (const variant of variants(row)) {
      // Gốc "/" giữ chuỗi truy vấn theo Program.cs; chỉ yêu cầu đúng mã và đích.
      const got = await fetchManual(base, variant.path, fetchImpl);
      const expectedLocation = row.target;
      let ok = got.status === row.status;
      let note = "";
      if (ok && row.status === 301) {
        const location = got.location ? new URL(got.location, base).pathname : null;
        const wanted = expectedLocation;
        if (location?.replace(/\/$/, "") !== wanted.replace(/\/$/, "") && location !== wanted) {
          ok = false;
          note = `Location=${got.location}`;
        } else {
          const landing = await fetchManual(base, got.location, fetchImpl);
          if (landing.status !== 200) {
            ok = false;
            note = `đích trả ${landing.status}`;
          }
        }
      } else if (!ok) {
        note = `nhận ${got.status}`;
      }
      results.push({ old: row.old, variant: variant.label, expected: row.status, target: expectedLocation, ok, note });
    }
  }
  return results;
}

export function render(results) {
  const lines = ["| URL cũ | Cách thử | Mong đợi | Kết quả |", "| --- | --- | --- | --- |"];
  for (const r of results) {
    const expected = r.target ? `${r.expected} → ${r.target}` : String(r.expected);
    lines.push(`| \`${r.old}\` | ${r.variant} | ${expected} | ${r.ok ? "Đạt" : `Không đạt (${r.note})`} |`);
  }
  return lines.join("\n");
}

async function main() {
  const args = process.argv.slice(2);
  const option = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : null);
  const base = args.find((a, i) => /^https?:/.test(a) && args[i - 1] !== "--out") ?? "https://localhost:44397";
  const rows = parseTable(fs.readFileSync(TABLE_FILE, "utf8"));
  const listFile = option("--url-list");
  if (listFile) {
    const known = new Set(rows.map((row) => new URL(row.old, "http://x").pathname.toLowerCase()));
    const missing = fs
      .readFileSync(listFile, "utf8")
      .split(/\r?\n/)
      .map((line) => line.trim())
      .filter(Boolean)
      .map((line) => new URL(line, "http://x").pathname.toLowerCase())
      .filter((p) => !known.has(p) && p !== "/");
    if (missing.length) console.log(`Cảnh báo: ${missing.length} URL trong danh sách chưa có dòng trong bảng.`);
  }
  const results = await check(base, rows);
  const report = render(results);
  const out = option("--out");
  if (out) fs.writeFileSync(out, `${report}\n`);
  const failed = results.filter((r) => !r.ok);
  console.log(`check-redirects: ${rows.length} dòng bảng, ${results.length} lượt thử, ${failed.length} không đạt.`);
  for (const r of failed) console.log(`  KHÔNG ĐẠT ${r.old} [${r.variant}]: ${r.note}`);
  process.exitCode = failed.length ? 1 : 0;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) await main();
