# Quy trình đổi và triển khai cấu trúc CMS

**Áp dụng từ:** 19/12/2026 (Asia/Bangkok, UTC+07:00). **Task:** P03-T06. Theo bản của redriverco.

Cấu trúc CMS gồm Data Type, loại tài liệu, ngôn ngữ và Dictionary. uSync lưu ở
`src/RedRiver.Entertainment.Web/uSync/v17`, Git là nguồn gốc. Nhóm người dùng do
`src/RedRiver.Entertainment.Web/Migrations/EntertainmentMigrationPlan.cs` tạo. Nội dung, media và tài khoản không nằm
trong Git.

## 1. Cấu hình theo môi trường

| Môi trường  | Ghi file khi lưu (`ExportOnSave`) | Nhập khi khởi động | Ghi chú                     |
| ----------- | --------------------------------- | ------------------ | --------------------------- |
| Development | `Settings`                        | Chỉ ở lần cài đầu  | Database mới tự có cấu trúc |
| Staging     | `None`                            | Không              | Nhập có kiểm soát, mục 4    |
| Production  | `None`                            | Không              | Nhập có kiểm soát, mục 4    |

`npm run check:usync` (có trong `build.ps1`) chặn: thư mục nội dung, media, người dùng trong `uSync/v17`; cấu hình tự
nhập trên máy chủ; thiếu cấu hình Dictionary; template ở loại không phải trang; model trong `Models/Generated` lệch cấu
trúc.

## 2. Đổi cấu trúc (máy phát triển)

1. Sửa trong Backoffice; uSync ghi ngay file tương ứng. Không sửa file uSync bằng tay.
2. Xem diff trong `uSync/v17`, chỉ được có thay đổi đúng ý định. File đánh dấu xóa (`<Empty … Change="Delete" />`) giữ
   lại để máy khác cũng xóa theo.
3. Đổi loại tài liệu hoặc trường thì sinh lại model: Settings → Models Builder → **Generate models**.
4. Chạy `./build.ps1`, commit file uSync và model cùng mã dùng đến cấu trúc mới.
5. Đổi nhãn Dictionary cũng theo quy trình này.

Đổi nhóm quyền: không sửa nhóm có sẵn trên máy chủ; thêm bước mới vào `EntertainmentMigrationPlan` (ví dụ
`rre-user-groups-2`) và cập nhật [ma trận quyền](../phase-3/ma-tran-quyen.md).

## 3. Database mới cho máy phát triển

1. Tạo database và chạy website ở Development (xem [dựng local](dung-local.md)). uSync tự nhập ở lần khởi động đầu; đợi
   log ghi `uSync First boot complete` rồi mới đăng nhập.
2. Dựng cây trang mẫu khi website đang chạy:

```powershell
node --use-system-ca scripts/seed-noi-dung.mjs
```

Script chỉ chạy với `https://localhost`, chỉ tạo node còn thiếu (lưu nháp, chưa xuất bản) và khóa “Cấu hình website”.

## 4. Triển khai lên Staging/Production

Chưa kiểm chứng vì chưa có máy chủ (Phase 11).

1. Triển khai mã; bản phát hành có thư mục `uSync/v17`. Migration nhóm quyền tự chạy khi khởi động.
2. Settings → uSync: chạy **Report** cho nhóm Settings, đọc danh sách, rồi **Import**. Không vào được giao diện thì đặt
   `uSync__Settings__ImportAtStartup=Settings` cho **một** lần khởi động rồi gỡ.
3. Report lại phải còn 0 thay đổi.
4. Sau khi tạo node “Cấu hình website”: Users → nhóm “Người duyệt” và “Biên tập viên” → quyền theo node → node đó chỉ để
   **Đọc**. Script seed không chạy trên máy chủ.
5. Trang chủ → Culture and Hostnames: thêm `/vi` (vi-VN) và `/en` (en-US). Script seed chỉ làm việc này trên máy local.
6. Đặt `Umbraco:CMS:WebRouting:UmbracoApplicationUrl` và SMTP để người duyệt nhận thông báo.
7. Tài khoản thật chỉ gán vào `rrReviewer`, `rrEditor`, `rrTicketManager`, `rrTicketViewer` hoặc `admin`.
