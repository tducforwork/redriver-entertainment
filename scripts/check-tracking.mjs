import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

export function checkTracking(plan, log) {
  const plannedTasks = [...plan.matchAll(/^#### (P\d{2}-T\d{2}) — /gm)].map((match) => match[1]);
  const checklist = log.split("## 3. Checklist và kết quả theo phase")[1]?.split("## 4. Nhật ký các phiên làm việc")[0];
  assert(checklist, "Thiếu vùng checklist trong nhật ký.");

  const taskMatches = [...checklist.matchAll(/^- \[([ x])\] \*\*(P\d{2}-T\d{2}) — .+\*\*/gm)];
  const actualTasks = taskMatches.map((match) => match[2]);
  assert.equal(new Set(plannedTasks).size, plannedTasks.length, "Trùng mã trong kế hoạch.");
  assert.equal(new Set(actualTasks).size, actualTasks.length, "Trùng mã trong nhật ký.");
  assert.deepEqual(actualTasks, plannedTasks, "Checklist khác kế hoạch hoặc sai thứ tự.");

  const statuses = new Set(["Chưa làm", "Đang làm", "Hoàn thành", "Bị chặn", "Không áp dụng"]);
  const phaseStatuses = new Set([
    "Chưa bắt đầu",
    "Đang làm",
    "Bị chặn",
    "Hoàn thành kỹ thuật — chờ nội dung/duyệt",
    "Hoàn thành",
  ]);
  const totals = Array.from({ length: 12 }, () => ({
    total: 0,
    done: 0,
    statuses: [],
  }));

  for (const [index, match] of taskMatches.entries()) {
    const taskId = match[2];
    const phase = Number(taskId.slice(1, 3));
    assert(phase >= 0 && phase < 12, `Phase không hợp lệ: ${taskId}`);
    const body = checklist.slice(match.index + match[0].length, taskMatches[index + 1]?.index ?? checklist.length);
    const field = (name) => body.match(new RegExp(`^\\s+- ${name}: (.+)$`, "m"))?.[1]?.trim();
    const state = field("Trạng thái")?.replace(/\.$/, "");
    assert(statuses.has(state), `Trạng thái task không hợp lệ: ${taskId}`);
    for (const name of ["Công việc", "Kết quả", "Bằng chứng", "Tồn đọng"]) {
      assert(field(name), `Thiếu ${name}: ${taskId}`);
    }
    const checked = match[1] === "x";
    assert.equal(checked, state === "Hoàn thành", `Checkbox sai trạng thái: ${taskId}`);
    if (checked) {
      assert(!/^Chưa\b/iu.test(field("Kết quả")), `Thiếu kết quả: ${taskId}`);
      assert(!/^Chưa\b/iu.test(field("Bằng chứng")), `Thiếu bằng chứng: ${taskId}`);
    }
    if (state === "Không áp dụng") {
      assert(!/^Chưa\b/iu.test(field("Tồn đọng")), `Thiếu lý do không áp dụng: ${taskId}`);
    }
    totals[phase].total += 1;
    totals[phase].done += checked ? 1 : 0;
    totals[phase].statuses.push(state);
  }

  const rows = [...log.matchAll(/^\|\s*(\d+) — [^|]+\|\s*([^|]+?)\s*\|\s*(\d+)\/(\d+)\s*\|/gm)];
  assert.equal(rows.length, 12, "Bảng tổng hợp phải có 12 phase.");
  assert.equal(new Set(rows.map((row) => row[1])).size, 12, "Trùng phase trong bảng.");
  for (const row of rows) {
    const phase = Number(row[1]);
    const state = row[2].trim();
    const counts = totals[phase];
    assert(counts?.total, `Phase không có task: ${phase}`);
    assert(phaseStatuses.has(state), `Trạng thái phase không hợp lệ: ${phase}`);
    assert.equal(Number(row[3]), counts.done, `Sai số task xong: Phase ${phase}`);
    assert.equal(Number(row[4]), counts.total, `Sai tổng task: Phase ${phase}`);
    const section = checklist.split(`### Phase ${phase} — `)[1]?.split(/### Phase \d+ — /)[0];
    assert(section, `Thiếu section Phase ${phase}`);
    assert(section.includes(`**Trạng thái:** ${state}.`), `Trạng thái phase khác bảng: ${phase}`);
    assert(plan.includes(`id="phase-${phase}"`), `Thiếu anchor kế hoạch: ${phase}`);
    assert(log.includes(`id="phase-${phase}"`), `Thiếu anchor nhật ký: ${phase}`);
    if (state === "Chưa bắt đầu") {
      assert(
        counts.statuses.every((value) => value === "Chưa làm"),
        `Phase chưa bắt đầu nhưng task đã thay đổi: ${phase}`,
      );
    }
    if (state === "Hoàn thành") {
      assert(
        counts.statuses.every((value) => ["Hoàn thành", "Không áp dụng"].includes(value)),
        `Phase còn task bắt buộc: ${phase}`,
      );
      const reports = log.split("## 4. Nhật ký các phiên làm việc")[1]?.split("## 5. Mẫu nhật ký")[0] ?? "";
      assert(
        new RegExp(`^#{2,4} .*Báo cáo kết thúc Phase ${phase}\\b`, "m").test(reports),
        `Thiếu báo cáo thực tế: Phase ${phase}`,
      );
    }
  }

  return {
    phases: totals.length,
    tasks: plannedTasks.length,
    completed: totals.reduce((sum, phase) => sum + phase.done, 0),
  };
}

function main() {
  for (const name of [
    "KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md",
    "KE-HOACH-TRIEN-KHAI.md",
    "NHAT-KY-TRIEN-KHAI.md",
    "AGENTS.md",
  ]) {
    const text = fs.readFileSync(path.join(root, name), "utf8");
    assert(!text.includes("\uFFFD"), `Lỗi UTF-8: ${name}`);
    for (const link of text.matchAll(/\]\(([^\s)]+)\)/g)) {
      const target = link[1];
      if (/^(?:https?:|mailto:|#)/.test(target)) continue;
      const [file, anchor] = target.split("#");
      const location = path.resolve(root, file);
      assert(fs.existsSync(location), `Link file không tồn tại: ${target}`);
      if (anchor) {
        assert(fs.readFileSync(location, "utf8").includes(`id="${anchor}"`), `Anchor không tồn tại: ${target}`);
      }
    }
  }
  const result = checkTracking(
    fs.readFileSync(path.join(root, "KE-HOACH-TRIEN-KHAI.md"), "utf8"),
    fs.readFileSync(path.join(root, "NHAT-KY-TRIEN-KHAI.md"), "utf8"),
  );
  console.log(
    `PASS: ${result.phases} phase; ${result.tasks} task; ${result.completed} hoàn thành. Mã task, checklist, trạng thái, bộ đếm và liên kết hợp lệ.`,
  );
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main();
}
