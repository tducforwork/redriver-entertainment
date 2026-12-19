# Phase 2 — Nền tảng Umbraco: kế hoạch triển khai

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans
> to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Solution Umbraco chạy được từ clone sạch, cùng chuẩn công cụ, build và CI với redriverco.

**Architecture:** Chép có chọn lọc từ `C:\asp\redriver-website` (commit `d8fdd6e`) rồi đổi tên. Một ứng dụng web
Umbraco, một thư viện Core, một thư viện Ticketing trống không phụ thuộc Umbraco, hai project test.

**Tech Stack:** .NET SDK 10.0.404, Umbraco 17.8.2, SQL Server LocalDB, Node ≥ 24.11.1, esbuild, Prettier, razorfmt,
PSScriptAnalyzer 1.25.0, xunit, GitHub Actions.

**Spec:** [Thiết kế Phase 2](../specs/2026-12-19-phase-2-nen-tang-design.md).

Ký hiệu: `RC` = `C:\asp\redriver-website`, `WEB` = `src/RedRiver.Entertainment.Web`. "Chép" = chép file từ `RC`, rồi
thay `RedRiver.` → `RedRiver.Entertainment.` cho namespace/project và áp các khác biệt ghi trong task.

## Global Constraints

- Nhánh `phase-2`. Không đẩy lên GitHub, không merge vào `main` khi chưa được người dùng đồng ý.
- Không sửa gì trong `RC`. Không chạy script của `RC` cho dự án này.
- Database `RedRiverEntDev`; user secrets `redriver-entertainment-development`; cổng HTTP 5180, HTTPS 44397.
- Không in, không ghi vào repo hay nhật ký: mật khẩu, khóa HMAC, token.
- Solution `RedRiver.Entertainment.sln`. Ticketing không phụ thuộc Umbraco.
- Không có uSync, form tư vấn, EF Core, font/logo bộ mẫu, đóng gói Release trong phase này.
- Chú thích, tài liệu viết tiếng Việt. Format theo mục 4.11 (C#/Razor 4 cách, CSS/TS/JSON 2, 120 ký tự, UTF-8, LF).
- Trong phiên, trước khi gọi `dotnet` trực tiếp: `. ./scripts/Initialize-Environment.ps1` (PowerShell 7).
- Sau mỗi task: cập nhật checklist task tương ứng (Trạng thái, Kết quả, Bằng chứng, Tồn đọng) và bảng tổng hợp trong
  `NHAT-KY-TRIEN-KHAI.md`, chạy `npm run check:tracking` (PASS), commit cùng task. Kết thúc message commit bằng
  `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`.

## Review Focus

1. Chạy lại `Initialize-Development.ps1` trên máy đã có database: mật khẩu, HMAC và database giữ nguyên (Task 3).
2. Lần chạy đầu làm `git status` bẩn vì Umbraco tự ghi `appsettings.json` hoặc sinh file (Task 3, Task 6).
3. go-sqlcmd không hiểu `(localdb)`: script khởi tạo vẫn phải tạo được database (Task 3).
4. redriverco đang chạy cùng lúc: website này vẫn khởi động ở 5180/44397, không đụng database hay secrets (Task 3).
5. Máy không có SDK .NET 10 cài chung: mọi lệnh `npm run …` và script vẫn tìm được SDK thư mục người dùng (Task 4).

---

### Task 1: SDK, solution và Core (P02-T01, một phần P02-T02)

**Files:**

- Create: `global.json`, `dotnet-tools.json`, `Directory.Build.props`, `Directory.Packages.props`,
  `RedRiver.Entertainment.sln`, `scripts/Initialize-Environment.ps1`
- Create: `src/RedRiver.Entertainment.Core/{RedRiver.Entertainment.Core.csproj,DeploymentPolicy.cs}`
- Create: `tests/RedRiver.Entertainment.Core.Tests/{…csproj,DeploymentPolicyTests.cs}`
- Modify: `.gitignore`, `package.json` (đã có `engines`, giữ nguyên), `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Produces: `RedRiver.Entertainment.Core.DeploymentPolicy.PreventIndexing(string environmentName) : bool`.

- [ ] **Step 1:** Ghi bắt đầu phase: Phase 2 `Đang làm`, thời gian bắt đầu, liên kết spec và plan; mục phiên làm việc
      mới. Chạy `npm run check:tracking` → PASS.
- [ ] **Step 2:** Chép `global.json`, `dotnet-tools.json`, `Directory.Build.props`,
      `scripts/Initialize-Environment.ps1`. Chép `Directory.Packages.props` và bỏ dòng `uSync` cùng chú thích của nó
      (giữ `Microsoft.Bcl.Cryptography`).
- [ ] **Step 3:** `.gitignore`: đổi `src/RedRiver.Web/` → `src/RedRiver.Entertainment.Web/`, bỏ dòng
      `App_Plugins/RedRiverConsult`, thêm `**/umbraco-package-schema.json`.
- [ ] **Step 4:** Tạo solution, project Core và Core.Tests theo csproj của `RC` (dùng `dotnet new sln --format sln`,
      `dotnet sln add`).
- [ ] **Step 5:** Chép `DeploymentPolicyTests.cs` (5 ca: Development/Staging/Unknown → true; Production/production →
      false), chưa tạo `DeploymentPolicy`.
- [ ] **Step 6:** `dotnet test RedRiver.Entertainment.sln` → FAIL biên dịch vì thiếu `DeploymentPolicy`.
- [ ] **Step 7:** Chép `DeploymentPolicy.cs`.
- [ ] **Step 8:** `dotnet --version` trong repo → `10.0.404`; `dotnet test RedRiver.Entertainment.sln` → 5 passed;
      `packages.lock.json` đã sinh cạnh hai csproj.
- [ ] **Step 9:** Đánh dấu P02-T01 hoàn thành, commit `P02-T01: khoa SDK, tao solution va Core`.

### Task 2: Ticketing và ứng dụng Umbraco (P02-T02, P02-T04)

**Files:**

- Create: `src/RedRiver.Entertainment.Ticketing/RedRiver.Entertainment.Ticketing.csproj`
- Create: `tests/RedRiver.Entertainment.Ticketing.Tests/{…csproj,DependencyTests.cs}`
- Create: `WEB/{RedRiver.Entertainment.Web.csproj,Program.cs,Views/_ViewImports.cshtml,Properties/launchSettings.json}`
- Create: `WEB/appsettings{,.Development,.Staging,.Production}.json`

**Interfaces:**

- Consumes: `DeploymentPolicy.PreventIndexing`.
- Produces: web project có `UserSecretsId` `redriver-entertainment-development`; ModelsBuilder namespace
  `RedRiver.Entertainment.Web.Models`, thư mục `~/Models/Generated`.

- [ ] **Step 1:** Tạo Ticketing (csproj trống, không package, không reference) và Ticketing.Tests (package test như
      Core.Tests, reference Ticketing). Viết test:

```csharp
[Fact]
public void TicketingDoesNotDependOnUmbraco()
{
    // Lock file liệt kê cả phụ thuộc gián tiếp nên bắt được cả trường hợp kéo Umbraco qua package khác.
    var root = new DirectoryInfo(AppContext.BaseDirectory);
    while (root is not null && !File.Exists(Path.Combine(root.FullName, "RedRiver.Entertainment.sln")))
    {
        root = root.Parent;
    }

    Assert.NotNull(root);
    string project = Path.Combine(root.FullName, "src", "RedRiver.Entertainment.Ticketing");
    foreach (string name in new[] { "packages.lock.json", "RedRiver.Entertainment.Ticketing.csproj" })
    {
        Assert.DoesNotContain("Umbraco", File.ReadAllText(Path.Combine(project, name)), StringComparison.OrdinalIgnoreCase);
    }
}
```

- [ ] **Step 2:** Chứng minh test bắt lỗi: thêm tạm `<PackageReference Include="Umbraco.Cms" />` vào Ticketing,
      `dotnet test` → FAIL; gỡ ra, `dotnet restore --force-evaluate`, `dotnet test` → PASS.
- [ ] **Step 3:** Web csproj: chép từ `RC`, bỏ `uSync`, đổi `UserSecretsId`, reference Core và Ticketing, giữ nguyên
      khối ICU.
- [ ] **Step 4:** `Program.cs`: chép từ `RC`, chỉ giữ health checks, `appsettings.Local.json` (DEBUG), builder Umbraco
      (BackOffice, Website, DeliveryApi, Composers), khối noindex/robots theo `DeploymentPolicy`, `/health/live`,
      `UseUmbraco`. Bỏ SEO, chuyển hướng, giới hạn form, `MapGet("/")`.
- [ ] **Step 5:** appsettings: chép bốn file, bỏ mọi khóa `Consult` và `uSync`, `Global:Id` là GUID mới, namespace
      ModelsBuilder như Interfaces. `launchSettings.json`: profile `Project`
      `https://localhost:44397;http://localhost:5180`, IIS Express `sslPort` 44397. `_ViewImports.cshtml`: bỏ các
      `@using RedRiver.*`.
- [ ] **Step 6:** `dotnet build RedRiver.Entertainment.sln -c Release` → 0 warning, 0 error; `dotnet test` → 6 passed.
- [ ] **Step 7:** Commit `P02-T02, T04: ung dung Umbraco, Ticketing, cau hinh moi truong`. P02-T02, T04 để `Đang làm`
      đến khi Task 3 chạy được website.

### Task 3: Database, secrets và script chạy (P02-T03)

**Files:**

- Create: `scripts/{Initialize-Development,setup,start,start-admin,verify-development}.ps1`

**Interfaces:**

- Consumes: web project và `UserSecretsId` của Task 2.
- Produces: `Initialize-Development.ps1 [-Instance] [-Database RedRiverEntDev] [-CreateAdmin]`;
  `start.ps1 [-Port 5180]`; `start-admin.ps1 [-HttpsPort 44397] [-Port 5180]`;
  `verify-development.ps1 [-BaseUrl http://localhost:5180]`.

- [ ] **Step 1:** Chép năm script, đổi: tên solution/project, cổng, đường dẫn secrets, thư mục
      `%LOCALAPPDATA%` giữ như `RC` (dùng chung SDK, npm là chủ ý), `ValidatePattern` database
      `^RedRiverEnt[A-Za-z0-9_]*$`, tên admin `Red River Entertainment Development`, email
      `developer@redriver-entertainment.local`.
- [ ] **Step 2:** `Initialize-Development.ps1`, hai phần khác `RC`:

```powershell
# go-sqlcmd không hiểu tên (localdb): kết nối qua named pipe để tạo database, chuỗi kết nối vẫn dùng $Instance.
$server = $Instance
if ($Instance -like '(localdb)*') {
    $name = $Instance -replace '^\(localdb\)\\', ''
    $pipeLine = & $localDb info $name | Select-String 'Instance pipe name'
    $pipe = ($pipeLine.ToString() -split ':\s+', 2)[1].Trim()
    if ($pipe) { $server = $pipe }
}
```

      (`SqlLocalDB start $name` trước khi đọc pipe.) Và khóa HMAC, đặt cả khi không `-CreateAdmin`: khóa
      `Umbraco:CMS:Imaging:HMACSecretKey`, giá trị cũ trong `secrets.json` nếu có, nếu không là Base64 của 64 byte ngẫu
      nhiên.

- [ ] **Step 3:** `./scripts/setup.ps1` → xong không lỗi. `./scripts/Initialize-Development.ps1 -CreateAdmin` → in
      `Development database configured: RedRiverEntDev`.
- [ ] **Step 4:** Chạy lại lệnh trên; so `Get-FileHash` của `secrets.json` trước và sau → giống nhau (không in nội
      dung); `SELECT create_date FROM sys.databases WHERE name = 'RedRiverEntDev'` không đổi.
- [ ] **Step 5:** `dotnet build -c Release`, chạy `./scripts/start.ps1` nền (nhớ process để dừng đúng nó), rồi
      `./scripts/verify-development.ps1` → `PASS: health 200, …`.
- [ ] **Step 6:** Trong khi website này chạy, xác nhận không cấu hình nào trỏ 5080, 44387 hoặc `RedRiverDev`:
      tìm ba chuỗi đó trong `scripts/`, `WEB/` → không có kết quả.
- [ ] **Step 7:** `git status --porcelain` chỉ còn file của task (không có `appsettings.json` bị sửa, không có file
      sinh tự động ngoài `.gitignore`); nếu Umbraco sinh file mới thì thêm vào `.gitignore` hoặc commit có chủ đích.
- [ ] **Step 8:** Đánh dấu P02-T02, T03, T04 hoàn thành; commit `P02-T03: database development va script chay`.

### Task 4: Format toàn dự án (P02-T05)

**Files:**

- Create: `scripts/{format.ps1,format-powershell.ps1,format-razor.mjs,format-sql.mjs,check-razor-format.mjs,razor-generics.mjs,formatters.test.mjs,check-razor-format.test.mjs}`,
  `.vscode/{extensions,settings}.json`
- Modify: `package.json`, `package-lock.json`

**Interfaces:**

- Produces: `npm run format`, `format:check`, `lint:razor`, `test:scripts`.

- [ ] **Step 1:** `package.json`: thêm devDependency `sql-formatter` `15.10.0`; scripts `format`, `format:check`,
      `lint:razor`, `test:scripts` (`node --test scripts/*.test.mjs`) như `RC`; giữ các script Phase 0, 1. Chạy
      `npm install`.
- [ ] **Step 2:** Chép hai file test trước, chạy `npm run test:scripts` → FAIL thiếu module format.
- [ ] **Step 3:** Chép sáu script còn lại; `format.ps1` dùng `RedRiver.Entertainment.sln`; thư mục tạm razor prefix
      `rrent-razor-`; chú thích trỏ kế hoạch website của dự án này.
- [ ] **Step 4:** Mở terminal không nạp `Initialize-Environment` (`dotnet --list-sdks` chỉ thấy 11): `npm run
test:scripts` → tất cả pass; `npm run format` rồi `npm run format:check` → exit 0.
- [ ] **Step 5:** Xem `git diff --stat`: chỉ chấp nhận thay đổi trình bày. Chạy `npm run check:design`,
      `npm run check:phase-0`, `npm run test:scripts` → đạt.
- [ ] **Step 6:** Đánh dấu P02-T05, commit `P02-T05: format toan du an`.

### Task 5: Assets, build.ps1 và CI (P02-T06)

**Files:**

- Create: `scripts/{build-assets.mjs,build-assets.test.mjs}`, `WEB/Frontend/{css/site.css,ts/main.ts,tsconfig.json}`,
  `build.ps1`, `.github/workflows/build.yml`
- Modify: `package.json`

**Interfaces:**

- Produces: `buildAssets({ outdir, minify }) : Promise<void>` ghi `site.css`, `site.js` vào `WEB/wwwroot/assets`;
  `./build.ps1 [-Configuration Debug|Release] [-SkipPublish]`.

- [ ] **Step 1:** Viết test:

```js
test("sinh site.css và site.js với tên cố định", async () => {
  const read = await build(false);
  assert.match(read("site.css").toString(), /box-sizing/);
  assert.ok(read("site.js").length > 0);
});

test("bản phát hành được minify", async () => {
  const dev = (await build(false))("site.css").toString();
  const prod = (await build(true))("site.css").toString();
  assert.ok(prod.length < dev.length);
});
```

      (`build` là hàm trợ giúp như trong `RC/scripts/build-assets.test.mjs`.) `npm run test:scripts` → FAIL.

- [ ] **Step 2:** `build-assets.mjs` từ `RC`, chỉ giữ `buildAssets` cho CSS và TS (bỏ brand, fonts, plugin). CSS có
      `box-sizing: border-box`; `main.ts` đặt `document.documentElement.classList.add("js")`. → test PASS.
- [ ] **Step 3:** `package.json`: `build:assets`, `build:assets:prod`, `check:ts` (chỉ tsconfig `WEB/Frontend`),
      `check` = `format:check && lint:razor && test:scripts && check:tracking && check:phase-0 && check:design &&
check:ts && check:ts:prototype`.
- [ ] **Step 4:** `build.ps1` từ `RC`: tên solution/project; bỏ `check:usync`; thêm "Kiểm tra tài liệu Phase 0"
      (`check:phase-0`) và `check:ts:prototype`; thông báo thiếu solution trỏ `docs/van-hanh/dung-local.md`.
- [ ] **Step 5:** `build.yml` từ `RC`: giữ đến bước `./build.ps1`, `permissions: contents: read`, bỏ bước Release.
- [ ] **Step 6:** `./build.ps1` → "Tat ca buoc kiem tra bat buoc da dat."; `artifacts/publish/wwwroot/assets/site.css`
      tồn tại.
- [ ] **Step 7:** P02-T06 để `Đang làm` (chờ lượt CI), commit `P02-T06: assets, build.ps1, CI`.

### Task 6: Checkout sạch, tài liệu và báo cáo (P02-T07)

**Files:**

- Create: `docs/van-hanh/dung-local.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

- [ ] **Step 1:** Viết `dung-local.md` theo `RC/docs/van-hanh/dung-local.md`: công cụ, clone, setup, database, build,
      chạy, kiểm tra, lệnh hằng ngày, lỗi thường gặp. Bỏ bộ bàn giao, uSync, Production.
- [ ] **Step 2:** Commit, rồi `git clone --branch phase-2 C:\asp\redriver-entertainment <scratchpad>\sach`.
- [ ] **Step 3:** Trong bản clone, làm đúng theo tài liệu: `setup.ps1`, `Initialize-Development.ps1 -CreateAdmin
-Database RedRiverEntClean`, `build.ps1`, `start.ps1`, `verify-development.ps1` → tất cả đạt. Chỗ nào tài liệu
      sai thì sửa ở repo gốc và chạy lại.
- [ ] **Step 4:** Chạy `start-admin.ps1`, mở `https://localhost:44397/umbraco` và `/` bằng trình duyệt, chụp ảnh trang
      đăng nhập và trang chủ trống. Người dùng tự dán mật khẩu nếu muốn xem bên trong; đăng nhập đã được
      `verify-development.ps1` kiểm. `git status --porcelain` trong bản clone → rỗng.
- [ ] **Step 5:** Dừng website; `Initialize-Development.ps1` ở repo gốc để secrets trỏ lại `RedRiverEntDev`. Báo người
      dùng database `RedRiverEntClean` còn đó, hỏi trước khi xóa.
- [ ] **Step 6:** Đánh dấu P02-T07; ghi nguồn chép (file và commit `d8fdd6e`), kiểm tra đã/chưa chạy, báo cáo kết thúc
      theo mẫu trong nhật ký. Phase 2 ghi `Đang làm` cho đến khi CI xanh. `npm run check` → PASS. Commit
      `P02-T07: dung tu checkout sach va bao cao`.
- [ ] **Step 7:** Hỏi người dùng: đẩy nhánh `phase-2` lên GitHub để chạy CI? Sau lượt CI xanh: ghi link vào P02-T06,
      đóng phase, commit.
