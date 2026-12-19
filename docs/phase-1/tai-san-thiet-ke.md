# Tài sản thiết kế — P01-T03

**Trạng thái:** Hoàn thành kỹ thuật — chờ logo, quyền dùng ảnh và lịch chụp (DL-01, DL-02, DL-23).

## 1. Logo

| Tài sản           | Nguồn                                          | Tình trạng                                                  |
| ----------------- | ---------------------------------------------- | ----------------------------------------------------------- |
| Logo Red River    | Hai PNG của redriverco (`brand/`), chép nguyên | Dùng tạm; logo tập đoàn, đã được dùng trên website tập đoàn |
| Chữ Entertainment | Dựng bằng CSS, font Saira Semi Condensed       | Tạm, chờ tên chính thức (DL-01) và logo riêng (DL-02)       |

Khi có logo riêng: thay file trong `prototype/assets/brand/`, bỏ `.logo__sub` trong `partials/header.html`,
`partials/footer.html`, chụp lại header 360/390/1440 và footer.

## 2. Font

Ba họ font của redriverco, giấy phép SIL Open Font License 1.1 (file `*-OFL.txt` đi kèm trong `prototype/assets/fonts/`),
tự host, không gọi Google Fonts. Đủ dấu tiếng Việt.

| Font                 | Dùng cho                      |
| -------------------- | ----------------------------- |
| Cormorant Garamond   | Tên thương hiệu ở mở đầu      |
| Saira Semi Condensed | Tiêu đề, menu, nhãn, logo phụ |
| Plus Jakarta Sans    | Chữ thân, form                |

SHA256 (khớp bản redriverco commit d8fdd6e):

| File                                              | SHA256                                                             |
| ------------------------------------------------- | ------------------------------------------------------------------ |
| `brand/redriver-logo-horizontal.png`              | `f940caa263a6c5624b199aca6ec9bdd03ee65f37eaa3a63dfa520188a3281388` |
| `brand/redriver-logo-stacked.png`                 | `f0bddadea0dd3cd6853e4b8c83a30fbb02045c1247a091321898dd10d1899b2a` |
| `fonts/cormorantgaramond-italic-latin-ext.woff2`  | `cd5bf126b2c84ab41b254a6a9a1ffb5c326a0f9f82c22fb4704daa31c9aaa415` |
| `fonts/cormorantgaramond-italic-latin.woff2`      | `6f2f5c3b1abc3d0bb035a927f66a90ca873f94fc31c4966c8d024142c2036e55` |
| `fonts/cormorantgaramond-italic-vietnamese.woff2` | `b8ecb4ae898cd9ccae2f2d18fd364f6593bb67776060f9b5d833cec65d34d112` |
| `fonts/cormorantgaramond-latin-ext.woff2`         | `cfa9a397d86f66c5c51775a2500a712d5f632a04f0c5eca6930dfaf612d4566d` |
| `fonts/cormorantgaramond-latin.woff2`             | `d80df8ff5aecd299a61549f9e29ab1ed0b9b05f4ea71d50fe978e07d5240b235` |
| `fonts/cormorantgaramond-vietnamese.woff2`        | `6252e819a7665ae512c2d046308a9016ada63c06d0d8f96984c4b29f6c9e1bd2` |
| `fonts/plusjakartasans-italic.ttf`                | `9529eb888668b6a3c6dd75b6341a2fc5263fb6c9e788822e6117c29dd9e8b115` |
| `fonts/plusjakartasans.ttf`                       | `89b3fb38aa0d275d7a731d0d817a4f1622b316b4d7fbdedcf02ee9099ff68bc8` |
| `fonts/sairasemicondensed-semibold.ttf`           | `f7a32aded607fb364a940ca08b4dbe514346b4fbfa6bb1777c71edf6d7f0fe56` |

## 3. Ảnh

Mười ảnh tạm mức A (không nhận rõ mặt người, không đọc được tên người) từ dữ liệu website cũ; nguồn từng file, kích thước, cách nén ở
[nguon-ke-thua.md, mục Ảnh tạm](nguon-ke-thua.md#ảnh-tạm). **Chưa có quyền dùng chính thức (DL-23)**: trang mẫu ghi "Ảnh
tạm, chờ quyền dùng". Không dùng ảnh có mặt người khi chưa có đồng ý.

Phần chữ tên người trên màn LED của năm ảnh (`hoi-truong-den-chum`, `hoi-truong-tiec`, `hoi-truong-2`, `san-khau-2`, `san-khau-bieu-dien`) đã làm mờ và thay ngày 19/12/2026 (người dùng đồng ý).

Ô thiếu ảnh hiện khung xám có logo mờ và dòng "Cần ảnh: …, tỷ lệ" để người duyệt biết cần chụp gì.

## 4. Danh sách ảnh cần chụp (đề xuất cho DL-23)

| Ưu tiên | Ảnh                                       | Khung, tỷ lệ                | Dùng ở                           |
| ------- | ----------------------------------------- | --------------------------- | -------------------------------- |
| 1       | Hội trường lớn, toàn cảnh có sân khấu     | Ngang 3:2, bản rộng 16:9    | Trang chủ, M05, M06, banner      |
| 1       | Phòng VIP (mỗi kiểu phòng)                | Ngang 3:2                   | M05, M06                         |
| 1       | Quầy bar                                  | Ngang 3:2                   | M05, M06 (hiện là ô "Cần ảnh")   |
| 2       | Thiết bị: bàn trộn, đèn, màn LED, nhạc cụ | Ngang 3:2, vài ảnh chi tiết | M06 Thiết bị                     |
| 2       | Sảnh, lối vào, bãi xe                     | Ngang 3:2                   | M06, Liên hệ                     |
| 2       | Sân khấu khi diễn (khán giả quay lưng)    | Ngang 16:9                  | Mở đầu Trang chủ, banner sự kiện |
| 3       | Bàn tiệc, trang trí theo chủ đề           | Ngang 3:2, dọc 4:5          | Giới thiệu, album                |
| 3       | Đội ngũ kỹ thuật làm việc (có đồng ý)     | Ngang 3:2                   | Giới thiệu                       |

Yêu cầu: cạnh dài ≥ 2400px, có văn bản thay thế và chú thích; ảnh có người cần đồng ý của người trong ảnh. Điểm lấy nét
đặt ở chủ thể chính để cắt được nhiều tỷ lệ ([dac-ta-responsive.md](dac-ta-responsive.md), mục 3).
