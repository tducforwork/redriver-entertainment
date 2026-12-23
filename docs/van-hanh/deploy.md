# Deploy website Red River Entertainment lên máy chủ

Làm đúng thứ tự, mỗi bước có cách kiểm tra. Gặp tình huống không có trong tài liệu thì **dừng lại hỏi người phụ trách**,
không tự sửa database hay cấu hình máy chủ.

**Cập nhật:** 23/12/2026. Theo mẫu redriverco (`docs/van-hanh/deploy.md`, commit 9a80ed4). **Chưa cài lên máy chủ thật**; bộ
script mới diễn tập trên máy dev. Liên quan: [ghi chú phát hành](ghi-chu-phat-hanh.md), [sao lưu](sao-luu-phuc-hoi.md).

## 1. Hiểu trước khi làm

| Phần     | Gồm gì                                                         | Nằm ở đâu               |
| -------- | -------------------------------------------------------------- | ----------------------- |
| Code     | giao diện, chức năng, cấu trúc loại trang                      | Git                     |
| Nội dung | trang, bài viết, cấu hình website, người nhận email, tài khoản | database SQL Server     |
| Hình ảnh | ảnh tải lên CMS                                                | thư mục `wwwroot/media` |

| Script                      | Chạy ở đâu | Việc                                                                               |
| --------------------------- | ---------- | ---------------------------------------------------------------------------------- |
| `scripts/xuat-ban-giao.ps1` | máy dev    | Build, kiểm tra, đóng gói code + database + ảnh vào `artifacts/ban-giao/`          |
| `scripts/cai-ban-giao.ps1`  | máy chủ    | Cài cả gói. **Ghi đè database và ảnh.** Có chạy thử, sao lưu, khôi phục            |
| `scripts/cap-nhat.ps1`      | máy chủ    | Chỉ cập nhật code từ bản build `main` trên GitHub; giữ database, ảnh, `web.config` |

**Bản gốc của nội dung:** hiện là máy dev. Khi bắt đầu sửa nội dung trên Backoffice của máy chủ thì máy chủ thành bản gốc: từ
đó chỉ dùng `cap-nhat.ps1`, **không** cài đè bằng `cai-ban-giao.ps1` nữa.

## 2. Cài lần đầu

### Cần có

- Windows Server có IIS, PowerShell 7, ASP.NET Core Hosting Bundle 10 (runtime 10.0.15 trở lên).
- Database SQL Server 2022 trở lên, **trống, riêng cho website này**, và login có quyền `db_owner` trên đó.
- Một cổng còn trống, chứng chỉ HTTPS.

> **Máy chủ dùng chung.** Nếu cài lên máy chủ đang chạy redriverco và các site khác: chỉ thao tác trên site, app pool, thư mục
> và database của website này; không `iisreset`, không dừng IIS. Script từ chối ghi đè thư mục hoặc database đang chứa dữ liệu
> của website khác.

### Bước 1 — Tạo gói (máy dev)

Dừng website dev, rồi:

```powershell
./scripts/xuat-ban-giao.ps1
```

Gói **không** mang đơn vé, yêu cầu tư vấn, hàng đợi thư, cấu hình SMTP; tài khoản thử bị khóa. `TAI-KHOAN.txt` chứa mật khẩu
quản trị: gửi qua kênh riêng, không đưa vào Git hay chat. Chép **cả thư mục** gói lên máy chủ.

### Bước 2 — Tạo site IIS (máy chủ, PowerShell 7 quyền Administrator)

Ví dụ dùng cổng 8446. Lệnh đầu không in gì nghĩa là cổng còn trống; có in thì chọn cổng khác.

```powershell
Get-NetTCPConnection -State Listen -LocalPort 8446 -ErrorAction SilentlyContinue
$appcmd = "C:\Windows\System32\inetsrv\appcmd.exe"
New-Item -ItemType Directory -Force D:\Source\RedRiverEnt
& $appcmd add apppool /name:RedRiverEnt /managedRuntimeVersion: /startMode:AlwaysRunning
& $appcmd add site /name:RedRiverEnt /physicalPath:D:\Source\RedRiverEnt /bindings:https/*:8446:
& $appcmd set app RedRiverEnt/ /applicationPool:RedRiverEnt
$thumb = (Get-ChildItem Cert:\LocalMachine\My | Where-Object Subject -eq 'CN=localhost' | Select-Object -First 1).Thumbprint
netsh http add sslcert ipport=0.0.0.0:8446 certhash=$thumb "appid={7b0d1c52-6a0e-4a55-9d0f-2f6f7c1b8e46}"
netsh advfirewall firewall add rule name="RedRiverEnt website 8446" dir=in action=allow protocol=TCP localport=8446
icacls D:\Source\RedRiverEnt /grant "IIS AppPool\RedRiverEnt:(OI)(CI)M"
```

Chứng chỉ `CN=localhost` chỉ để chạy thử: trình duyệt sẽ cảnh báo.

### Bước 3 — Chạy thử (không thay đổi gì)

Trong thư mục gói:

```powershell
./cai-ban-giao.ps1 -SitePath D:\Source\RedRiverEnt -SqlServer '<máy SQL>,<cổng>' -Database <tên> -SqlUser <login> -Url https://<địa chỉ>:8446 -ChayThu
```

Script hỏi mật khẩu SQL, không in ra. Đạt: "Kết nối SQL đạt", "Bộ bàn giao hợp lệ", "Chạy thử xong: chưa thay đổi gì".

### Bước 4 — Cài thật

Chạy lại lệnh trên, bỏ `-ChayThu`, gõ đúng tên database khi được hỏi. Lần đầu script tự tạo `web.config` (chuỗi kết nối, địa
chỉ, khóa ký ảnh, môi trường `Staging`, bật nhận tư vấn, tắt đặt vé); các lần sau giữ nguyên file này. Đạt: "HOÀN TẤT".

`web.config` chứa mật khẩu SQL: không gửi qua chat, không đưa vào Git.

### Bước 5 — Sau khi cài

1. Đăng nhập `/umbraco` bằng `TAI-KHOAN.txt`, đổi mật khẩu, xóa file đó trên máy chủ.
2. Mục Tư vấn: nhập SMTP ở tab “Gửi thư (SMTP)”, bấm “Gửi thư thử”; kiểm tra tab “Người nhận”.
3. Gửi thử một yêu cầu ở trang Liên hệ, kiểm tra hộp thư nhận.
4. Cần đo lượt truy cập: nhập mã ở Cấu hình website → tab “Mã phân tích” (xem ghi chú phát hành).

## 3. Cập nhật code

Mỗi lần merge vào `main`, GitHub Actions build, kiểm tra rồi đặt gói vào GitHub Release `ban-moi-nhat`. **Bước này chỉ có hiệu
lực sau khi thay đổi ở `.github/workflows/build.yml` vào `main`.**

Một lần trên máy chủ: chép `scripts/cap-nhat.ps1` thành `D:\Source\cap-nhat-ent.ps1` (redriverco đã dùng tên `cap-nhat.ps1`), tạo
GitHub token fine-grained chỉ đọc (Contents: Read-only) cho repo `tducforwork/redriver-entertainment`, rồi chạy bằng đúng tài
khoản Windows sẽ cập nhật:

```powershell
D:\Source\cap-nhat-ent.ps1 -LuuToken
```

Mỗi lần cập nhật:

```powershell
D:\Source\cap-nhat-ent.ps1 -ChayThu
D:\Source\cap-nhat-ent.ps1
```

Script sao lưu code, bật trang bảo trì, chép code mới, kiểm tra `/vi/`, `/en/`, `/umbraco`; lỗi thì tự quay về code cũ. Bản có
thay đổi loại trang hoặc từ điển: vào Backoffice > Settings > uSync > **Import**.

## 4. Lên tên miền thật

Chỉ làm khi bản chạy thử đã được duyệt và các mục chặn trong [sổ tồn đọng](../phase-10/ton-dong.md) đã đóng (chính sách, điều
khoản, tiêu đề bảo mật).

1. Sao lưu website cũ. Ghi lại bản ghi DNS hiện tại để quay về khi cần.
2. Thêm binding `https *:443` cho `redriver-entertainment.com.vn` và `www`, bật SNI, gắn chứng chỉ hợp lệ có tự gia hạn.
3. Sửa `web.config`: `ASPNETCORE_ENVIRONMENT` thành `Production` (cho phép công cụ tìm kiếm), và đổi sang tên miền thật ở
   `Umbraco__CMS__WebRouting__UmbracoApplicationUrl`, `Seo__PublicBaseUrl`, `Ticketing__PublicBaseUrl`,
   `Ticketing__StaffBaseUrl`.
4. Chặn `/umbraco` và `/quan-ly-ve` với địa chỉ ngoài mạng công ty.
5. Trỏ tên miền sang máy chủ mới, kiểm tra HTTPS, trang chính, chuyển hướng địa chỉ cũ, form, email.

Quay về website cũ: đổi bản ghi DNS về giá trị đã ghi ở bước 1, khi hosting cũ còn hoạt động.

## 5. Quay lại bản trước

- Chỉ code: `D:\Source\cap-nhat-ent.ps1 -KhoiPhuc D:\Source\RedRiverEnt-sao-luu\code-<ngày-giờ>`.
- Toàn bộ: chạy `cai-ban-giao.ps1` như bước 4, thêm `-KhoiPhuc D:\Source\RedRiverEnt-sao-luu\<ngày-giờ>`. Đơn và yêu cầu nhận
  sau thời điểm sao lưu sẽ mất.

## 6. Lỗi thường gặp

| Hiện tượng                            | Xử lý                                                                                       |
| ------------------------------------- | ------------------------------------------------------------------------------------------- |
| Script không chạy, báo `#Requires`    | Đang ở Windows PowerShell 5.1: mở `pwsh`                                                    |
| "đang chứa dữ liệu không phải của..." | Sai thư mục hoặc database: kiểm tra lại tham số, không tìm cách bỏ qua                      |
| 500.19 hoặc 500.30                    | Thiếu Hosting Bundle 10, hoặc chưa khởi động lại IIS sau khi cài (làm ngoài giờ, báo trước) |
| 500 hoặc 503 sau khi cài              | Đọc file mới nhất trong `umbraco\Logs` của website                                          |
| Tab SMTP báo mật khẩu không đọc được  | Khóa ở `umbraco\Data\RedRiver\MailKeys` đã mất hoặc đổi máy: nhập lại mật khẩu              |
| Gửi thư thử báo lỗi kết nối           | Máy chủ chặn cổng ra: `Test-NetConnection smtp.gmail.com -Port 587`                         |
