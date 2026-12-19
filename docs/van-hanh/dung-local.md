# Dựng và chạy Red River Entertainment trên máy local

Mọi lệnh chạy trong **PowerShell 7** (`pwsh`) tại thư mục gốc dự án.

**Cập nhật:** 19/12/2026. Nền tảng: Umbraco 17.8.2 LTS, .NET SDK 10.0.404, Node.js 24 LTS, SQL Server LocalDB.

Đã có cấu trúc nội dung hai ngôn ngữ, nhóm quyền (Phase 3), giao diện chung và trang Chi tiết sự kiện (Phase 4);
các trang khác mới có banner. Đổi cấu trúc CMS theo [quy trình schema](quy-trinh-schema.md).

## 1. Tóm tắt nhanh

Máy đã cài công cụ (mục 2):

```powershell
git clone https://github.com/tducforwork/redriver-entertainment.git C:\asp\redriver-entertainment
```

```powershell
cd C:\asp\redriver-entertainment
```

```powershell
./scripts/setup.ps1
```

```powershell
./scripts/Initialize-Development.ps1 -CreateAdmin
```

```powershell
./build.ps1 -SkipPublish
```

```powershell
./scripts/start-admin.ps1
```

- Website: http://localhost:5180
- Backoffice: https://localhost:44397/umbraco (mật khẩu được chép vào clipboard, dán bằng Ctrl+V)
- Dừng: Ctrl+C.

## 2. Cài công cụ (một lần cho mỗi máy)

| Công cụ            | Ghi chú                                                                               |
| ------------------ | ------------------------------------------------------------------------------------- |
| Git                | Lấy mã nguồn                                                                          |
| PowerShell 7       | Windows PowerShell 5.1 không chạy được các script                                     |
| Node.js 24 LTS     | Cài từ nodejs.org; npm đi kèm                                                         |
| SQL Server LocalDB | Bản 2022 hoặc 2025                                                                    |
| sqlcmd             | Tạo database; go-sqlcmd dùng được, script tự xử lý tên `(localdb)`                    |
| .NET SDK 10.0.404  | Không cần tự cài: `setup.ps1` cài vào `%LOCALAPPDATA%\Microsoft\dotnet` nếu còn thiếu |

Website tập đoàn (redriverco) chạy song song được: khác database, user secrets, cổng
và tên cookie Backoffice (`RRENT_UCONTEXT`, hậu tố `-rrent`), nên đăng nhập hai bên cùng lúc không đá nhau.

## 3. Cài thư viện

`./scripts/setup.ps1` cài SDK (nếu thiếu), PSScriptAnalyzer 1.25.0, rồi `npm ci`, `dotnet tool restore` và
`dotnet restore --locked-mode`.

Muốn gọi `dotnet` trực tiếp trong terminal, chạy trước:

```powershell
. ./scripts/Initialize-Environment.ps1
```

## 4. Database phát triển

`./scripts/Initialize-Development.ps1 -CreateAdmin` khởi động LocalDB, tạo database `RedRiverEntDev`, lưu chuỗi kết
nối, tài khoản quản trị và khóa ký ảnh vào **.NET user secrets** (ngoài repo, tại
`%APPDATA%\Microsoft\UserSecrets\redriver-entertainment-development\secrets.json`). Không in mật khẩu. Không commit,
không gửi file này.

Chạy lại script không đổi mật khẩu, khóa và không xóa database. Dùng database khác (tên phải bắt đầu bằng
`RedRiverEnt`): thêm `-Database <tên>`. User secrets chỉ giữ một chuỗi kết nối, nên chạy lại script không tham số để quay
về `RedRiverEntDev`.

## 5. Build

```powershell
./build.ps1
```

Chạy: restore → kiểm tra format → lint Razor → test script → đối soát nhật ký → tài liệu Phase 0, bộ mẫu thiết kế →
TypeScript → build CSS/TS → build → test .NET → publish vào `artifacts/publish`. Dừng ở bước lỗi đầu tiên. CI trên GitHub
chạy đúng lệnh này. `-SkipPublish` bỏ bước publish; `-Configuration Debug` dùng khi website bản Release đang chạy.

Hai script chạy website dùng `--no-build`, nên phải build Release trước.

## 6. Chạy website

| Lệnh                             | Địa chỉ                                          | Dùng khi           |
| -------------------------------- | ------------------------------------------------ | ------------------ |
| `./scripts/start-admin.ps1`      | https://localhost:44397 và http://localhost:5180 | Cần vào Backoffice |
| `./scripts/start.ps1`            | http://localhost:5180                            | Chỉ xem website    |
| `./scripts/start.ps1 -Port 5181` | http://localhost:5181                            | Cổng 5180 đang bận |

Kiểm tra sống: `/health/live`. Ngoài Production, website chặn lập chỉ mục.

Khi website đang chạy:

```powershell
./scripts/verify-development.ps1
```

Database mới: đợi log ghi `uSync First boot complete` rồi mới đăng nhập. Dựng cây trang mẫu (website đang chạy bằng
`start-admin.ps1`):

```powershell
node --use-system-ca scripts/seed-noi-dung.mjs --publish
```

`--publish` xuất bản các trang mẫu để xem được trên website; không dùng trên dữ liệu thật. Xem thử các thành phần giao
diện (chỉ ở Development): http://localhost:5180/\_thanh-phan (`?lang=en` cho tiếng Anh).

## 7. Lệnh hằng ngày

```powershell
npm run format
```

```powershell
npm run check
```

```powershell
npm run build:assets
```

## 8. Lỗi thường gặp

| Hiện tượng                                     | Cách xử lý                                                          |
| ---------------------------------------------- | ------------------------------------------------------------------- |
| `dotnet` báo không có SDK 10.0.404             | `. ./scripts/Initialize-Environment.ps1` hoặc `./scripts/setup.ps1` |
| Script báo cần PowerShell 7                    | Mở `pwsh`                                                           |
| `start.ps1` lỗi ngay, không tìm thấy bản build | `./build.ps1 -SkipPublish`                                          |
| Build không ghi được file trong `bin/Release`  | Dừng website (Ctrl+C) hoặc build Debug                              |
| Đăng nhập Backoffice qua http không được       | Dùng `start-admin.ps1` và địa chỉ https                             |
| Trang mẫu trả 404                              | Chưa xuất bản: chạy seed với `--publish`                            |

Tài liệu liên quan: [kế hoạch triển khai](../../KE-HOACH-TRIEN-KHAI.md), [nhật ký](../../NHAT-KY-TRIEN-KHAI.md).
