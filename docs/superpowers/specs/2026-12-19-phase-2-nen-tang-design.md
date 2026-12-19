# Thiết kế Phase 2 — Khởi tạo Umbraco và chuẩn hóa môi trường

**Ngày:** 19/12/2026 (Asia/Bangkok). **Trạng thái:** người dùng đã duyệt thiết kế ngắn trong chat.
**Phạm vi:** P02-T01 đến P02-T07 trong [kế hoạch triển khai](../../../KE-HOACH-TRIEN-KHAI.md#phase-2).

## 1. Mục đích

Dựng nền để từ Phase 3 làm được CMS: solution Umbraco chạy được từ bản clone sạch, cùng chuẩn công cụ với redriverco.

## 2. Mục tiêu, không làm, tránh

**Mục tiêu**

- Clone sạch → `setup.ps1` → `Initialize-Development.ps1` → `build.ps1` → chạy website và đăng nhập Backoffice.
- `format:check`, `check`, test đạt trên toàn bộ file đang quản lý; CI GitHub chạy đúng `build.ps1`.
- Chạy song song được với redriverco trên cùng máy.

**Không làm trong Phase 2**

- uSync, loại trang, Dictionary, `/vi` `/en`, chuyển `/` về `/vi` (Phase 3).
- Giao diện, font, logo từ bộ mẫu Phase 1 (Phase 4).
- Form tư vấn, phần mở rộng Backoffice (Phase 7). Bảng và migration đặt vé, EF Core (Phase 8).
- Đóng gói bản deploy lên GitHub Release, script deploy, bàn giao (Phase 11).

Cuối phase, website chỉ hiện trang trống mặc định của Umbraco.

**Tránh:** nội dung tập đoàn lọt sang; dùng chung database, secrets, cổng với redriverco; mật khẩu vào Git hoặc màn hình;
script của redriverco chạy vào dự án này; sửa repo redriverco.

## 3. Ràng buộc

| Hạng mục     | Giá trị                                                                                  |
| ------------ | ---------------------------------------------------------------------------------------- |
| .NET SDK     | 10.0.404, `rollForward: latestFeature`, không prerelease                                 |
| Node         | `>=24.11.1`                                                                              |
| Umbraco      | 17.8.2, quản lý phiên bản package tập trung, có file khóa `packages.lock.json`           |
| Solution     | `RedRiver.Entertainment.sln`; namespace gốc `RedRiver.Entertainment`                     |
| Ticketing    | Không tham chiếu Umbraco, kể cả gián tiếp                                                |
| Database     | `RedRiverEntDev` trên `(localdb)\MSSQLLocalDB`, collation `SQL_Latin1_General_CP1_CI_AS` |
| User secrets | `redriver-entertainment-development`                                                     |
| Cổng         | HTTP 5180, HTTPS 44397                                                                   |
| Format       | Mục 4.11 kế hoạch website: 4 dấu cách C#/Razor, 2 CSS/TS/JSON, 120 ký tự, UTF-8, LF      |

Máy phát triển hiện chỉ có SDK .NET 11 cài chung; SDK 10.0.404 nằm ở `%LOCALAPPDATA%\Microsoft\dotnet`. Script phải tự
tìm SDK đó như redriverco. `sqlcmd` trên máy là go-sqlcmd, không hiểu tên `(localdb)`.

## 4. Cách tiếp cận

| Cách                                            | Được                                 | Mất                             |
| ----------------------------------------------- | ------------------------------------ | ------------------------------- |
| **Chép có chọn lọc nền redriverco rồi đổi tên** | Công cụ đã chạy thật, đúng AGENTS.md | Phải rà tên, cổng, đường dẫn    |
| Tạo mới bằng template `dotnet new umbraco`      | Không sót gì của tập đoàn            | Dựng lại toàn bộ script, format |
| Chép cả repo rồi xóa bớt                        | Nhanh lúc đầu                        | Dễ sót nội dung và cấu hình cũ  |

**Chọn cách 1** (người dùng duyệt). Nguồn chép: `C:\asp\redriver-website` tại commit `d8fdd6e`; ghi file nguồn và commit
vào nhật ký.

## 5. Thiết kế

### 5.1. Solution

| Project                                   | Nội dung Phase 2                                            |
| ----------------------------------------- | ----------------------------------------------------------- |
| `src/RedRiver.Entertainment.Web`          | Umbraco, `Program.cs`, appsettings, `Frontend/` tối thiểu   |
| `src/RedRiver.Entertainment.Core`         | `DeploymentPolicy` (chặn lập chỉ mục)                       |
| `src/RedRiver.Entertainment.Ticketing`    | Class library trống, không phụ thuộc gì                     |
| `tests/RedRiver.Entertainment.Core.Tests` | Test `DeploymentPolicy`                                     |
| `tests/…Ticketing.Tests`                  | Test chốt: file khóa package của Ticketing không có Umbraco |

### 5.2. Ứng dụng web

Backoffice, website, Delivery API đăng ký nhưng tắt, `/health/live` trả `Healthy`. Môi trường khác Production gửi
`X-Robots-Tag: noindex, nofollow` và robots `Disallow: /`. Umbraco `Global:Id` sinh mới.

### 5.3. Cấu hình môi trường

`appsettings.json` chung; `.Development`, `.Staging`, `.Production` như redriverco (Staging và Production: HTTPS, runtime
Production, không tự cài, ModelsBuilder tắt). Connection string, tài khoản admin, `Imaging:HMACSecretKey` ở user secrets
(máy phát triển) hoặc biến môi trường (máy chủ). `Initialize-Development.ps1` đặt sẵn HMAC để Umbraco không tự ghi khóa
vào `appsettings.json`.

### 5.4. Script

`Initialize-Environment`, `setup`, `Initialize-Development` (tự dùng named pipe khi gặp `(localdb)`), `start`,
`start-admin`, `verify-development`, `format`, `format-powershell`, `format-razor`, `format-sql`, `check-razor-format`,
`razor-generics`, `build-assets`, `build.ps1`. Script sẵn có của Phase 0, 1 giữ nguyên và vẫn nằm trong chuỗi kiểm tra.
Chạy lại script khởi tạo không đổi mật khẩu, khóa HMAC và không xóa database.

### 5.5. Kiểm tra và CI

`build.ps1`: restore (locked) → tool restore → format:check → lint Razor → test script → đối soát nhật ký → kiểm tra tài
liệu Phase 0 và bộ mẫu → TypeScript → build assets → build → test → publish. GitHub Actions trên `windows-latest` chạy
đúng lệnh này, quyền `contents: read`.

### 5.6. Nghiệm thu

Clone mới vào thư mục tạm, chạy chuỗi ở mục 2 với database trống riêng (`RedRiverEntClean`), kiểm bằng
`verify-development.ps1`, `git status` sạch sau lần chạy đầu. Viết `docs/van-hanh/dung-local.md`. P02-T06 chỉ đánh dấu
hoàn thành khi có lượt CI xanh; việc đẩy lên GitHub phải hỏi người dùng trước.

## 6. Người triển khai tự quyết

Nội dung CSS/TS tối thiểu, câu chữ thông báo trong script, cấu trúc `dung-local.md` (theo bản redriverco, bỏ phần chưa
có).
