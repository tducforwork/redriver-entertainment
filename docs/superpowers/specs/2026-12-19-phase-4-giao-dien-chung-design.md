# Thiết kế Phase 4 — Giao diện chung và trang mẫu Sự kiện

**Ngày:** 19/12/2026. **Trạng thái:** người dùng duyệt 19/12/2026. **Task:** P04-T01 đến P04-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 2 và 3.4,
[kế hoạch Phase 4](../../../KE-HOACH-TRIEN-KHAI.md#phase-4), [bộ mẫu Phase 1](../../phase-1/README.md),
[thiết kế Phase 3](2026-12-19-phase-3-mo-hinh-noi-dung-design.md), website redriverco (commit `d8fdd6e`).

## 1. Mục đích

Khách mở được website hai ngôn ngữ, giao diện cùng nhà với redriverco, và xem một trang sự kiện đầy đủ do nhân viên nhập
trong Backoffice. Phase 5–8 dựng tiếp trên layout và thành phần này.

**Không làm:** nội dung các trang khác (Phase 5, 6), form Liên hệ (Phase 7), hạng vé và đặt chỗ (Phase 8), SEO đầy đủ,
sitemap, chuyển hướng URL cũ, nội dung thật (Phase 9).

**Phải tránh:** header lệch redriverco; bản nháp lộ ra ngoài; ghi chú duyệt hoặc nhãn “Chờ xác nhận” của bộ mẫu xuất hiện
trên web thật; số điện thoại, địa chỉ, giá, nghệ sĩ tự đặt ra.

## 2. Cách làm đã xét

| Cách                                                                      | Được                            | Mất                                                |
| ------------------------------------------------------------------------- | ------------------------------- | -------------------------------------------------- |
| A. Chép CSS/TS từ bộ mẫu Phase 1, viết Razor theo khung layout redriverco | Đúng bản đã duyệt, header giống | Phải viết lại HTML mẫu thành Razor                 |
| B. Chép nguyên view của redriverco rồi sửa                                | Header, footer nhanh            | View gắn với loại trang tập đoàn, không có sự kiện |
| C. Viết giao diện mới                                                     | Gọn nhất                        | Trái kế hoạch, phải duyệt lại                      |

**Đã chọn cách A** (người dùng, 19/12/2026).

## 3. Mã giao diện

- Chép `docs/phase-1/prototype/src` (CSS, TS, font, logo) vào `src/RedRiver.Entertainment.Web/Frontend`, giữ cách ghi nguồn
  của [nguồn kế thừa](../../phase-1/nguon-ke-thua.md). Bỏ `prototype.ts`, `booking.ts` (Phase 8), `contact-prefill.ts`
  (Phase 7) và kiểu dáng ghi chú duyệt. `scripts/build-assets.mjs` đã có sẵn, gộp ra `wwwroot/assets`.
- Razor: một layout chung (đầu trang, header, menu mobile, footer, nút hotline) và một view cho mỗi loại trang. Phase 3 chưa
  tạo template nào, nên Phase 4 thêm template cho các loại trang, lưu trong uSync; node mẫu đã có được gắn template.
- Quy tắc hiển thị (trạng thái vé, đã qua, đếm ngược, section nào hiện) nằm ở `RedRiver.Entertainment.Core`, có unit test,
  nhận thời điểm hiện tại làm tham số. Giờ sự kiện hiểu là Asia/Bangkok.
- Chữ giao diện lấy từ Dictionary, kể cả nhãn lightbox, đếm ngược, `aria-label`; nhãn còn thiếu thì thêm vào uSync.

## 4. Layout dùng chung (P04-T01)

- **Header:** như redriverco trên desktop, mobile, bàn phím (mục 2.3). Menu đọc từ trang con đã xuất bản của Trang chủ;
  bảng “Không gian & Dịch vụ” đọc danh sách trang không gian và ảnh ô từ CMS, không ghi cứng.
- **VI / EN:** mở đúng trang đang xem ở ngôn ngữ kia; chưa có bản đó thì về trang chủ ngôn ngữ kia.
- **Footer:** bốn nhóm theo mục 2.4, lấy từ Cấu hình website. Trường trống (hotline, email, địa chỉ, mạng xã hội, liên kết
  tập đoàn) thì ẩn cả dòng và nút.
- **Banner trang con, breadcrumb:** theo bộ mẫu; thiếu ảnh thì nền tối.
- **Đầu trang:** tiêu đề, mô tả, chặn lập chỉ mục từ `compSeo`; phần còn lại của SEO ở Phase 9.
- **404:** trang theo bộ mẫu trạng thái, trả đúng mã 404, ngôn ngữ theo tiền tố `/vi` hoặc `/en`.
- **Trang chưa tới phase** (Trang chủ, Giới thiệu, Không gian, Tin tức, Thư viện, Liên hệ, Chính sách, danh sách sự kiện):
  chỉ có banner và tiêu đề để bấm menu không lỗi.

## 5. Thành phần dùng lại (P04-T02)

Thẻ sự kiện, nhãn trạng thái vé, đồng hồ đếm ngược, thẻ tin, lưới ảnh, lightbox, khối nền tối. Thành phần chưa trang nào
dùng đủ được xem ở một trang thử `/_thanh-phan` dữ liệu mẫu, chỉ mở được ở Development (môi trường khác trả 404).

## 6. Trang Chi tiết sự kiện (P04-T03, T04)

| Thứ tự | Phần                                                      | Ẩn hoặc thay thế khi                                       |
| ------ | --------------------------------------------------------- | ---------------------------------------------------------- |
| 1      | Banner tối: ảnh, tên, ngày giờ, địa điểm, nhãn, đếm ngược | Không có ảnh banner thì dùng poster; thiếu cả hai: nền tối |
| 2      | Thông tin nhanh: mở cửa, bắt đầu, địa điểm, độ tuổi       | Dòng trống không hiện                                      |
| 3      | Chương trình, nghệ sĩ/khách mời                           | Không có thì ẩn; nghệ sĩ thiếu ảnh dùng khung trống        |
| 4      | Khối vé                                                   | Theo bảng dưới                                             |
| 5      | Lưu ý, quy định, câu hỏi thường gặp                       | Không có thì ẩn                                            |
| 6      | Album ảnh, video                                          | Chỉ khi đã diễn ra và album có nội dung đã xuất bản        |
| 7      | Sự kiện khác sắp diễn ra (tối đa 3, gần nhất trước)       | Không có thì ẩn                                            |

Địa điểm là trang không gian thì có liên kết; là Địa điểm thì hiện tên và địa chỉ.

| Tình huống           | Nhãn                             | Khối vé                                                          |
| -------------------- | -------------------------------- | ---------------------------------------------------------------- |
| Đã qua giờ kết thúc  | Đã diễn ra                       | Thông báo đã kết thúc, không có nút mua                          |
| Không bán vé         | Không bán vé                     | Theo trường “Khi không bán vé”: ẩn / Vào cửa tự do / nút Liên hệ |
| Đặt chỗ trên website | Sắp mở bán                       | Tạm: nút Liên hệ, chờ Phase 8                                    |
| Liên kết ngoài       | Đang mở bán tại đơn vị phân phối | Nút mua vé mở tab mới, ghi chú bán bởi đơn vị khác               |

- Đếm ngược chỉ hiện khi bật trong CMS và chưa tới giờ bắt đầu; tới giờ thì tự ẩn trên trang đang mở.
- Nút Liên hệ mở trang Liên hệ kèm `need` (`ticket-support`) và `topic` là đường dẫn của sự kiện, theo quy ước Phase 1; Phase 7 đọc hai tham số này.
- Liên kết nhập tay (vé ngoài, video, bản đồ, mạng xã hội) chỉ xuất ra khi là `http(s)`.

## 7. Kiểm tra (P04-T05, T06)

- Unit test cho quy tắc ở mục 3 và 6, gồm các mốc đúng giờ bắt đầu, đúng giờ kết thúc.
- Trên máy local: sửa và xuất bản trong Backoffice thì trang hai ngôn ngữ đổi theo; bản nháp không lộ; xem trước bản nháp
  trong Backoffice chạy được.
- Sự kiện mẫu ghi rõ “MẪU”, thử đủ bốn dòng của bảng vé và một sự kiện thiếu gần hết dữ liệu.
- Không tràn ngang ở 360–1920; bàn phím cho menu, menu mobile, lightbox; ảnh so header với redriverco.
- `build.ps1` và CI đạt.

## 8. Để người làm tự quyết

Cách gắn template cho node mẫu cũ, cách bắt 404, cách chia partial và lớp dựng dữ liệu cho view.
