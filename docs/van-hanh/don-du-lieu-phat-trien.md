# Dọn dữ liệu development và kiểm tra trước phát hành

**Task:** P09-T06. Áp dụng cho database development (`RedRiverEntDev` trên LocalDB). **Không bao giờ** chạy trên Staging
hoặc Production; công cụ từ chối nếu địa chỉ không phải `https://localhost`, máy chủ không phải LocalDB hoặc tên database
không phải development.

## Khi nào dùng

Khi công ty đã giao nội dung thật và người dùng muốn thay bộ demo/mẫu. Thứ tự:

1. Xem trước: `node --use-system-ca scripts/clean-dev-data.mjs`. Đọc kết quả, báo người dùng.
2. **Người dùng đồng ý trong chat ngay trước khi chạy thật.** Sao lưu database (hoặc chấp nhận khôi phục từ thùng rác).
3. Chạy thật: `node --use-system-ca scripts/clean-dev-data.mjs --execute`. Node được chuyển vào thùng rác của Umbraco
   (khôi phục được); thêm `--permanent` để xóa hẳn khỏi thùng rác.
4. Nhập nội dung thật vào các trang cố định (công cụ không xóa các trang này).
5. Kiểm tra: `node scripts/check-release-content.mjs <địa chỉ website> --api https://localhost:44397`.

Chạy từ terminal PowerShell (cần quyền LocalDB của người dùng hiện tại).

## Công cụ xóa gì

| Loại                                                                                               | Xử lý                                                                                                        |
| -------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| Node "MẪU" của Phase 3–8 (31 node) và node do bộ demo tạo (khóa trong `scripts/demo-manifest.mjs`) | Chuyển vào thùng rác; `--permanent` xóa hẳn                                                                  |
| Đơn vé, dòng đơn, lịch sử đơn, hạng vé, cấu hình bán vé (`ticketing.*`)                            | Xóa **toàn bộ dòng** (database development chỉ có dữ liệu thử) trong một giao dịch                           |
| Yêu cầu tư vấn (`dbo.rrConsultRequest`) và thư xếp hàng (`dbo.rrEmailOutbox`)                      | Xóa toàn bộ dòng, cùng giao dịch                                                                             |
| Trang cố định (Trang chủ, Giới thiệu, Không gian, Sự kiện…), thư mục dữ liệu, cấu hình website     | **Không xóa**; công ty thay chữ demo bằng nội dung thật (`check-release-content` báo trang còn sót)          |
| Tài khoản Backoffice thử (`THU …`, đã vô hiệu hóa)                                                 | **Không xóa**; chỉ liệt kê số lượng (Umbraco không cho xóa tài khoản đã đăng nhập; xóa tay bằng SQL khi cần) |

Không in dữ liệu khách; công cụ chỉ in số lượng và khóa.

## Kiểm tra trước phát hành

`check-release-content.mjs` đọc `sitemap.xml` của website đích, tải từng trang công khai và báo trang còn: chữ "MẪU",
"SAMPLE", nguồn "Demo — chưa xác nhận", ô chờ công ty (`[chờ công ty: …]`), JSON-LD chứa các dấu hiệu đó, hoặc ảnh thiếu
thuộc tính `alt`. Có `--api` thì báo thêm node mẫu/demo còn tồn tại. Thoát mã 1 nếu còn sót; đạt (mã 0) là điều kiện của
tiêu chí "không còn nội dung mẫu hoặc dữ liệu chưa xác nhận trên trang công khai" ở Phase 9.
