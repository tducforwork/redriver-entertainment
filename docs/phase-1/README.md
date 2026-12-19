# Phase 1 — Bộ duyệt thiết kế

**Cập nhật:** 19/12/2026. **Trạng thái:** Hoàn thành — người dùng duyệt thiết kế 19/12/2026 08:41. Nội dung, logo và ảnh chính thức vẫn chờ công ty (mục 4).

## 1. Xem bản duyệt

Mở [bộ duyệt 16 màn hình](prototype/index.html): chọn màn hình, trạng thái, chiều rộng và VI/EN. Hoặc chạy
`npm run preview:design` từ gốc dự án rồi mở http://127.0.0.1:5182/. Bộ mẫu là HTML tĩnh: form không gửi dữ liệu, sự
kiện, giá vé, mã đơn là dữ liệu thử bố cục; ảnh là ảnh tạm chờ quyền dùng (DL-23). Ghi chú vàng viền trái trên trang là
lời nhắn cho người duyệt, website thật không có.

| Mã  | Màn hình             | Mẫu bấm được                             | Desktop 1440                            | Mobile 390                             | Bản EN                                                                                 |
| --- | -------------------- | ---------------------------------------- | --------------------------------------- | -------------------------------------- | -------------------------------------------------------------------------------------- |
| M01 | Trang chủ            | [Mở](prototype/trang-chu.html)           | [JPG](anh/trang-chu-1440.jpg)           | [JPG](anh/trang-chu-390.jpg)           | [1440](anh/trang-chu-en-1440.jpg), [390](anh/trang-chu-en-390.jpg)                     |
| M02 | Chi tiết sự kiện     | [Mở](prototype/su-kien-chi-tiet.html)    | [JPG](anh/su-kien-chi-tiet-1440.jpg)    | [JPG](anh/su-kien-chi-tiet-390.jpg)    | [1440](anh/su-kien-chi-tiet-en-1440.jpg), [390](anh/su-kien-chi-tiet-en-390.jpg)       |
| M03 | Form giữ chỗ         | [Mở](prototype/dat-cho.html)             | [JPG](anh/dat-cho-1440.jpg)             | [JPG](anh/dat-cho-390.jpg)             | [1440](anh/dat-cho-en-1440.jpg), [390](anh/dat-cho-en-390.jpg)                         |
| M04 | Xác nhận đơn         | [Mở](prototype/xac-nhan-don.html)        | [JPG](anh/xac-nhan-don-1440.jpg)        | [JPG](anh/xac-nhan-don-390.jpg)        | [1440](anh/xac-nhan-don-en-1440.jpg), [390](anh/xac-nhan-don-en-390.jpg)               |
| M05 | Không gian & Dịch vụ | [Mở](prototype/khong-gian.html)          | [JPG](anh/khong-gian-1440.jpg)          | [JPG](anh/khong-gian-390.jpg)          | [1440](anh/khong-gian-en-1440.jpg), [390](anh/khong-gian-en-390.jpg)                   |
| M06 | Trang không gian     | [Mở](prototype/khong-gian-chi-tiet.html) | [JPG](anh/khong-gian-chi-tiet-1440.jpg) | [JPG](anh/khong-gian-chi-tiet-390.jpg) | [1440](anh/khong-gian-chi-tiet-en-1440.jpg), [390](anh/khong-gian-chi-tiet-en-390.jpg) |
| M07 | Liên hệ              | [Mở](prototype/lien-he.html)             | [JPG](anh/lien-he-1440.jpg)             | [JPG](anh/lien-he-390.jpg)             | [1440](anh/lien-he-en-1440.jpg), [390](anh/lien-he-en-390.jpg)                         |
| M08 | Danh sách sự kiện    | [Mở](prototype/su-kien.html)             | [JPG](anh/su-kien-1440.jpg)             | [JPG](anh/su-kien-390.jpg)             | —                                                                                      |
| M09 | Giới thiệu           | [Mở](prototype/gioi-thieu.html)          | [JPG](anh/gioi-thieu-1440.jpg)          | [JPG](anh/gioi-thieu-390.jpg)          | —                                                                                      |
| M10 | Tin tức              | [Mở](prototype/tin-tuc.html)             | [JPG](anh/tin-tuc-1440.jpg)             | [JPG](anh/tin-tuc-390.jpg)             | —                                                                                      |
| M11 | Bài viết             | [Mở](prototype/bai-viet.html)            | [JPG](anh/bai-viet-1440.jpg)            | [JPG](anh/bai-viet-390.jpg)            | —                                                                                      |
| M12 | Thư viện ảnh         | [Mở](prototype/thu-vien.html)            | [JPG](anh/thu-vien-1440.jpg)            | [JPG](anh/thu-vien-390.jpg)            | —                                                                                      |
| M13 | Album                | [Mở](prototype/album.html)               | [JPG](anh/album-1440.jpg)               | [JPG](anh/album-390.jpg)               | —                                                                                      |
| M14 | Chính sách           | [Mở](prototype/chinh-sach.html)          | [JPG](anh/chinh-sach-1440.jpg)          | [JPG](anh/chinh-sach-390.jpg)          | —                                                                                      |
| M15 | Trang trạng thái     | [Mở](prototype/trang-thai.html)          | [JPG](anh/trang-thai-1440.jpg)          | [JPG](anh/trang-thai-390.jpg)          | —                                                                                      |
| M16 | Bảng thành phần      | [Mở](prototype/components.html)          | [JPG](anh/components-1440.jpg)          | [JPG](anh/components-390.jpg)          | —                                                                                      |

Sáu trạng thái khối vé của M02 ở 1440: mặc định (đang mở), [soon](anh/su-kien-chi-tiet-soon-1440.jpg), [soldout](anh/su-kien-chi-tiet-soldout-1440.jpg), [external](anh/su-kien-chi-tiet-external-1440.jpg), [none](anh/su-kien-chi-tiet-none-1440.jpg), [past](anh/su-kien-chi-tiet-past-1440.jpg). So sánh header với redriverco:
[1440 bản mẫu](anh/p01-t03-header-1440-ban-mau.jpg) / [1440 redriverco](anh/p01-t03-header-1440-redriverco.jpg),
[390 bản mẫu](anh/p01-t03-header-390-ban-mau.jpg) / [390 redriverco](anh/p01-t03-header-390-redriverco.jpg),
[menu mobile](anh/p01-t03-menu-mobile-390-ban-mau.jpg).

## 2. Tài liệu

- [Hành trình truy cập](luong-truy-cap.md) (P01-T01), [wireframe](wireframe.md) (P01-T02).
- [Design system](design-system.md), [design tokens](tokens/design-tokens.json), [nguồn kế thừa redriverco](nguon-ke-thua.md),
  [tài sản thiết kế](tai-san-thiet-ke.md) (P01-T03).
- [Đặc tả responsive, tương tác và trạng thái](dac-ta-responsive.md) (P01-T06).
- [Lịch sử bản duyệt](lich-su-ban-duyet.md).

## 3. Quyết định trong phiên

| Nội dung           | Kết quả                                                                                      |
| ------------------ | -------------------------------------------------------------------------------------------- |
| Kế thừa redriverco | CSS, TS, font, logo, header, footer chép nguyên văn từ commit d8fdd6e; phần riêng ở file mới |
| Nền tối            | Dùng cho mở đầu, banner sự kiện, sự kiện đã tổ chức, thư viện ảnh; phần còn lại nền sáng     |
| Logo tạm           | Logo Red River + chữ "Entertainment" bằng CSS, chờ DL-01, DL-02                              |
| Ảnh                | Mười ảnh mức A của website cũ, nén ≤ 300KB, ghi nhãn chờ quyền dùng; bỏ ảnh có mặt người     |
| Form giữ chỗ       | Tách trang M03 để duyệt; website thật đặt trong trang sự kiện (`#dat-ve`)                    |
| Tham số Liên hệ    | `need`, `topic` theo danh sách cho phép; giá trị lạ bị bỏ qua (có test)                      |

## 4. Còn chờ

| Mục           | Nội dung                                              | Ảnh hưởng tới bộ mẫu                                                 |
| ------------- | ----------------------------------------------------- | -------------------------------------------------------------------- |
| DL-01, DL-02  | Tên thương hiệu, logo riêng                           | Logo và chữ "Entertainment" là tạm                                   |
| DL-03 → DL-08 | Pháp nhân, địa điểm, hotline, email, giờ, mạng xã hội | Nhãn "Chờ xác nhận" ở header, footer, Liên hệ                        |
| DL-10 → DL-15 | Danh sách không gian, thông số, thiết bị, dịch vụ     | M05, M06 dùng mô tả mẫu và nhãn chờ                                  |
| DL-16 → DL-20 | Sự kiện, nghệ sĩ, hạng vé, thanh toán, hủy/đổi        | Sự kiện, vé, đơn là dữ liệu thử                                      |
| DL-21, DL-22  | Chính sách, đối tác                                   | M14 là khung đề mục; section đối tác ẩn                              |
| DL-23         | Quyền dùng ảnh cũ, lịch chụp mới                      | Ảnh tạm; danh sách chụp ở [tai-san-thiet-ke.md](tai-san-thiet-ke.md) |
| DL-26         | Người hiệu đính tiếng Anh                             | Bản EN của mẫu chưa hiệu đính                                        |
| DL-27         | Đầu mối duyệt                                         | Chưa có người duyệt của công ty                                      |

## 5. Kiểm tra mới nhất (19/12/2026, sau review)

| Kiểm tra                     | Kết quả                                                                                                                                                                      |
| ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `npm run check:design`       | ĐẠT: 18 HTML, mọi liên kết nội bộ có thật, 60 token, 34 cặp tương phản                                                                                                       |
| `npm run test:design`        | 25/25 test đạt (kiểm tra thiết kế, ghép trang, đếm ngược, số vé và tổng tiền, điền sẵn Liên hệ)                                                                              |
| `npm run check:ts:prototype` | Không lỗi kiểu                                                                                                                                                               |
| Tràn ngang, H1, `lang`       | 320/320 đạt: 16 màn hình × VI/EN × 360–1920 và mọi trạng thái ở 360, 1440 ([JSON](anh/kiem-tra-tran-ngang.json))                                                             |
| Bàn phím                     | Mega menu, menu mobile, nút −/+, tóm tắt lỗi, lightbox, bản đồ: đạt ([đặc tả, mục 3](dac-ta-responsive.md))                                                                  |
| Form và liên kết sau review  | Enter khi đang gửi/bị giới hạn không gửi; số vé lẻ bị chặn và báo lỗi; Liên hệ đủ 5 lỗi VI/EN; `?space=` đổi tên và liên kết: đạt trên Chrome                                |
| Ảnh chụp                     | 51 ảnh toàn trang bằng Chrome headless (khung nhìn cao 900px, `?motion=off`, ảnh lazy tải trước khi chụp); 1440 thu 0,6 lần, JPEG 72. Chụp lại 19/12 sau khi sửa theo review |

## 6. Giới hạn

- Trang không gian (M06) là một mẫu cho bốn không gian: `?space=vip|bar|equipment` chỉ đổi tên và liên kết Liên hệ, mô tả và ảnh vẫn của Hội trường lớn (trang có ghi chú).
- Bản EN còn một số chữ ẩn tiếng Việt: alt ảnh, chú thích lightbox, nhãn điều hướng footer, chữ trong mega menu.
- Nhãn "Ảnh tạm" chưa có trên mọi trang dùng ảnh (thiếu ở M02, M03, M08, M09, M10).
- Chưa thử trên Safari/iOS và thiết bị thật; chưa thử trình đọc màn hình (NVDA, VoiceOver) — làm ở Phase 10.
- Dưới 360px header tràn 10px (ngoài phạm vi).
- Lightbox giữ nhãn nút tiếng Việt khi xem EN (mã redriverco chép nguyên; Phase 5 lấy nhãn từ Dictionary).
- Ô tìm tin tức trong mẫu luôn dẫn tới trạng thái "Tìm không thấy" và không giữ `?lang=en`.
