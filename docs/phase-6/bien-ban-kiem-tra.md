# Biên bản kiểm tra Phase 6 — Sự kiện, Tin tức, Thư viện ảnh

Ngày 21/12/2026, giờ Việt Nam. Môi trường: máy phát triển, database `RedRiverEntDev`, nội dung mẫu có nhãn MẪU/SAMPLE
(thêm bằng `scripts/seed-noi-dung.mjs --publish`). Chỉ mục Examine công khai dựng lại một lần (57 mục).

## Đã kiểm tra

| Nội dung                                                                                       | Cách kiểm                                      | Kết quả                             |
| ---------------------------------------------------------------------------------------------- | ---------------------------------------------- | ----------------------------------- |
| Build, format, lint Razor, test script, uSync, theo dõi, kiểm tra TypeScript                   | `npm run check`, `dotnet build`                | Đạt                                 |
| Test Core (tab sự kiện, tham số URL, lọc tin, bài liên quan, bỏ dấu, mục lục) và `swipeStep`   | `dotnet test`, `node --test`                   | Đạt: 99 test Core, 6 test giao diện |
| Danh sách sự kiện: 2 tab, lọc loại, 9 thẻ mỗi trang, trang 2                                   | Trình duyệt, tiếng Việt                        | Đạt                                 |
| Sự kiện kết thúc trong ngày tự sang "Đã tổ chức"                                               | Sự kiện mẫu `sample-today`                     | Đạt                                 |
| Tham số lạ (`page=999`, `tab=x`, loại không có, `page=abc`, `category=zzz`)                    | Trình duyệt                                    | Đạt: 200, về trang gần nhất         |
| Lọc không có kết quả: thông báo và nút bỏ lọc                                                  | `?type=…&tab=past`                             | Đạt                                 |
| Đổi ngôn ngữ giữ `?tab=past`                                                                   | Liên kết đổi ngôn ngữ                          | Đạt                                 |
| Tin tức: bài nổi bật chỉ ở trang 1 không lọc, 9 bài mỗi trang, lọc nhóm                        | Trình duyệt, VI và EN                          | Đạt                                 |
| Tìm có dấu và không dấu ra cùng kết quả                                                        | `q=đêm nhạc`, `q=dem nhac`, `q=tin so 7`       | Đạt                                 |
| `q` là HTML, chỉ dấu câu, dài 300 ký tự                                                        | Trình duyệt                                    | Đạt: chữ được mã hóa, cắt 100       |
| Bài viết: mục lục 3 tiêu đề, id duy nhất, sao chép liên kết, 3 bài liên quan, liên kết sự kiện | Bài mẫu 11                                     | Đạt                                 |
| Bài nháp không lộ ở danh sách, tìm kiếm, truy cập thẳng (404)                                  | Gỡ xuất bản bài và loại sự kiện, rồi khôi phục | Đạt                                 |
| Loại sự kiện gỡ xuất bản: biến khỏi bộ lọc, sự kiện vẫn hiện                                   | Như trên                                       | Đạt                                 |
| Thư viện ảnh, album, album rỗng, album hiện trên trang sự kiện đã diễn ra                      | Trình duyệt                                    | Đạt                                 |
| Hộp ảnh lớn mở, có chú thích, đóng được                                                        | Trình duyệt                                    | Đạt                                 |

## Lỗi tìm thấy khi kiểm tra và đã sửa

- Trình format Razor làm lệch thụt lề khi biến lặp tên `type`; đổi tên biến.
- Album mẫu rỗng thiếu ảnh bìa nên không xuất bản được; thêm ảnh bìa vào dữ liệu mẫu.

## Chưa kiểm tra được

- Vuốt ngang trên điện thoại thật (mới kiểm tra logic `swipeStep` và gửi sự kiện cảm ứng giả).
- Ảnh chụp màn hình các trang: chưa lưu vào `anh/`.
- Màn hình hẹp, trình đọc màn hình, tắt script: chỉ xem lướt ở khung nhỏ, chưa chạy ma trận kích thước. Để Phase 10.
- Dựng lại chỉ mục sau triển khai thật: cần làm ở Phase 11.
