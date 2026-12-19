# Biên bản kiểm tra Phase 5 — nhóm trang giới thiệu

Ngày 19/12/2026, giờ Việt Nam. Môi trường: máy phát triển, database `RedRiverEntDev`, nội dung mẫu có nhãn MẪU/SAMPLE.

## Đã kiểm tra

| Nội dung                                                                                                               | Cách kiểm                                  | Kết quả                                             |
| ---------------------------------------------------------------------------------------------------------------------- | ------------------------------------------ | --------------------------------------------------- |
| Build đầy đủ (format, lint, test, uSync, publish)                                                                      | `build.ps1`                                | Đạt: 98 test script, 79 test Core, 1 test Ticketing |
| Trang chủ, Giới thiệu, Tổng quan, trang không gian, VI và EN                                                           | `scripts/verify-development.ps1`           | Đạt                                                 |
| Bản nháp không lộ; xuất bản đổi cả hai ngôn ngữ; khôi phục                                                             | Management API, sửa tóm tắt Hội trường lớn | Đạt                                                 |
| Gỡ xuất bản bài viết đã chọn: khối liên quan bỏ mục, giữ album                                                         | Management API                             | Đạt                                                 |
| Trang chủ khi các mục Sự kiện, Tin tức, Không gian, Thư viện, Liên hệ bị gỡ                                            | Management API                             | Lỗi lần đầu, đã sửa, đạt                            |
| Sự kiện đang diễn ra: vẫn nổi bật, không đếm ngược, chưa vào "đã tổ chức"                                              | Management API                             | Đạt                                                 |
| Không tràn ngang ở 360, 390, 768, 1024, 1440, 1920px với tên rất dài                                                   | 5 trang x VI/EN, 60 lượt                   | Đạt                                                 |
| Bàn phím: ô không gian có viền focus; hộp ảnh mở bằng Enter, chuyển ảnh bằng mũi tên, đóng bằng Esc, focus về thư viện | Trình duyệt trong ứng dụng                 | Đạt                                                 |
| Video mở đầu: không tải khi giảm chuyển động; tải lỗi thì giữ ảnh chờ                                                  | `frontend-logic.test.mjs`                  | Đạt ở mức logic                                     |

Ảnh: thư mục [anh](anh/).

## Lỗi tìm thấy khi kiểm tra và đã sửa

- Trang con của mục đã gỡ xuất bản vẫn bị liên kết với đường dẫn `#`.
- Thanh lối tắt cố định sáu cột nên bốn không gian để trống hai cột.
- Khối "đã tổ chức" hai mục để trống ô dưới.
- Liên kết sang trang Giới thiệu ghi "Xem tất cả".

## Chưa kiểm tra được

- Video mở đầu với tệp thật: chưa có video (DL-04).
- Thiết bị di động thật và trình đọc màn hình: để Phase 10.
- Dải đối tác hiển thị logo thật: chưa có đối tác được phép công bố.
- CI trên GitHub: nhánh chưa đẩy lên.

## Chờ nội dung

Ảnh, video, thông số, đối tác, số liệu năng lực và lời giới thiệu thật (DL-04, 07, 11–15). Trang đang dùng nội dung mẫu.
