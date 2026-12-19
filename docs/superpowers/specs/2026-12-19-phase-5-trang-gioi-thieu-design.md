# Thiết kế Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ

**Ngày:** 19/12/2026. **Trạng thái:** chờ người dùng duyệt bản viết (thiết kế tóm tắt đã duyệt trong chat). **Task:**
P05-T01 đến P05-T05.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 3.1–3.3,
[kế hoạch Phase 5](../../../KE-HOACH-TRIEN-KHAI.md#phase-5), [bộ mẫu Phase 1](../../phase-1/README.md),
[thiết kế Phase 4](2026-12-19-phase-4-giao-dien-chung-design.md).

## 1. Mục đích

Khách vào Trang chủ thấy đây là nơi tổ chức sự kiện và biểu diễn, rồi đi tiếp tới show sắp diễn, không gian cho thuê và
liên hệ. Nhân viên đổi nội dung các trang này trong Backoffice, không cần sửa mã.

**Không làm:** danh sách Sự kiện, Tin tức, bài viết, Thư viện, album (Phase 6); form Liên hệ (Phase 7); đặt chỗ (Phase 8);
nội dung thật và SEO đầy đủ (Phase 9).

**Phải tránh:** toàn văn bài viết hoặc đếm ngược đã qua trên Trang chủ; section rỗng còn tiêu đề; con số, sức chứa, thiết
bị, đối tác tự đặt ra; ghi chú duyệt của bộ mẫu lên web thật; bản nháp bị lộ.

## 2. Cách làm đã xét

| Cách                                                  | Được                          | Mất                             |
| ----------------------------------------------------- | ----------------------------- | ------------------------------- |
| A. Chuyển bộ mẫu Phase 1 sang Razor, quy tắc ở `Core` | Đúng bản đã duyệt, test được  | Phải viết HTML mẫu thành Razor  |
| B. Lấy view website tập đoàn sửa lại                  | Nhanh ở Trang chủ, Giới thiệu | Lệch bản đã duyệt, khác mô hình |
| C. Thiết kế mới                                       | Tự do hơn                     | Trái kế hoạch, phải duyệt lại   |

**Đã chọn cách A** (người dùng duyệt 19/12/2026), cùng cách của Phase 4.

## 3. Quy tắc chung

- Mỗi trang một view và một lớp dựng dữ liệu ở `Web/Site`, như `EventPageView`. Quy tắc chọn và ẩn hiện nằm ở `Core`, có
  unit test, nhận thời điểm hiện tại làm tham số.
- Section không có dữ liệu thì ẩn cả tiêu đề. Liên kết tới trang chưa xuất bản thì bỏ mục đó.
- Ảnh thiếu dùng khung trống hoặc nền tối, không chèn ảnh giả.
- Chữ giao diện (tiêu đề section, nút) lấy từ Dictionary; thiếu thì thêm vào uSync.
- Đối tác chỉ hiện khi đã xuất bản, được phép công bố và có logo.
- Con số, thông số hiện khi có đủ tên và giá trị (CMS đã bắt buộc nguồn và ngày rà soát).
- Không thêm loại trang hoặc trường CMS mới. Nếu thiếu trường, ghi thành thay đổi và hỏi.

## 4. Trang chủ (P05-T01)

| Thứ tự | Section              | Dữ liệu                                                             | Ẩn hoặc thay thế khi         |
| ------ | -------------------- | ------------------------------------------------------------------- | ---------------------------- |
| 1      | Mở đầu               | Tên thương hiệu, dòng phụ, ảnh hoặc video, sự kiện nổi bật, lối tắt | Xem dưới                     |
| 2      | Sự kiện sắp diễn ra  | 3 sự kiện chưa kết thúc, gần nhất trước                             | Không có                     |
| 3      | Giới thiệu ngắn      | Đoạn, ảnh, con số; liên kết sang Giới thiệu                         | Trống cả đoạn, ảnh và con số |
| 4      | Không gian & Dịch vụ | Mọi trang không gian: tên, mô tả một câu, ảnh ô                     | Chưa có trang không gian     |
| 5      | Sự kiện đã tổ chức   | Bài viết, album nhân viên chọn (tối đa 3): 1 ô lớn, 2 ô nhỏ         | Chưa chọn                    |
| 6      | Đối tác              | Danh sách chọn                                                      | Không còn đối tác hợp lệ     |
| 7      | Tin tức mới          | 3 bài chọn tay, trống thì 3 bài mới nhất; ảnh, ngày, mô tả ngắn     | Chưa có bài                  |
| 8      | Liên hệ              | Khối liên hệ cuối trang                                             | Chưa có trang Liên hệ        |

**Mở đầu:**

- Tên thương hiệu trống thì lấy tên trong Cấu hình website.
- Sự kiện nổi bật: sự kiện được đánh dấu nổi bật, chưa kết thúc, gần nhất. Hiện tên, ngày giờ, địa điểm, nút xem. Đếm
  ngược chỉ khi sự kiện bật đếm ngược và chưa bắt đầu. Không có sự kiện nổi bật thì chỉ còn nút đến danh sách sự kiện.
- Ảnh dọc dùng cho màn hình hẹp. Video không tiếng, lặp lại, chỉ tải khi khách không bật giảm chuyển động; ảnh ngang là
  ảnh chờ.
- Lối tắt: liên kết tới các trang không gian.

## 5. Giới thiệu (P05-T02)

Theo mục 3.2: banner, định vị, loại sự kiện phục vụ, năng lực kèm con số, sự kiện tiêu biểu (bài viết/album đã chọn, tối
đa 6), đối tác, liên hệ cuối trang. Loại sự kiện hiện tên hiển thị theo ngôn ngữ.

## 6. Không gian & Dịch vụ (P05-T03, T04)

**Tổng quan:** banner, đoạn dẫn, lưới ô các trang không gian, dịch vụ đi kèm (thẻ có ảnh, tên, mô tả), liên hệ. Bảng menu
rộng của header đã đọc danh sách từ CMS ở Phase 4; Phase 5 chỉ kiểm lại.

**Trang không gian** (một mẫu cho cả bốn):

| Thứ tự | Phần                                  | Ẩn khi                |
| ------ | ------------------------------------- | --------------------- |
| 1      | Banner                                | Luôn hiện             |
| 2      | Mô tả, loại sự kiện phù hợp           | Trống cả hai          |
| 3      | Thông số                              | Không có              |
| 4      | Tiện ích (tên, mô tả, dấu đánh chung) | Không có              |
| 5      | Ảnh và video, mở lớn được             | Không có              |
| 6      | Đã tổ chức tại đây                    | Không có              |
| 7      | Câu hỏi thường gặp                    | Không có              |
| 8      | Nút liên hệ đặt không gian            | Chưa có trang Liên hệ |

“Đã tổ chức tại đây” tự lấy sự kiện đã kết thúc có địa điểm là trang không gian này, mới nhất trước, tối đa 3.

## 7. Liên hệ cuối trang

- Tiêu đề trống thì dùng chữ nút liên hệ trong Dictionary; nút dùng nhãn trong CMS, trống thì lấy Dictionary.
- Liên kết mang `need` theo ô “Nhu cầu” (mã theo quy ước Phase 1: `hall`, `vip`, `full-service`, `artist`,
  `ticket-support`, `general`); trống thì `general`.
- `topic`: ô chủ đề trong CMS nếu nhập đúng dạng đường dẫn; trên trang không gian để trống thì lấy đường dẫn của trang,
  để trang Liên hệ (Phase 7) điền tên không gian.

## 8. Lỗi nhỏ từ Phase 4 sửa kèm

Theo [biên bản Phase 4](../../phase-4/bien-ban-kiem-tra.md) mục 5: số 3 (ngôn ngữ của thẻ sự kiện), 4 (dấu “·” thừa), 11
(hộp xem ảnh chưa có tên cho trình đọc màn hình). Các lỗi còn lại giữ nguyên.

## 9. Dữ liệu mẫu và kiểm tra (P05-T05)

- Script dựng dữ liệu mẫu thêm nội dung ghi rõ “MẪU”: một không gian đủ mọi phần, các không gian khác gần trống, bài
  viết, album, sự kiện đã qua tại không gian. Trên database đang có, script chỉ điền trường còn trống, không ghi đè.
- Unit test: chọn sự kiện nổi bật, sự kiện đã qua theo không gian, mã nhu cầu và chủ đề, gồm các mốc đúng giờ.
- Trên máy local: xuất bản đổi cả hai ngôn ngữ, bản nháp không lộ, thiếu dữ liệu không vỡ; 360–1920 không tràn ngang; bàn
  phím cho lưới ô và hộp xem ảnh; ảnh bằng chứng ở `docs/phase-5`.
- `build.ps1`, `verify-development.ps1` (thêm các trang mới) và CI đạt.

**Trạng thái cuối phase dự kiến:** Hoàn thành kỹ thuật — chờ nội dung, vì địa điểm, sức chứa, thiết bị, dịch vụ và giờ
tiếp nhận (DL-04, 07, 11–15) chưa được công ty giao.

## 10. Để người làm tự quyết

Cách chia partial và lớp dựng dữ liệu, tên khóa Dictionary mới, chi tiết CSS bám bộ mẫu.
