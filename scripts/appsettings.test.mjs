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
