// Kiểm tra uSync chỉ lưu cấu trúc CMS: không có nội dung, media, người dùng trong Git;
// máy chủ Staging/Production không tự nhập khi khởi động.
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const web = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../src/RedRiver.Entertainment.Web");

export const allowedFolders = new Set([
  "ContentTypes",
  "DataTypes",
  "Dictionary",
  "Languages",
  "MediaTypes",
  "MemberTypes",
  "RelationTypes",
  "Templates",
]);

export function checkUsyncFolder(entries) {
  return entries
    .filter((entry) => (entry.isDirectory ? !allowedFolders.has(entry.name) : entry.name !== "usync.config"))
    .map((entry) => `uSync/v17/${entry.name}: không thuộc phần cấu trúc được phép lưu`);
}

export function checkUsyncSettings(settingsByFile) {
  const problems = [];
  const value = (file, key) => settingsByFile[file]?.uSync?.Settings?.[key];
  if (value("appsettings.json", "ExportOnSave") !== "Settings")
    problems.push("appsettings.json: uSync:Settings:ExportOnSave phải là Settings");
  // Dictionary mặc định thuộc nhóm Content; gán vào Settings để nhãn giao diện được lưu cùng cấu trúc.
  if (settingsByFile["appsettings.json"]?.uSync?.Sets?.Default?.Handlers?.DictionaryHandler?.Group !== "Settings")
    problems.push("appsettings.json: uSync:Sets:Default:Handlers:DictionaryHandler:Group phải là Settings");
  for (const file of ["appsettings.json", "appsettings.Staging.json", "appsettings.Production.json"]) {
    const startup = value(file, "ImportAtStartup");
    if (startup !== undefined && !/^none$/i.test(startup)) problems.push(`${file}: không được tự nhập khi khởi động`);
    if (value(file, "ImportOnFirstBoot") === true) problems.push(`${file}: không được tự nhập ở lần khởi động đầu`);
  }
  for (const file of ["appsettings.Staging.json", "appsettings.Production.json"])
    if (value(file, "ExportOnSave") !== "None") problems.push(`${file}: uSync:Settings:ExportOnSave phải là None`);
  return problems;
}

// Chỉ loại trong thư mục “Trang” được có template; khối, thành phần và dữ liệu dùng chung không có route công khai.
export function checkTemplates(contentTypes) {
  return contentTypes.flatMap(({ name, xml }) => {
    const folder = decodeURIComponent((/<Folder>([^<]*)<\/Folder>/.exec(xml)?.[1] ?? "").replaceAll("+", " "));
    if (folder === "Trang") return [];
    const hasTemplate =
      /<DefaultTemplate>[^<]+<\/DefaultTemplate>/.test(xml) || /<AllowedTemplates>\s*<Template/.test(xml);
    return hasTemplate
      ? [`ContentTypes/${name}: loại ngoài thư mục Trang (${folder || "gốc"}) không được có template`]
      : [];
  });
}

// Models Builder ở chế độ SourceCodeManual: model commit trong Git phải khớp cấu trúc uSync.
export function checkModels(contentTypes, modelSources) {
  const problems = [];
  const models = new Map();
  for (const source of modelSources)
    for (const [, alias] of source.matchAll(/\[PublishedModel\("([^"]+)"\)\]/g)) models.set(alias, source);
  const aliases = new Set();
  for (const { xml } of contentTypes) {
    const alias = /<(?:Content|Media|Member)Type\s[^>]*\bAlias="([^"]+)"/.exec(xml)?.[1];
    if (!alias) continue;
    aliases.add(alias);
    const source = models.get(alias);
    if (!source) {
      problems.push(`Models/Generated: thiếu model cho loại ${alias}; sinh lại model trong Backoffice`);
      continue;
    }
    const properties = [...xml.matchAll(/<GenericProperty>[\s\S]*?<Alias>([^<]+)<\/Alias>/g)].map((match) => match[1]);
    const missing = properties.filter((name) => !source.includes(`[ImplementPropertyType("${name}")]`));
    if (missing.length) problems.push(`Models/Generated: model ${alias} thiếu trường ${missing.join(", ")}`);
  }
  for (const alias of models.keys())
    if (!aliases.has(alias)) problems.push(`Models/Generated: model ${alias} không còn trong uSync`);
  return problems;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const folder = path.join(web, "uSync/v17");
  const entries = fs.existsSync(folder)
    ? fs.readdirSync(folder, { withFileTypes: true }).map((d) => ({ name: d.name, isDirectory: d.isDirectory() }))
    : [];
  const settings = {};
  for (const file of ["appsettings.json", "appsettings.Staging.json", "appsettings.Production.json"])
    settings[file] = JSON.parse(fs.readFileSync(path.join(web, file), "utf8"));
  const typesFolder = path.join(folder, "ContentTypes");
  const contentTypes = fs.existsSync(typesFolder)
    ? fs.readdirSync(typesFolder).map((name) => ({ name, xml: fs.readFileSync(path.join(typesFolder, name), "utf8") }))
    : [];
  const modelsFolder = path.join(web, "Models/Generated");
  const modelSources = fs.existsSync(modelsFolder)
    ? fs
        .readdirSync(modelsFolder)
        .filter((name) => name.endsWith(".cs"))
        .map((name) => fs.readFileSync(path.join(modelsFolder, name), "utf8"))
    : [];
  const otherTypes = ["MediaTypes", "MemberTypes"].flatMap((name) => {
    const target = path.join(folder, name);
    return fs.existsSync(target)
      ? fs.readdirSync(target).map((file) => ({ name: file, xml: fs.readFileSync(path.join(target, file), "utf8") }))
      : [];
  });
  const problems = [
    ...checkUsyncFolder(entries),
    ...checkUsyncSettings(settings),
    ...checkTemplates(contentTypes),
    ...checkModels([...contentTypes, ...otherTypes], modelSources),
  ];
  if (problems.length) {
    console.error(problems.join("\n"));
    process.exit(1);
  }
  console.log(
    `check-usync: ${entries.length} mục trong uSync/v17, ${contentTypes.length} loại tài liệu; cấu hình môi trường đạt`,
  );
}
