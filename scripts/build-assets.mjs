// Gộp CSS và TypeScript của giao diện vào wwwroot/assets. Chạy: node scripts/build-assets.mjs [--minify]

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import * as esbuild from "esbuild";

const web = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../src/RedRiver.Entertainment.Web");
const source = path.join(web, "Frontend");

export async function buildAssets({ outdir = path.join(web, "wwwroot/assets"), minify = false } = {}) {
  fs.rmSync(outdir, { recursive: true, force: true });
  const shared = { bundle: true, minify, logLevel: "warning", target: ["es2022"] };
  await esbuild.build({
    ...shared,
    entryPoints: [path.join(source, "css/site.css")],
    outfile: path.join(outdir, "site.css"),
    loader: { ".ttf": "file", ".woff2": "file" },
    assetNames: "fonts/[name]",
    external: ["/assets/*"],
  });
  await esbuild.build({
    ...shared,
    entryPoints: [path.join(source, "ts/main.ts")],
    outfile: path.join(outdir, "site.js"),
    format: "iife",
  });
  fs.cpSync(path.join(source, "brand"), path.join(outdir, "brand"), { recursive: true });
  // Giấy phép OFL phải đi cùng file font.
  for (const name of fs.readdirSync(path.join(source, "fonts")).filter((file) => file.endsWith(".txt")))
    fs.copyFileSync(path.join(source, "fonts", name), path.join(outdir, "fonts", name));
}

// Phần mở rộng Backoffice (mục "Tư vấn"). Thư viện @umbraco-cms do Backoffice cung cấp lúc chạy nên không gộp.
// Chép có chọn lọc từ redriverco (scripts/build-assets.mjs, commit 9a80ed4).
export async function buildPlugin({
  outdir = path.join(web, "wwwroot/App_Plugins/RedRiverEntertainmentConsult"),
  minify = false,
} = {}) {
  const plugin = path.join(web, "Backoffice/consult");
  fs.rmSync(outdir, { recursive: true, force: true });
  await esbuild.build({
    bundle: true,
    minify,
    logLevel: "warning",
    target: ["es2022"],
    format: "esm",
    external: ["@umbraco-cms/*"],
    entryPoints: [
      { in: path.join(plugin, "dashboard.element.ts"), out: "consult" },
      { in: path.join(plugin, "recipients.element.ts"), out: "recipients" },
      { in: path.join(plugin, "mail-settings.element.ts"), out: "mail-settings" },
    ],
    outdir,
  });
  fs.copyFileSync(path.join(plugin, "umbraco-package.json"), path.join(outdir, "umbraco-package.json"));
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const minify = process.argv.includes("--minify");
  await buildAssets({ minify });
  await buildPlugin({ minify });
  console.log(
    "build-assets: đã ghi src/RedRiver.Entertainment.Web/wwwroot/assets và wwwroot/App_Plugins/RedRiverEntertainmentConsult",
  );
}
