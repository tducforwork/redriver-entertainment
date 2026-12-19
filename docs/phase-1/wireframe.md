# Wireframe — P01-T02

**Trạng thái:** Hoàn thành kỹ thuật — chờ duyệt bố cục. Wireframe quy định thứ tự section, bố cục và hành vi; không chứa
nội dung công ty. Thứ tự section khớp mục 3 của [kế hoạch website](../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md).

**Ký hiệu** (như wireframe redriverco): `[ẢNH]` khung ảnh, `[Nút]` nút, `<liên kết>`, `(tùy chọn)` section ẩn khi rỗng.
Số trong ngoặc là số cột trên lưới desktop 12 cột. `▓` là section nền tối.

Bản bấm được của mọi màn hình: [prototype/index.html](prototype/index.html) (chọn màn hình và trạng thái). Trang dùng lại
khung header, footer, lưới, nút, banner của redriverco ([nguồn kế thừa](nguon-ke-thua.md)).

## 0. Khung dùng chung

```text
DESKTOP (>= 1200)
+------------------------------------------------------------------------------+
| Hotline              Red River Corporation ↗                        VI / EN  |  dải phụ
+------------------------------------------------------------------------------+
| LOGO | ENTERTAINMENT   GIỚI THIỆU  KHÔNG GIAN & DỊCH VỤ v  SỰ KIỆN  TIN TỨC   |
|                        THƯ VIỆN ẢNH                                [Liên hệ] |
+------------------------------------------------------------------------------+
| Trang chủ / Nhóm / Trang hiện tại                       (trang bên trong)    |
|                                   ... nội dung ...                           |
+------------------------------------------------------------------------------+
| Logo, mô tả,     | Không gian &    | Khám phá: Trang | Liên hệ: địa điểm,    |
| tên pháp lý,     | Dịch vụ (4 mục) | chủ, Giới thiệu,| hotline, email        |
| <Red River>  (3) | (3)             | Sự kiện... (3)  | (3)                   |
| © {năm}                                      Bảo mật     Điều khoản          |
+------------------------------------------------------------------------------+

MEGA MENU (Không gian & Dịch vụ)
| Tên nhóm         | Hội trường lớn, Phòng VIP,     | [ẢNH] đổi theo |
| [Nút tổng quan]  | Quầy bar, Thiết bị & nhạc cụ   | mục đang trỏ   |
phần trang phía sau bị làm tối

MOBILE (< 768)                MENU MỞ (bảng phủ, khóa cuộn nền)
+----------------------+      +----------------------+
| LOGO|ENT      [Menu] |      | LOGO          [Đóng] |
+----------------------+      +----------------------+
| nội dung             |      | Giới thiệu           |
|                      |      | Không gian & DV   [+]|
| footer: 4 khối dọc   |      | Sự kiện, Tin tức,    |
+----------------------+      | Thư viện ảnh         |
                              | [Liên hệ]   VI / EN  |
                              +----------------------+
```

- Logo tạm: logo Red River và chữ "Entertainment" bằng CSS (chờ DL-01). Dưới 480px logo thu nhỏ để header vừa 360px.
- Trang có banner (`has-hero`): header trong suốt trên ảnh, chuyển nền trắng khi cuộn — như redriverco.
- Các nhãn, liên kết giữ `?lang=` khi đổi trang; mọi chữ có bản EN.

## 1. Trang chủ — M01 [trang-chu.html](prototype/trang-chu.html)

```text
DESKTOP                                               MOBILE
1 ▓ Mở đầu: [ẢNH/VIDEO sân khấu tràn viền]            như desktop, chữ dưới ảnh
    tên thương hiệu + dòng phụ                         đếm ngược 3 ô một hàng
    Sự kiện nổi bật: tên, ngày, giờ, địa điểm
    [Đếm ngược ngày|giờ|phút] [Đặt vé] <Xem sự kiện>
    (không có sự kiện: [Xem sự kiện đã tổ chức] [Liên hệ])
  dải liên kết nhanh: 6 mục                            cuộn ngang trong dải
2 Sự kiện sắp diễn ra (tùy chọn): 3 thẻ (4|4|4)        1 cột
    <Xem tất cả sự kiện>
3 Giới thiệu ngắn: chữ (5) | [ẢNH] (7)                 ảnh trên, chữ dưới
4 Không gian & Dịch vụ: 4 ô ảnh, tên luôn hiện,        1 cột, mô tả luôn hiện
    mô tả hiện khi trỏ/focus
5 ▓ Sự kiện đã tổ chức: 1 ô lớn + 2 ô nhỏ              xếp dọc
6 Đối tác (tùy chọn): một hàng logo                    2 cột logo
7 Tin tức mới: 3 bài (ảnh, ngày, tiêu đề, mô tả)       1 cột
8 Liên hệ: [ẢNH tràn viền] lời mời + [Liên hệ tư vấn]  như desktop
```

Trạng thái: `no-events` ẩn section 2 và phần sự kiện nổi bật trong section 1.

## 2. Giới thiệu — M09 [gioi-thieu.html](prototype/gioi-thieu.html)

```text
DESKTOP                                               MOBILE
1 [ẢNH BANNER] Breadcrumb, # Giới thiệu                như desktop
2 Định vị: chữ (7) | [ẢNH dọc 4:5] (5)                 chữ trên, ảnh dưới
    <Về Red River Corporation>
3 Loại sự kiện: 4 khối (3|3|3|3), viền đỏ trên         1 cột
4 Năng lực: dải 4 số liệu (tùy chọn) + 4 tiện ích      số 2 × 2, tiện ích 1 cột
5 ▓ Sự kiện tiêu biểu: 3 thẻ  <Xem thư viện ảnh>       1 cột
6 Đối tác (tùy chọn): lưới logo                        2 cột
7 Liên hệ: [ẢNH] [Liên hệ tư vấn] [Xem không gian]     nút xếp dọc
```

Trạng thái: `no-stats` ẩn dải số liệu (chỉ hiện số đã xác nhận), `no-partners` ẩn section 6.

## 3. Không gian & Dịch vụ

### 3a. Tổng quan — M05 [khong-gian.html](prototype/khong-gian.html)

```text
DESKTOP                                               MOBILE
1 [ẢNH BANNER] Breadcrumb, # Không gian & Dịch vụ
2 Đoạn dẫn (<= 720px)
3 Lưới 4 không gian: [ẢNH 3:2], tên, mô tả,            1 cột
    <Xem không gian> (4|4|4, hàng sau 4)
4 Dịch vụ đi kèm: 4 khối (3|3|3|3)                      2 cột (768), 1 cột (< 768)
5 Liên hệ: [ẢNH] [Liên hệ tư vấn]
```

### 3b. Trang không gian — M06 [khong-gian-chi-tiet.html](prototype/khong-gian-chi-tiet.html)

```text
DESKTOP                                               MOBILE
1 [ẢNH BANNER] Breadcrumb, # Tên không gian
2 Mô tả (7) + nhãn "Phù hợp" | [Liên hệ đặt KG] (5)    nút dưới mô tả
3 Thông số (tùy chọn): bảng nhãn | giá trị              nhãn trên, giá trị dưới
    chưa xác nhận: nhãn "Chờ xác nhận"
4 Tiện ích nổi bật: danh sách có dấu, 2 cột             1 cột
5 ▓ Hình ảnh: lưới 4 cột, mở lightbox                   2 cột
6 Đã tổ chức tại đây (tùy chọn): thẻ sự kiện           1 cột
7 Câu hỏi thường gặp (tùy chọn): tiêu đề (4) | FAQ (8)  xếp dọc
8 [ẢNH] [Liên hệ đặt không gian] → Liên hệ ?need=hall&topic=<khóa>
```

Trạng thái: `no-specs`, `no-events`, `no-faq` ẩn section 3, 6, 7. Cùng một mẫu cho Hội trường lớn, Phòng VIP, Quầy bar,
Thiết bị & nhạc cụ.

## 4. Sự kiện

### 4a. Danh sách — M08 [su-kien.html](prototype/su-kien.html)

```text
DESKTOP                                               MOBILE
1 [ẢNH BANNER gọn] Breadcrumb, # Sự kiện
2 Tab: Sắp diễn ra | Đã tổ chức                        tab tràn chiều ngang
3 Lọc loại (khi có >= 2 loại): Tất cả, Concert, ...     cuộn ngang
4 Lưới thẻ 3 cột, 9 thẻ mỗi trang; thẻ: [ẢNH 3:2] +     1 cột
    ô ngày đè góc, nhãn vé, tên, giờ · địa điểm
  Phân trang: Trang 1/2  1 2  <Trang sau>
5 Không có sự kiện sắp tới: thông báo +
    [Sự kiện đã tổ chức] [Liên hệ]
```

Trạng thái: `past` (tab Đã tổ chức, thẻ xám, ngày giảm dần), `empty` (section 5). Tab và bộ lọc lưu trong URL.

### 4b. Chi tiết sự kiện — M02 [su-kien-chi-tiet.html](prototype/su-kien-chi-tiet.html)

```text
DESKTOP                                               MOBILE
1 ▓ [ẢNH poster] Breadcrumb, nhãn vé, # Tên            ảnh trên, chữ dưới
    ngày giờ · địa điểm, [Đếm ngược] (tùy chọn)
2 Thông tin nhanh: mở cửa, bắt đầu, địa điểm <KG>,     2 cột
    độ tuổi (dòng trống thì ẩn)
3 Nội dung (7)                 | Khối vé (5), dính      khối vé ngay sau
  Chương trình                 | hạng vé, giá, còn/hết   thông tin nhanh
  Nghệ sĩ: [ẢNH] tên, mô tả    | [Đặt vé] theo trạng thái
  Lưu ý, FAQ                   |
  Album (khi đã diễn ra)       |
4 Sự kiện khác: 3 thẻ                                   1 cột
```

Trạng thái khối vé (kế hoạch 3.5): `none` không có khối vé, `soon` nút tắt, mặc định đang mở, `soldout` nút liên hệ,
`external` nút mở tab mới ↗, `past` không còn khối vé và hiện album.

### 4c. Form giữ chỗ — M03 [dat-cho.html](prototype/dat-cho.html)

```text
DESKTOP                                               MOBILE
1 ▓ Banner gọn: tên sự kiện, ngày giờ
2 Form (7)                          | Tóm tắt sự kiện  form trước, tóm tắt sau
  thông báo lỗi (tóm tắt, nhận focus) | (5)
  Hạng vé: tên, giá, [−] số [+]       |
  Tổng tạm tính, số vé / tối đa 10    |
  Họ tên*, Điện thoại*, Email*, Ghi chú
  [ ] Đồng ý xử lý thông tin* <Chính sách>
  [Gửi đặt chỗ]
```

Trạng thái: `form-errors`, `form-over-max`, `form-tier-soldout`, `sending`, `save-error`, `rate-limit`. Website thật đặt
form trong trang sự kiện (mục `#dat-ve`); bản mẫu tách trang để duyệt riêng.

### 4d. Xác nhận đơn — M04 [xac-nhan-don.html](prototype/xac-nhan-don.html)

```text
DESKTOP                                               MOBILE
1 Breadcrumb, # Đã nhận đơn đặt vé
2 Lời cảm ơn (7)                    | Thanh toán (5)   xếp dọc
  Mã đơn RRE-XXXXXX (chữ lớn)       | hướng dẫn do
  Chi tiết: sự kiện, thời gian,     | công ty cấu hình
  hạng × số, tổng, trạng thái       | <Về trang sự kiện>
```

Trạng thái: `invalid` — thông báo chung, không hiện dữ liệu đơn, [Liên hệ hỗ trợ đơn] [Xem sự kiện].

## 5. Tin tức

### 5a. Danh sách — M10 [tin-tuc.html](prototype/tin-tuc.html)

```text
DESKTOP                                               MOBILE
1 Breadcrumb, # Tin tức, đoạn dẫn
2 Bài nổi bật: [ẢNH] (6) | nhãn, tiêu đề, ngày (6)     ảnh trên
3 Nhóm: Tất cả, Hoạt động, Sự kiện đã tổ chức,          cuộn ngang
    Kiến thức tổ chức sự kiện  |  [Tìm] ô tìm kiếm      ô tìm dưới
4 Lưới 3 cột, 9 bài; phân trang                        1 cột
```

Trạng thái: `filtered` (ẩn bài nổi bật, nhóm được chọn), `no-results` (thông báo + <Xóa bộ lọc>).

### 5b. Bài viết — M11 [bai-viet.html](prototype/bai-viet.html)

```text
DESKTOP (cột chữ <= 720px)                            MOBILE
1 Breadcrumb, nhóm, # Tiêu đề, mô tả, ngày
2 [ẢNH đại diện 16:9]
3 Mục lục (khi >= 3 tiêu đề phụ)
4 Nội dung: chữ, ảnh có chú thích, danh sách
5 [Sao chép liên kết]
6 Liên quan: <không gian> <sự kiện> (nếu gắn)
7 Bài liên quan: 3 thẻ                                  1 cột
```

Trạng thái: `no-toc` (bài ngắn, không có mục lục).

## 6. Thư viện ảnh

### 6a. Danh sách album — M12 [thu-vien.html](prototype/thu-vien.html)

```text
▓ DESKTOP                                             MOBILE
1 Breadcrumb, # Thư viện ảnh, đoạn dẫn
2 Lưới album 3 cột: [ẢNH bìa], tên, ngày · số ảnh,      1 cột
    sự kiện liên quan
```

Trạng thái: `empty` — "Chưa có album" + [Xem sự kiện].

### 6b. Album — M13 [album.html](prototype/album.html)

```text
▓ DESKTOP                                             MOBILE
1 Breadcrumb, # Tên album, ngày · địa điểm, <sự kiện>
2 Lưới ảnh 4 cột; bấm mở lightbox: chú thích, (n/N),     2 cột; vuốt trái/phải
    ← → bàn phím, Esc đóng, focus trả về ảnh
```

Trạng thái: `empty` — "Album chưa có ảnh" + <Về thư viện ảnh>.

## 7. Liên hệ — M07 [lien-he.html](prototype/lien-he.html)

```text
DESKTOP                                               MOBILE
1 Breadcrumb, # Liên hệ, đoạn dẫn
2 Thông tin liên hệ (4)  | Form tư vấn (8)              thông tin trên, form dưới
  hotline, email,        | Họ tên*, Tổ chức               form 1 cột
  địa điểm, giờ          | Email*, Điện thoại
                         | Nhu cầu* (6 lựa chọn), Chủ đề
                         | Ngày dự kiến, Số khách
                         | Nội dung*, [ ] Đồng ý*  [Gửi yêu cầu]
3 Địa điểm: địa chỉ, [Hiện bản đồ] — bản đồ chỉ tải khi bấm
```

`?need=` chọn sẵn nhu cầu, `?topic=` điền chủ đề (giá trị lạ bị bỏ qua). Trạng thái: `form-errors`, `form-sent`.

## 8. Chính sách và trang hệ thống

### 8a. Chính sách — M14 [chinh-sach.html](prototype/chinh-sach.html)

```text
DESKTOP (cột chữ <= 720px)
1 Breadcrumb, # Chính sách bảo mật | Điều khoản sử dụng, ngày cập nhật
2 Nội dung pháp lý (công ty cung cấp); Bảo mật có mục dữ liệu đặt vé
```

Trạng thái: `terms` (cùng mẫu cho Điều khoản sử dụng).

### 8b. Trang trạng thái — M15 [trang-thai.html](prototype/trang-thai.html)

```text
1 404: # Không tìm thấy trang, lời dẫn, [Trang chủ] [Sự kiện] [Liên hệ]
2 Trạng thái dùng chung: Đang tải (khung xám) | Rỗng | Lỗi
```

## 9. Bảng thành phần — M16 [components.html](prototype/components.html)

Thẻ sự kiện (sáng, tối, nổi bật, đã diễn ra, thiếu ảnh), ô ngày, nhãn vé, đếm ngược, thông tin nhanh, khối vé, form giữ
chỗ, tab và lọc sự kiện, trạng thái rỗng.
