# Dữ liệu website cũ — nơi lưu và cách đọc

**Task:** P00-T01. **Lập ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Dành cho người và AI làm việc với nội dung cũ.** Dữ liệu nặng nằm **ngoài dự án**; trong Git chỉ có tài liệu chỉ đường
này và các hồ sơ Phase 0 cùng thư mục.

## 1. Nơi lưu

```text
C:\asp\redriver-entertainment-du-lieu-cu\
```

Đường dẫn này chỉ có trên máy phát triển đã chuẩn bị dữ liệu. Máy khác, CI hoặc phiên đám mây **không có** dữ liệu; khi đó
dùng các hồ sơ Phase 0 trong Git và báo cho người dùng, không tự cào lại hoặc đoán nội dung. Nếu thư mục được chuyển chỗ,
sửa đường dẫn ở file này.

## 2. Nguồn và cách lấy

| Phần                          | Nguồn                                                                                                                                                                                                                                           | Thời điểm                  |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------- |
| 13 trang, ảnh, phân loại ảnh  | Trích phần `RE` (redriver-entertainment.com.vn) từ bản cào đầy đủ của dự án redriverco (`C:\asp\redriver-du-lieu-cu\2026-12-03-day-du`), cào bằng công cụ `C:\asp\redriver-cong-cu-cao` (Playwright + Edge headless, qua http vì HTTPS hết hạn) | Cào 03/12/2026 09:28–09:34 |
| Kiểm tra lại trang đang chạy  | Script đọc lại 13 URL đã biết, các URL lỗi và danh sách bài viết qua http                                                                                                                                                                       | 18/12/2026                 |
| Trang Đặt vé, trang Đăng nhập | Bản cào 03/12 bỏ qua các trang này (luật bỏ qua đăng nhập/đặt vé của công cụ). Lấy bổ sung HTML qua http GET, không gửi form                                                                                                                    | 18/12/2026                 |

**Vì sao không cào lại toàn bộ:** công cụ cào của redriverco đã cào website này ngày 03/12/2026 cùng hai website khác,
có bước che dữ liệu cá nhân và phân loại ảnh thủ công. Kiểm tra lại ngày 18/12/2026 cho thấy website không đổi về cấu trúc:
13 URL của bản 03/12 vẫn trả 200, 3 URL lỗi cũ vẫn lỗi, cùng 8 bài viết; các URL bản 03/12 bỏ qua cho kết quả `/intro/dat-ve.ticket` và `/login` trả 200, `/page/dat-ve.ticket` trả 500 (mục 5). Cào lại sẽ cho cùng nội dung nhưng mất phần phân loại đã
làm. Nếu website cũ thay đổi trước khi chuyển dữ liệu (Phase 9), cào lại phần `RE` và ghi đính chính ở file này.

## 3. Thứ tự đọc để đỡ tốn dung lượng

1. [Kiểm kê website cũ](kiem-ke-website-cu.md) — kết luận, phân loại nội dung, dữ liệu thương hiệu, không gian, vé.
2. [Ma trận trang](ma-tran-trang.md) — trang mới lấy nội dung từ đâu.
3. `2026-12-03-day-du\trang\redriver-entertainment\<trang>\noi-dung.md` **của đúng trang cần dùng**: nội dung theo thứ tự
   trên trang, đã che dữ liệu cá nhân; mỗi dòng ảnh trỏ tới file đã lưu, kèm số ảnh và mức phân loại.
4. `2026-12-03-day-du\trang\redriver-entertainment\phan-chung.md`: chỉ đọc khi cần menu hoặc chân trang.
5. `phan-loai-anh-RE-2026-12-03.csv`: chỉ lọc các dòng cần theo cột `so`, `linhVuc`, `muc`.
6. `2026-12-18-bo-sung\`: chỉ khi cần trang Đặt vé cũ hoặc kết quả kiểm tra lại.
7. Chỉ mở ảnh khi thật sự cần xem.

Không đọc cả thư mục một lượt. Không mở `goc.html`, `sau-js.html`, `trang.json` hoặc `toan-trang.jpg` nếu `noi-dung.md` đã
đủ.

## 4. Cấu trúc

| Đường dẫn trong thư mục dữ liệu                                           | Nội dung                                                                   | Đã che dữ liệu cá nhân     |
| ------------------------------------------------------------------------- | -------------------------------------------------------------------------- | -------------------------- |
| `2026-12-03-day-du\trang\redriver-entertainment\<trang>\noi-dung.md`      | Chữ, ảnh, liên kết theo thứ tự (13 trang)                                  | Có, tự động                |
| `2026-12-03-day-du\trang\redriver-entertainment\phan-chung.md`            | Menu và chân trang                                                         | Có, tự động                |
| `...\goc.html`, `...\sau-js.html`, `...\trang.json`, `...\toan-trang.jpg` | HTML gốc, HTML sau JavaScript, dữ liệu phần tử, ảnh chụp toàn trang 1440px | **Không**                  |
| `2026-12-03-day-du\tai-nguyen\`                                           | 59 file ảnh/SVG dùng trên website, tên `NNN-<tên gốc>` (NNN = số ảnh)      | Không áp dụng              |
| `2026-12-03-day-du\manifest-RE.json`                                      | Trang, URL lỗi, URL bỏ qua của phần `RE` (trích từ manifest đầy đủ)        | Không                      |
| `phan-loai-anh-RE-2026-12-03.csv`                                         | 59 dòng phân loại ảnh có xuất hiện trên website RE                         | —                          |
| `2026-12-18-bo-sung\kiem-tra-lai-18-12.txt`                               | Kết quả kiểm tra lại trạng thái URL và danh sách bài viết                  | Không chứa dữ liệu cá nhân |
| `2026-12-18-bo-sung\dat-ve\goc.html`, `so-do-ghe-map.jpg`                 | HTML trang Đặt vé cũ và ảnh “sơ đồ ghế” nó dùng                            | **Không**                  |
| `2026-12-18-bo-sung\dang-nhap-goc.html`                                   | HTML trang Đăng nhập cũ                                                    | **Không**                  |

Dung lượng khoảng 142 MB, phần lớn là ảnh gốc 6720×4480.

**Số ảnh `#`:** dùng chung số với bản phân loại của redriverco (`phan-loai-anh-2026-12-03.csv` bên đó): ảnh nội dung RE
là #82–#110, ảnh giao diện và logo đối tác #135–#166. Ảnh mảng sự kiện đăng trên redriverco.com (#4, #5, #7, #8, #23,
#30) nằm trong dữ liệu redriverco, không sao chép sang đây; tra ở `C:\asp\redriver-du-lieu-cu` khi cần.

**Mức ảnh** (theo phân loại redriverco): A dùng được; B cần xử lý (người nhận diện được, chữ cá nhân trên ảnh); C chưa rõ
nguồn; D không dùng (ảnh kho, có watermark/logo bên khác, ảnh giao diện, logo bên thứ ba).

## 5. Kiểm tra lại ngày 18/12/2026

| URL (http://redriver-entertainment.com.vn…) | 03/12         | 18/12              |
| ------------------------------------------- | ------------- | ------------------ |
| `/`                                         | 200           | 200                |
| `/intro/gioi-thieu.introduce`               | 200           | 200                |
| `/intro/dich-vu.services`                   | 200           | 200                |
| `/intro/tin-tuc.news`                       | 200           | 200                |
| `/intro/lien-he.contact_company`            | 200           | 200                |
| `/article/…` (8 bài, cùng danh sách)        | 200           | 200                |
| `/intro/dat-ve.ticket`                      | bỏ qua        | 200                |
| `/login`                                    | bỏ qua        | 200                |
| `/page/dat-ve.ticket`                       | bỏ qua        | 500                |
| `/page/lien-he.contact_company`             | 500           | 500                |
| `/term-and-condition`                       | 404           | 404                |
| `/new/tin-tuc.news`                         | 404           | 404                |
| `/robots.txt`, `/sitemap.xml`               | —             | 404                |
| `https://…/`                                | lỗi chứng chỉ | `CERT_HAS_EXPIRED` |

## 6. Quy tắc dùng

- Dữ liệu chỉ để tham khảo khi biên tập; không đưa file gốc, HTML hoặc dữ liệu cá nhân vào Git.
- Ảnh chưa có quyền sử dụng được xác nhận. Ảnh mức D không dùng.
- Trang Đặt vé cũ chỉ đọc bằng GET; không gửi form, không tạo đơn trên website cũ.
- Không công bố số liệu, giá vé, đối tác hoặc địa chỉ từ website cũ khi chưa được xác nhận (xem
  [kiểm kê](kiem-ke-website-cu.md) mục 6).
