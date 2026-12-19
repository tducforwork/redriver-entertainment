// Kiểm thử scripts/check-usync.mjs. Chạy: node --test scripts/

import assert from "node:assert/strict";
import test from "node:test";
import { checkModels, checkTemplates, checkUsyncFolder, checkUsyncSettings } from "./check-usync.mjs";

const type = (folder, templates) => ({
  name: "x.config",
  xml: `<Info><Folder>${folder}</Folder><DefaultTemplate>${templates ? "Home" : ""}</DefaultTemplate>${
    templates ? '<AllowedTemplates><Template Key="1">Home</Template></AllowedTemplates>' : "<AllowedTemplates />"
  }</Info>`,
});

test("trang được có template, dữ liệu dùng chung thì không", () => {
  assert.deepEqual(checkTemplates([type("Trang", true), type("D%e1%bb%af+li%e1%bb%87u+d%c3%b9ng+chung", false)]), []);
  assert.equal(checkTemplates([type("D%e1%bb%af+li%e1%bb%87u+d%c3%b9ng+chung", true)]).length, 1);
});

const dir = (name) => ({ name, isDirectory: true });

test("thư mục cấu trúc và usync.config được phép", () => {
  assert.deepEqual(checkUsyncFolder([dir("ContentTypes"), dir("DataTypes"), { name: "usync.config" }]), []);
});

test("nội dung, media và người dùng bị chặn", () => {
  assert.equal(checkUsyncFolder([dir("Content"), dir("Media"), dir("Users"), dir("Languages")]).length, 3);
});

const good = () => ({
  "appsettings.json": {
    uSync: {
      Settings: { ExportOnSave: "Settings", ImportAtStartup: "None" },
      Sets: { Default: { Handlers: { DictionaryHandler: { Group: "Settings" } } } },
    },
  },
  "appsettings.Staging.json": { uSync: { Settings: { ExportOnSave: "None" } } },
  "appsettings.Production.json": { uSync: { Settings: { ExportOnSave: "None" } } },
});

test("cấu hình đúng không báo lỗi", () => {
  assert.deepEqual(checkUsyncSettings(good()), []);
});

test("xuất tất cả hoặc tự nhập trên Production bị chặn", () => {
  const s = good();
  s["appsettings.json"].uSync.Settings.ExportOnSave = "All";
  s["appsettings.Production.json"].uSync.Settings.ImportAtStartup = "Settings";
  s["appsettings.Staging.json"].uSync.Settings.ImportOnFirstBoot = true;
  assert.equal(checkUsyncSettings(s).length, 3);
});

test("thiếu gán Dictionary vào nhóm Settings bị báo", () => {
  const s = good();
  delete s["appsettings.json"].uSync.Sets;
  assert.equal(checkUsyncSettings(s).length, 1);
});

const schema = (alias, ...properties) => ({
  name: `${alias.toLowerCase()}.config`,
  xml:
    `<ContentType Key="1" Alias="${alias}" Level="1"><GenericProperties>` +
    properties.map((p) => `<GenericProperty><Key>2</Key><Alias>${p}</Alias></GenericProperty>`).join("") +
    "</GenericProperties></ContentType>",
});

const model = (alias, ...properties) =>
  `[PublishedModel("${alias}")]
public partial class X
{
` +
  properties
    .map(
      (p) => `[ImplementPropertyType("${p}")]
`,
    )
    .join("") +
  "}";

test("model sinh sẵn khớp cấu trúc uSync", () => {
  assert.deepEqual(checkModels([schema("faq", "question")], [model("faq", "question")]), []);
});

test("thiếu model, thiếu trường hoặc thừa model đều bị chặn", () => {
  assert.equal(checkModels([schema("faq", "question")], []).length, 1);
  assert.equal(checkModels([schema("faq", "question", "answer")], [model("faq", "question")]).length, 1);
  assert.equal(checkModels([], [model("faq")]).length, 1);
});

test("model của loại media và thành viên cũng được tính", () => {
  const media = { name: "image.config", xml: '<MediaType Key="1" Alias="Image" Level="1"></MediaType>' };
  const member = { name: "member.config", xml: '<MemberType Key="1" Alias="Member" Level="1"></MemberType>' };
  assert.deepEqual(checkModels([media, member], [model("Image"), model("Member")]), []);
});
