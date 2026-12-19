import fs from "node:fs";
import path from "node:path";
import { format } from "sql-formatter";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const check = process.argv.includes("--check");
const skip = new Set(["node_modules", ".tools", ".git", "obj", "bin", "artifacts"]);
let failed = false;
export function formatSqlText(source) {
  return (
    source
      .split(/^\s*GO\s*$/gim)
      .map((batch) => format(batch.trim(), { language: "transactsql", tabWidth: 4, keywordCase: "upper" }).trimEnd())
      .join("\n\nGO\n\n") + "\n"
  );
}
function walk(directory) {
  for (const entry of fs.readdirSync(directory, { withFileTypes: true })) {
    const file = path.join(directory, entry.name);
    if (entry.isDirectory() && !skip.has(entry.name)) walk(file);
    if (!entry.isFile() || !entry.name.endsWith(".sql")) continue;
    const source = fs.readFileSync(file, "utf8");
    // GO is a sqlcmd/SSMS batch separator, not a T-SQL statement.
    // Format each batch independently so it can never become "GO DECLARE ...".
    const formatted = formatSqlText(source);
    if (source === formatted) continue;
    if (check) {
      console.error(`SQL format required: ${path.relative(root, file)}`);
      failed = true;
    } else fs.writeFileSync(file, formatted);
  }
}
if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  walk(root);
  if (failed) process.exitCode = 1;
}
