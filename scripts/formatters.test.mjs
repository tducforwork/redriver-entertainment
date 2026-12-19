import assert from "node:assert/strict";
import test from "node:test";
import fs from "node:fs";
import { format } from "prettier";
import { formatSqlText } from "./format-sql.mjs";
import { checkRazorText } from "./check-razor-format.mjs";
import { formatRazorText } from "./format-razor.mjs";

test("SQL formatting preserves GO batch boundaries and is idempotent", () => {
  const input = "select 1;\nGO\nuse master;\nGO\ndeclare @x int = 1;\n";
  const output = formatSqlText(input);
  assert.equal((output.match(/^GO$/gm) ?? []).length, 2);
  assert(!/^GO[ \t]+\S/gm.test(output));
  assert.equal(formatSqlText(output), output);
});

test("XML formatter preserves literal MSBuild property values", async () => {
  const options = JSON.parse(fs.readFileSync(".prettierrc.json", "utf8"));
  const input = '<Project><PropertyGroup><Enabled Condition="1 == 1">true</Enabled></PropertyGroup></Project>';
  const xmlOptions = options.overrides[0].options;
  const output = await format(input, { ...options, ...xmlOptions });
  assert.equal(output.match(/<Enabled[^>]*>([\s\S]*?)<\/Enabled>/)?.[1], "true");
});

test("real Razor CLI keeps indentation when C# blocks use generics", () => {
  const sources = [
    '@{\n    var title = Model.Value<string>("title");\n}\n<main>\n    <h1>@title</h1>\n</main>\n',
    "@{\n    Dictionary<string, List<int>> map = new();\n    var pairs = new List<(string Name, int Order)>();\n}\n<p>Tin tức</p>\n",
    '@{\n    var items = Model.Children<Article>();\n}\n<ul>\n    @foreach (var item in items)\n    {\n        <li>@item.Value<IPublishedContent>("link")?.Name</li>\n    }\n</ul>\n',
    "@functions {\n    T First<T>(IEnumerable<T> values) => values.First();\n}\n<p>Red River</p>\n",
  ];
  for (const source of sources) {
    assert.equal(formatRazorText(source), source);
    assert.deepEqual(checkRazorText(source), []);
  }
});

test("Razor formatter refuses output that changes non-whitespace content", () => {
  const corrupt = (file) => fs.writeFileSync(file, "<p>Red</p>\n", "utf8");
  assert.throws(() => formatRazorText("<p>Red River</p>\n", corrupt), /changed non-whitespace content/);
});

test("generic masking leaves compact HTML visible to the formatter", () => {
  const output = formatRazorText("<div><p>Red<br />River</p></div>\n");
  assert.equal(output, "<div>\n    <p>Red<br />River</p>\n</div>\n");
});

test("real Razor CLI expands compact markup and keeps valid nested indentation", () => {
  const output = formatRazorText('<article><div><a href="/vi/news">Tin tức</a></div></article>\n');
  assert(output.includes("\n    <div>"));
  assert(output.includes("Tin tức"));
  assert.deepEqual(checkRazorText(output), []);
  assert.equal(formatRazorText(output), output);
});
