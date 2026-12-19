# Hành trình truy cập — P01-T01

**Nguồn:** [Kế hoạch website](../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md), mục 2, 3 và 4.9; khuôn
`docs/phase-1/luong-truy-cap.md` của redriverco (commit d8fdd6e).
**Trạng thái:** Hoàn thành kỹ thuật — chờ duyệt. Mỗi bước ghi mã màn hình `Mxx` trong [bộ mẫu](prototype/index.html).
Đường dẫn ghi theo `/vi`; bản tiếng Anh dùng cùng cấu trúc với `/en`. Đường dẫn chốt ở Phase 2.

## 1. Quy ước chung cho mọi luồng

- Trang nào cũng có header (menu, `VI / EN`, nút Liên hệ), breadcrumb ở trang bên trong và footer. Người đọc vào thẳng từ
  công cụ tìm kiếm, mạng xã hội hay URL cũ đã chuyển hướng vẫn đi tiếp được từ chính trang đó.
- Đổi ngôn ngữ mở đúng nội dung tương ứng, giữ tab, bộ lọc, trang phân trang và anchor.
- Điểm chuyển đổi chỉ gồm form giữ chỗ (đặt vé bản khung) và form tư vấn. Không thanh toán trực tuyến, không tài khoản khách.
- Liên kết tới nội dung chưa xuất bản thì không hiển thị (không để nút dẫn đến 404).
- URL cũ (website cũ chỉ có tiếng Việt) chuyển 301: `/intro/gioi-thieu.introduce` → `/vi/about`,
  `/intro/dich-vu.services` → `/vi/spaces`, `/intro/tin-tuc.news` → `/vi/news`, `/intro/dat-ve.ticket` → `/vi/events`,
  `/intro/lien-he.contact_company` → `/vi/contact`. Danh sách đầy đủ ở Phase 0.

### Tham số mang ngữ cảnh sang trang Liên hệ

Tên tham số là đề xuất thiết kế, chốt ở Phase 7. Máy chủ chỉ nhận giá trị trong danh sách cho phép; giá trị lạ bị bỏ qua,
form mở ở trạng thái chưa chọn. Khách luôn đổi được lựa chọn. Bản mẫu đã làm đúng quy tắc này (`contact-prefill.ts`, có
test).

| Tham số | Giá trị hợp lệ                                                             | Tác dụng                        |
| ------- | -------------------------------------------------------------------------- | ------------------------------- |
| `need`  | `hall`, `vip`, `full-service`, `artist`, `ticket-support`, `general`       | Chọn sẵn "Nhu cầu"              |
| `topic` | Khóa nội dung của không gian hoặc sự kiện (chữ thường, số, gạch nối; ≤ 80) | Điền sẵn "Chủ đề" bằng tên thật |

Ví dụ: Hội trường lớn → `?need=hall&topic=hoi-truong-lon`; sự kiện hết vé → `?need=ticket-support&topic=dem-nhac-mau`.

Form giữ chỗ không dùng tham số: nằm trong trang sự kiện, mở bằng nút "Đặt vé" (anchor `#dat-ve`). Bản mẫu tách form sang
M03 để duyệt riêng.

## 2. Bản đồ tổng thể

```mermaid
flowchart LR
  H[M01 Trang chủ] --> E[M08 Sự kiện]
  H --> ED[M02 Chi tiết sự kiện]
  E --> ED
  ED -- Đặt vé --> F[M03 Form giữ chỗ]
  F --> OK[M04 Xác nhận đơn]
  ED -- Hết vé --> C[M07 Liên hệ]
  ED -- Đã diễn ra --> AL[M13 Album]
  H --> S[M05 Không gian & Dịch vụ] --> SD[M06 Trang không gian]
  SD -- Liên hệ đặt không gian --> C
  H --> A[M09 Giới thiệu] --> C
  H --> N[M10 Tin tức] --> NA[M11 Bài viết]
  NA --> SD
  NA --> ED
  H --> G[M12 Thư viện ảnh] --> AL
  AL --> ED
  H --> C
  C --> CS[Đã nhận yêu cầu]
```

## 3. Luồng 1: Trang chủ → sự kiện → đặt chỗ → xác nhận

**Người đọc:** khách xem biểu diễn. **Cần:** biết show sắp tới, giá vé, giữ chỗ nhanh.

**Điểm vào:** Trang chủ; trang sự kiện từ tìm kiếm, mạng xã hội; `/intro/dat-ve.ticket` → danh sách sự kiện.

| Bước | Màn hình           | Người đọc thấy và làm                                                       | Lối tiếp theo                                                            | Khi thiếu dữ liệu hoặc lỗi                                                                                                    |
| ---- | ------------------ | --------------------------------------------------------------------------- | ------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------- |
| 1    | M01 — mở đầu       | Nền tối, sự kiện nổi bật: tên, ngày, đếm ngược                              | [Xem sự kiện và đặt vé] → M02; thẻ sắp diễn ra → M02; <Xem tất cả> → M08 | Không có sự kiện tương lai (`no-events`): ẩn khối nổi bật và section sắp diễn ra, hiện nút M08                                |
| 2    | M08 — danh sách    | Tab Sắp diễn ra, lọc loại, thẻ có ngày, nhãn vé                             | Thẻ → M02                                                                | Rỗng (`empty`): thông báo, [Sự kiện đã tổ chức], [Liên hệ]                                                                    |
| 3    | M02 — chi tiết     | Banner, thông tin nhanh, chương trình, khối vé theo trạng thái              | [Đặt vé] → form `#dat-ve` (M03)                                          | `soon` nút tắt; `soldout` → M07 `need=ticket-support`; `external` mở tab mới; `none`, `past` không có khối vé                 |
| 4    | M03 — form giữ chỗ | Chọn hạng, số lượng; tổng tạm tính cập nhật ngay; họ tên, điện thoại, email | [Gửi đặt chỗ]                                                            | Lỗi trường: tóm tắt lỗi nhận focus, liên kết tới từng trường; quá 10 vé; hạng vừa hết vé; lưu lỗi giữ nội dung; gửi quá nhanh |
| 5    | M04 — xác nhận     | Mã đơn `RRE-XXXXXX`, chi tiết, tổng, hướng dẫn thanh toán                   | <Về trang sự kiện>                                                       | Liên kết sai/hết hạn (`invalid`): thông báo chung, không lộ đơn, → M07 `need=ticket-support`                                  |

**Kết thúc:** khách có mã đơn và email xác nhận; nhân viên xử lý tiếp trong trang quản lý (Phase 8).

## 4. Luồng 2: Không gian → liên hệ đặt không gian

**Người đọc:** doanh nghiệp, gia đình thuê hội trường hoặc tổ chức trọn gói. **Cần:** sức chứa, thiết bị, ảnh thật, liên
hệ.

**Điểm vào:** Trang chủ (lưới không gian); mega menu "Không gian & Dịch vụ"; footer; `/intro/dich-vu.services` → M05;
trang không gian từ tìm kiếm.

| Bước | Màn hình         | Người đọc thấy và làm                                   | Lối tiếp theo                                       | Khi thiếu dữ liệu hoặc lỗi                                                               |
| ---- | ---------------- | ------------------------------------------------------- | --------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| 1    | M05 — tổng quan  | Bốn không gian, dịch vụ đi kèm                          | Ô → M06; [Liên hệ tư vấn] → M07 `need=full-service` | Không gian thiếu ảnh: khung ghi "Cần ảnh", tên và liên kết giữ nguyên                    |
| 2    | M06 — không gian | Mô tả, thông số, tiện ích, ảnh, sự kiện đã tổ chức, FAQ | [Liên hệ đặt không gian] → M07 `need=hall&topic=…`  | Thông số chưa xác nhận ghi "Chờ xác nhận"; thiếu cả bảng, sự kiện hay FAQ thì ẩn section |
| 3    | M07 — liên hệ    | Nhu cầu và chủ đề đã điền sẵn, đổi được                 | [Gửi yêu cầu]                                       | Tham số lạ: form mở bình thường, chưa chọn                                               |
| 4    | M07 — gửi        | Kiểm tra tại trường                                     | "Đã nhận yêu cầu của bạn" (`form-sent`)             | Lỗi (`form-errors`): tóm tắt lỗi nhận focus                                              |

## 5. Luồng 3: Tin tức

**Người đọc:** khách tìm hiểu, báo chí. **Điểm vào:** menu, Trang chủ (Tin tức mới), `/intro/tin-tuc.news` → M10, bài
viết từ tìm kiếm.

| Bước | Màn hình        | Người đọc thấy và làm                                 | Lối tiếp theo                                 | Khi thiếu dữ liệu hoặc lỗi                                                  |
| ---- | --------------- | ----------------------------------------------------- | --------------------------------------------- | --------------------------------------------------------------------------- |
| 1    | M10 — danh sách | Bài nổi bật, lọc nhóm, tìm kiếm, lưới 9 bài           | Thẻ → M11                                     | Không có kết quả (`no-results`): thông báo, <Xóa bộ lọc>                    |
| 2    | M11 — bài viết  | Nhóm, tiêu đề, ngày, mục lục, nội dung, sao chép link | Liên quan → M06 hoặc M02; bài liên quan → M11 | Ít hơn ba tiêu đề phụ: không có mục lục (`no-toc`); thiếu ảnh bìa: bỏ khung |

## 6. Luồng 4: Thư viện ảnh

**Người đọc:** khách đã dự sự kiện, khách đang cân nhắc thuê. **Điểm vào:** menu, Trang chủ (Sự kiện đã tổ chức), M02 ở
trạng thái đã diễn ra.

| Bước | Màn hình    | Người đọc thấy và làm                                  | Lối tiếp theo                      | Khi thiếu dữ liệu hoặc lỗi                         |
| ---- | ----------- | ------------------------------------------------------ | ---------------------------------- | -------------------------------------------------- |
| 1    | M12 — album | Nền tối, ảnh bìa, tên, ngày, số ảnh, sự kiện liên quan | Album → M13                        | Chưa có album (`empty`): thông báo, [Xem sự kiện]  |
| 2    | M13 — album | Lưới ảnh, lightbox có chú thích, bàn phím, vuốt        | <Xem trang sự kiện> → M02 (`past`) | Album rỗng (`empty`): thông báo, <Về thư viện ảnh> |

## 7. Luồng 5: Liên hệ

**Người đọc:** mọi khách có nhu cầu. **Điểm vào:** nút Liên hệ trên header mọi trang; footer; cuối M01, M05, M06, M09;
`/intro/lien-he.contact_company` → M07; nút hỗ trợ đơn ở M02 (hết vé) và M04 (liên kết sai).

| Bước | Màn hình  | Người đọc thấy và làm                                                      | Lối tiếp theo                | Khi thiếu dữ liệu hoặc lỗi                                                   |
| ---- | --------- | -------------------------------------------------------------------------- | ---------------------------- | ---------------------------------------------------------------------------- |
| 1    | M07       | Thông tin liên hệ, form tư vấn, địa điểm                                   | [Gửi yêu cầu]; [Hiện bản đồ] | Hotline, email, địa chỉ chưa xác nhận: nhãn "Chờ xác nhận" (DL-04 đến DL-07) |
| 2    | M07 — gửi | Kiểm tra tại trường, nút chuyển "Đang gửi" (Phase 7; bộ mẫu chưa mô phỏng) | "Đã nhận yêu cầu của bạn"    | Lỗi trường: tóm tắt lỗi; lưu thất bại: giữ nội dung, cho gửi lại (Phase 7)   |

Trang 404 (M15) dẫn về Trang chủ, Sự kiện, Liên hệ.

## 8. Đối chiếu nút với bộ mẫu

Kiểm tra ngày 18/12/2026 bằng `node scripts/check-design.mjs` (mọi `href`, `src` nội bộ trỏ tới file có thật) và đọc HTML
từng màn hình: mọi nút nêu trong năm luồng có liên kết thật trong màn hình tương ứng.
