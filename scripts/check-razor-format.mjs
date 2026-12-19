#!/usr/bin/env node
// Kiểm tra định dạng file Razor (.cshtml) theo mục 4.11 của KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md.
//
// Linter bổ sung cho RazorCodeFormatter (dotnet tool run razorfmt).
// Formatter tự sửa; script này kiểm tra các yêu cầu trình bày riêng của dự án.

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { maskGenerics } from "./razor-generics.mjs";

const INDENT = 4;
const MAX_LINE = 120;

// Phần tử dạng khối: mỗi phần tử phải nằm trên dòng riêng.
// Phần tử inline (a, span, strong, em, br, img...) được phép nằm trong dòng văn bản.
const BLOCK_TAGS = new Set([
  "address",
  "article",
  "aside",
  "blockquote",
  "body",
  "button",
  "div",
  "dd",
  "dl",
  "dt",
  "fieldset",
  "figcaption",
  "figure",
  "footer",
  "form",
  "h1",
  "h2",
  "h3",
  "h4",
  "h5",
  "h6",
  "head",
  "header",
  "hgroup",
  "hr",
  "html",
  "input",
  "label",
  "legend",
  "li",
  "main",
  "nav",
  "ol",
  "option",
  "p",
  "picture",
  "pre",
  "section",
  "select",
  "table",
  "tbody",
  "td",
  "textarea",
  "tfoot",
  "th",
  "thead",
  "tr",
  "ul",
  "video",
  "audio",
  "source",
  "iframe",
  "dialog",
  "details",
  "summary",
  "template",
  "script",
  "style",
  "link",
  "meta",
  "title",
]);

const VOID_TAGS = new Set([
  "area",
  "base",
  "br",
  "col",
  "embed",
  "hr",
  "img",
  "input",
  "link",
  "meta",
  "param",
  "source",
  "track",
  "wbr",
]);

// Dòng dài không thể tách hợp lý: URL liền mạch hoặc data URI.
// Thuộc tính HTML dài KHÔNG được miễn — phải xuống dòng từng thuộc tính.
const UNBREAKABLE = /(https?:\/\/\S{40,})|(data:[a-z/+-]+;base64,\S{40,})/;

export function checkRazorText(text, file = "<input>") {
  const problems = [];
  const add = (line, rule, message) => problems.push({ file, line, rule, message });

  if (text.includes("�")) {
    add(0, "utf8", "File không phải UTF-8 hợp lệ hoặc có ký tự bị hỏng — tiếng Việt sẽ sai.");
  }

  if (text.length > 0 && !text.endsWith("\n")) {
    add(0, "final-newline", "File phải kết thúc bằng một dòng trống.");
  }
  if (text.endsWith("\n\n")) {
    add(0, "final-newline", "File có nhiều hơn một dòng trống ở cuối.");
  }

  const lines = maskGenerics(text.replace(/\r\n/g, "\n")).split("\n");
  const stack = [];
  const braces = [];
  let previousIndent = 0;
  let inCommentBlock = false;

  for (let i = 0; i < lines.length; i += 1) {
    const raw = lines[i];
    const lineNo = i + 1;

    // Bỏ qua dòng trống ở cuối do split tạo ra.
    if (i === lines.length - 1 && raw === "") continue;

    if (/\s+$/.test(raw)) {
      add(lineNo, "trailing-space", "Có khoảng trắng ở cuối dòng.");
    }

    if (/\t/.test(raw)) {
      add(lineNo, "tab", "Dùng tab để thụt dòng; Razor phải dùng 4 dấu cách.");
    }

    if (raw.length > MAX_LINE && !UNBREAKABLE.test(raw)) {
      add(
        lineNo,
        "line-length",
        `Dòng dài ${raw.length} ký tự, vượt ${MAX_LINE}. Xuống dòng từng thuộc tính hoặc tách markup.`,
      );
    }

    const trimmed = raw.trim();
    if (trimmed === "") continue;

    // Bỏ qua nội dung trong khối comment Razor @* ... *@
    if (inCommentBlock) {
      if (trimmed.includes("*@")) inCommentBlock = false;
      continue;
    }
    if (trimmed.startsWith("@*") && !trimmed.includes("*@")) {
      inCommentBlock = true;
      continue;
    }
    if (trimmed.startsWith("@*")) continue;

    const indent = raw.length - raw.trimStart().length;
    if (indent % INDENT !== 0) {
      add(lineNo, "indent", `Thụt ${indent} dấu cách, không phải bội số của ${INDENT}.`);
    }

    // Mỗi bước chỉ sâu thêm một cấp. Dòng nối thuộc tính hoặc biểu thức không bị xét.
    if (/^[<@{}]/.test(trimmed) && indent > previousIndent + INDENT) {
      add(lineNo, "over-indent", `Thụt ${indent} dấu cách, sâu hơn dòng trước quá một cấp.`);
    }
    previousIndent = indent;

    // Dấu } đứng đầu dòng phải căn cùng cấp với dòng mở khối.
    if (trimmed.startsWith("}")) {
      const opener = braces.pop();
      if (opener !== undefined && opener !== indent) {
        add(lineNo, "brace-indent", `Dấu } thụt ${indent}, dòng mở khối thụt ${opener}.`);
      }
    }
    if (trimmed.endsWith("{")) braces.push(indent);

    const parent = stack.at(-1);
    if (/^<(?!\/|!)/.test(trimmed) && parent && parent.line !== lineNo && indent <= parent.indent) {
      add(lineNo, "child-indent", "Thẻ con phải được thụt sâu hơn thẻ cha.");
    }

    if (/^<(article|aside|div|section|main|nav|header|footer|ul|ol)\b[^>]*>\s*</i.test(trimmed)) {
      add(lineNo, "one-block-per-line", "Phần tử con của container phải bắt đầu trên dòng riêng.");
    }

    // Đếm phần tử dạng khối bắt đầu trên cùng một dòng.
    // Một phần tử khối trọn vẹn trên một dòng là hợp lệ; từ hai phần tử trở lên là markup bị dồn.
    const tagPattern = /<(\/?)([a-zA-Z][a-zA-Z0-9-]*)((?:"[^"]*"|'[^']*'|[^>"'])*?)(\/?)>/g;
    const blockOpens = [];
    let match;
    while ((match = tagPattern.exec(trimmed)) !== null) {
      const [, slash, nameRaw, , selfClose] = match;
      const name = nameRaw.toLowerCase();
      if (slash === "/" || selfClose === "/") continue;
      if (!BLOCK_TAGS.has(name) || VOID_TAGS.has(name)) continue;
      blockOpens.push(name);
    }

    if (blockOpens.length > 1) {
      add(
        lineNo,
        "one-block-per-line",
        `Có ${blockOpens.length} phần tử dạng khối trên một dòng (${blockOpens.join(", ")}). Mỗi phần tử một dòng riêng.`,
      );
    }

    // Thẻ đóng phải căn cùng cấp với thẻ mở khi phần tử trải nhiều dòng.
    tagPattern.lastIndex = 0;
    while ((match = tagPattern.exec(trimmed)) !== null) {
      const [, slash, nameRaw, , selfClose] = match;
      const name = nameRaw.toLowerCase();
      if (!BLOCK_TAGS.has(name) || VOID_TAGS.has(name)) continue;
      if (slash === "/") {
        // Inline tags were never pushed: do not pop a parent block for </strong> or </a>.
        const top = stack.at(-1);
        if (!top || top.name !== name) continue;
        stack.pop();
        // Chỉ kiểm tra khi thẻ mở ở dòng khác và thẻ đóng đứng đầu dòng.
        if (top.name === name && top.line !== lineNo && trimmed.startsWith("</") && top.indent !== indent) {
          add(
            lineNo,
            "close-tag-indent",
            `Thẻ đóng </${name}> thụt ${indent}, thẻ mở ở dòng ${top.line} thụt ${top.indent}.`,
          );
        }
        continue;
      }
      if (selfClose === "/") continue;
      stack.push({ name, line: lineNo, indent });
    }

    // An opening tag split over attributes still establishes the parent indentation.
    const multilineOpen = trimmed.match(/^<([a-zA-Z][a-zA-Z0-9-]*)(?:\s|$)/);
    if (multilineOpen && !trimmed.includes(">")) {
      const name = multilineOpen[1].toLowerCase();
      if (BLOCK_TAGS.has(name) && !VOID_TAGS.has(name)) stack.push({ name, line: lineNo, indent });
    }

    // Khối C# trong Razor phải trình bày nhiều dòng, không dồn vào một dòng.
    if (/@\{.+\}/.test(trimmed) && !/^@\{\s*\}$/.test(trimmed)) {
      add(lineNo, "razor-block", "Khối @{ } bị dồn vào một dòng. Mở và đóng ngoặc trên dòng riêng.");
    }
    if (/@(if|foreach|for|while|switch)\s*\(.*\)\s*\{.+\}/.test(trimmed)) {
      add(lineNo, "razor-block", "Khối điều kiện hoặc vòng lặp bị dồn vào một dòng.");
    }
  }

  return problems;
}

export function findRazorFiles(dir, out = []) {
  const skip = new Set(["bin", "obj", "node_modules", ".git", ".vs", ".tools", "lib", "dist", "artifacts", "publish"]);
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    if (entry.isDirectory()) {
      if (skip.has(entry.name)) continue;
      findRazorFiles(path.join(dir, entry.name), out);
    } else if (entry.name.endsWith(".cshtml")) {
      out.push(path.join(dir, entry.name));
    }
  }
  return out;
}

function main() {
  const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
  const args = process.argv.slice(2);
  const targets = args.length > 0 ? args : findRazorFiles(root);

  if (targets.length === 0) {
    console.log("PASS: chưa có file .cshtml nào trong dự án.");
    return;
  }

  const problems = [];
  for (const file of targets) {
    const rel = path.relative(root, file) || file;
    problems.push(...checkRazorText(fs.readFileSync(file, "utf8"), rel));
  }

  if (problems.length === 0) {
    console.log(`PASS: ${targets.length} file .cshtml đạt quy chuẩn định dạng.`);
    return;
  }

  for (const problem of problems) {
    console.error(`${problem.file}:${problem.line}: [${problem.rule}] ${problem.message}`);
  }
  console.error(`\nFAIL: ${problems.length} lỗi định dạng trong ${targets.length} file .cshtml.`);
  process.exitCode = 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main();
}
