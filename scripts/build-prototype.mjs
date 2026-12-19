// Gộp CSS và TypeScript của bộ mẫu Phase 1 vào docs/phase-1/prototype/assets.
// Theo buildAssets của redriverco (scripts/build-assets.mjs, commit d8fdd6e). Chạy: node scripts/build-prototype.mjs
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import * as esbuild from "esbuild";

const prototype = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../docs/phase-1/prototype");
const source = path.join(prototype, "src");

// Ghép trang: src/pages/*.html chứa <!-- include: header current=<khóa> --> và <!-- include: footer -->.
// Khóa current đánh dấu mục menu đang xem (data-nav) như MenuItem.cshtml của redriverco.
export function assemblePage(html, partials) {
  return html.replace(/<!-- include: (\w+)(?: current=(\w+))? -->/g, (_, name, current) => {
    if (!(name in partials)) throw new Error(`Không có partial ${name}`);
    let part = partials[name];
    if (current) {
      part = part
        .replace(
          new RegExp(`<a ([^>]*?)data-nav="${current}"`, "g"),
          '<a $1aria-current="page" data-nav="' + current + '"',
        )
        .replace(
          new RegExp(`class="nav__trigger"([^>]*?)data-nav="${current}"`),
          'class="nav__trigger is-current"$1data-nav="' + current + '"',
        )
        .replace(new RegExp(`<details data-nav="${current}"`), `<details open data-nav="${current}"`);
    }
    return part.trimEnd();
  });
}

export function assemblePages() {
  const partials = Object.fromEntries(
    fs
      .readdirSync(path.join(source, "partials"))
      .map((f) => [path.basename(f, ".html"), fs.readFileSync(path.join(source, "partials", f), "utf8")]),
  );
  const pages = fs.readdirSync(path.join(source, "pages")).filter((f) => f.endsWith(".html"));
  for (const page of pages) {
    const html = assemblePage(fs.readFileSync(path.join(source, "pages", page), "utf8"), partials);
    fs.writeFileSync(
      path.join(prototype, page),
      "<!-- Sinh bởi scripts/build-prototype.mjs từ src/pages/" + page + "; sửa file nguồn. -->\n" + html,
    );
  }
  return pages;
}

export async function buildPrototype({ outdir = path.join(prototype, "assets") } = {}) {
  for (const name of ["site.css", "site.js", "prototype.js", "fonts", "brand"])
    fs.rmSync(path.join(outdir, name), { recursive: true, force: true });
  const shared = { bundle: true, minify: false, logLevel: "warning", target: ["es2022"], legalComments: "none" };
  await esbuild.build({
    ...shared,
    entryPoints: [path.join(source, "css/site.css")],
    outfile: path.join(outdir, "site.css"),
    loader: { ".ttf": "file", ".woff2": "file" },
    external: ["/assets/*"],
    assetNames: "fonts/[name]",
  });
  for (const [entry, out] of [
    ["ts/main.ts", "site.js"],
    ["ts/prototype.ts", "prototype.js"],
  ]) {
    await esbuild.build({
      ...shared,
      entryPoints: [path.join(source, entry)],
      outfile: path.join(outdir, out),
      format: "iife",
    });
  }
  fs.cpSync(path.join(source, "brand"), path.join(outdir, "brand"), { recursive: true });
  // Giấy phép OFL phải đi cùng file font.
  for (const name of fs.readdirSync(path.join(source, "fonts")).filter((file) => file.endsWith(".txt")))
    fs.copyFileSync(path.join(source, "fonts", name), path.join(outdir, "fonts", name));
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  await buildPrototype();
  const pages = assemblePages();
  console.log(`Đã build assets và ${pages.length} trang vào docs/phase-1/prototype`);
}
