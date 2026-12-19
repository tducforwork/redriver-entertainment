# Biên bản kiểm tra Phase 4

Ngày 19/12/2026 (Asia/Bangkok, UTC+07:00). Máy local, database `RedRiverEntDev`, dữ liệu mẫu ghi "MẪU".

## 1. Tự động

| Nội dung                                                           | Cách kiểm                          | Kết quả |
| ------------------------------------------------------------------ | ---------------------------------- | ------- |
| Build, format, lint Razor, test script, test .NET                  | `./build.ps1`                      | Đạt     |
| Trang công khai, 404 hai ngôn ngữ, 5 sự kiện mẫu, trang thành phần | `./scripts/verify-development.ps1` | Đạt     |

## 2. Luồng xuất bản (P04-T05)

Sửa tóm tắt sự kiện mẫu qua Management API (không thao tác bằng mắt trong Backoffice), rồi khôi phục.

| Nội dung                                                                                                  | Kết quả |
| --------------------------------------------------------------------------------------------------------- | ------- |
| Lưu nháp: `/vi`, `/en` không đổi                                                                          | Đạt     |
| Xem trước bản nháp: hiện nội dung nháp, đúng template                                                     | Đạt     |
| Xuất bản: `/vi`, `/en` đổi                                                                                | Đạt     |
| Bộ chọn VI/EN mở đúng sự kiện                                                                             | Đạt     |
| Gỡ xuất bản nghệ sĩ, bỏ poster vào thùng rác: phần đó ẩn, trang 200; khôi phục                            | Đạt     |
| Gỡ bản tiếng Anh của Giới thiệu: hai ngôn ngữ bắt buộc nên trang gỡ khỏi cả hai menu; xuất bản lại đủ hai | Đạt     |

## 3. Giao diện (P04-T06)

| Nội dung                                                                                               | Kết quả                                                                             |
| ------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------- |
| Không tràn ngang: 10 địa chỉ (sự kiện, trang thành phần, 404; VI/EN) ở 360, 390, 768, 1024, 1440, 1920 | Đạt (60/60)                                                                         |
| Bàn phím: skip link, mega menu (Enter, Esc, trả focus)                                                 | Đạt                                                                                 |
| Bàn phím: menu mobile, lightbox (Enter, Esc, trả focus)                                                | Đạt                                                                                 |
| Header so với website tập đoàn                                                                         | Đạt về bố cục, so với ảnh bản mẫu Phase 1 của redriverco, không phải site đang chạy |

Ảnh: [header mobile](anh/header-390.jpg), [menu mobile](anh/menu-mobile-390.jpg), [mega menu](anh/mega-menu-1440.jpg),
[trang con](anh/gioi-thieu-1440.jpg), [sự kiện](anh/su-kien-1440.jpg), [khối vé](anh/su-kien-ve-1440.jpg),
[sự kiện tiếng Anh](anh/su-kien-en-390.jpg), [lightbox](anh/lightbox-1440.jpg).

## 4. Chưa kiểm tra

- Điện thoại thật, trình đọc màn hình, Safari/Firefox.
- Thao tác biên tập bằng mắt trong Backoffice.
- Đồng hồ đếm ngược chạy về 0 trên trang đang mở (chỉ có test logic).
- Staging, Production (Phase 11).

## 5. Rà soát độc lập (19/12/2026)

Một lượt rà soát cả nhánh: không có lỗi nghiêm trọng hoặc quan trọng. Lỗi nhỏ để lại, chưa sửa:

1. Liên kết vé ngoài không hợp lệ thì nhãn vẫn ghi “Đang mở bán tại đơn vị phân phối”, khối vé chỉ có nút Liên hệ.
2. Tiêu đề trang lỗi 500 nếu tiêu đề SEO, tiêu đề banner và tên trang cùng trống.
3. Thẻ sự kiện lấy ngôn ngữ từ luồng xử lý, không từ trang như các phần khác.
4. Thẻ sự kiện mất địa điểm còn thừa dấu “·”.
5. Trang sự kiện không có khối vé vẫn để nội dung ở cột hẹp; thiếu hết nội dung thì còn khoảng trống.
6. Xem trước bản nháp không hiện nghệ sĩ, địa điểm chưa xuất bản.
7. Script dựng dữ liệu mẫu xuất bản lại trang mẫu đã xuất bản dù không có `--publish`.
8. `/_thanh-phan` ngoài Development trả 404 trống, không dùng trang 404 chung.
9. Dữ liệu header, menu dựng hai lần mỗi trang.
10. Script kiểm tra bỏ qua phần trang công khai nếu `/vi/` trả 404.
11. Hộp xem ảnh chưa có tên cho trình đọc màn hình (mã chép từ bộ mẫu).
