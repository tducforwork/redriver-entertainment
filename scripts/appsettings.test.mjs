// Website tập đoàn (redriverco) cũng chạy ở host localhost và trình duyệt không tách cookie theo cổng,
// nên cookie Backoffice của dự án này phải khác tên mặc định của Umbraco.

import assert from "node:assert/strict";
import fs from "node:fs";
import test from "node:test";

const settings = JSON.parse(
  fs.readFileSync(new URL("../src/RedRiver.Entertainment.Web/appsettings.json", import.meta.url), "utf8"),
);

test("cookie đăng nhập và cookie token Backoffice có tên riêng", () => {
  const security = settings.Umbraco.CMS.Security;
  assert.equal(security.AuthCookieName, "RRENT_UCONTEXT");
  assert.equal(security.BackOfficeTokenCookie?.SiteName, "-rrent");
});

test("form tư vấn mặc định tắt, chỉ Development bật", () => {
  assert.equal(settings.Consult.AcceptSubmissions, false);
  assert.equal(settings.Consult.Recipients.General, "");
  const development = JSON.parse(
    fs.readFileSync(new URL("../src/RedRiver.Entertainment.Web/appsettings.Development.json", import.meta.url), "utf8"),
  );
  assert.equal(development.Consult.AcceptSubmissions, true);
  for (const name of ["appsettings.Staging.json", "appsettings.Production.json"]) {
    const other = JSON.parse(
      fs.readFileSync(new URL(`../src/RedRiver.Entertainment.Web/${name}`, import.meta.url), "utf8"),
    );
    assert.notEqual(other.Consult?.AcceptSubmissions, true, name);
  }
});

test("SMTP không nằm trong appsettings dùng chung", () => {
  assert.equal(settings.Umbraco.CMS.Global.Smtp, undefined);
});
