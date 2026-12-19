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
  });
  await esbuild.build({
    ...shared,
    entryPoints: [path.join(source, "ts/main.ts")],
    outfile: path.join(outdir, "site.js"),
    format: "iife",
  });
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  await buildAssets({ minify: process.argv.includes("--minify") });
  console.log("build-assets: đã ghi src/RedRiver.Entertainment.Web/wwwroot/assets");
}
