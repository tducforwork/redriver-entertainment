import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { execFileSync } from "node:child_process";
import { fileURLToPath } from "node:url";
import { findRazorFiles } from "./check-razor-format.mjs";
import { maskGenerics, unmaskGenerics } from "./razor-generics.mjs";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const containers = "article|aside|div|section|main|nav|header|footer|ul|ol";
const opening = new RegExp(`(<(?:${containers})\\b(?:"[^"]*"|'[^']*'|[^>"'])*>)(?=<)`, "gi");
const closing = new RegExp(`>(?=</(?:${containers})\\s*>)`, "gi");

// Giống Initialize-Environment.ps1: khi gọi thẳng qua npm/node, SDK cài trong thư mục người dùng
// vẫn phải được ưu tiên hơn dotnet của hệ thống.
function findDotnetRoot() {
  if (process.env.DOTNET_ROOT) return process.env.DOTNET_ROOT;
  if (!process.env.LOCALAPPDATA) return undefined;
  const { sdk } = JSON.parse(fs.readFileSync(path.join(root, "global.json"), "utf8"));
  const userDotnet = path.join(process.env.LOCALAPPDATA, "Microsoft", "dotnet");
  return fs.existsSync(path.join(userDotnet, "sdk", sdk.version)) ? userDotnet : undefined;
}

function runRazorfmt(file) {
  const dotnetRoot = findDotnetRoot();
  const dotnet = dotnetRoot ? path.join(dotnetRoot, process.platform === "win32" ? "dotnet.exe" : "dotnet") : "dotnet";
  execFileSync(
    dotnet,
    ["tool", "run", "razorfmt", "--", "--config", path.join(root, ".editorconfig"), "--indent", "4", "--lf", file],
    { cwd: root, stdio: "pipe", env: dotnetRoot ? { ...process.env, DOTNET_ROOT: dotnetRoot } : process.env },
  );
}

// runFormatter sửa file tại chỗ; tham số này để test được chốt an toàn khi formatter làm hỏng nội dung.
export function formatRazorText(source, runFormatter = runRazorfmt) {
  // Expand only literal markup lines. RazorCodeFormatter preserves compact HTML;
  // our project requires container children and closing tags on separate lines.
  // C# generics are masked first: razorfmt reads <string> in a code block as an HTML tag.
  const expanded = maskGenerics(source.replace(/\r\n/g, "\n"))
    .split("\n")
    .map((line) => {
      if (!new RegExp(`^\\s*<(?:${containers})\\b`, "i").test(line)) return line;
      return line.replace(opening, "$1\n").replace(closing, ">\n");
    })
    .join("\n");
  const directory = fs.mkdtempSync(path.join(os.tmpdir(), "rrent-razor-"));
  const file = path.join(directory, "view.cshtml");
  try {
    fs.writeFileSync(file, expanded, "utf8");
    runFormatter(file);
    const result = unmaskGenerics(fs.readFileSync(file, "utf8")).trimEnd() + "\n";
    if (source.replace(/\s/g, "") !== result.replace(/\s/g, "")) {
      throw new Error("Razor formatter changed non-whitespace content; refusing to overwrite source.");
    }
    return result;
  } finally {
    fs.rmSync(file);
    fs.rmdirSync(directory);
  }
}

function main() {
  const check = process.argv.includes("--check");
  let failed = false;
  // Cùng phạm vi file với linter: mọi .cshtml trong dự án, không chỉ thư mục Views.
  for (const file of findRazorFiles(root)) {
    const source = fs.readFileSync(file, "utf8");
    const formatted = formatRazorText(source);
    if (source === formatted) continue;
    if (check) {
      console.error(`Razor format required: ${path.relative(root, file)}`);
      failed = true;
    } else fs.writeFileSync(file, formatted, "utf8");
  }
  if (failed) process.exitCode = 1;
}
if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
