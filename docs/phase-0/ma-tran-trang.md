# Ma trận trang website mới

**Task:** P00-T02. **Lập ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Nguồn:** [kế hoạch website](../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 2–3; [kiểm kê](kiem-ke-website-cu.md).  
**Tính chất:** bản theo dõi; cột Trạng thái cập nhật ở các phase sau.

## 1. Cách đọc

- **URL** viết sau tiền tố ngôn ngữ; mỗi trang có hai bản `/vi/…` và `/en/…`, cùng slug.
- **Nguồn nội dung:** `RE/…` là trang website cũ (thư mục trong [dữ liệu đã lưu](du-lieu-website-cu.md));
  `RR-biên tập` là bản biên tập Việt–Anh bên redriverco (`docs\noi-dung\bien-tap-van-phong-2026-12.md` mục 9);
  “Công ty” là dữ liệu chờ công ty cung cấp; “Soạn mới” là nội dung do thiết kế mới đặt ra.
- **Ảnh:** số ảnh theo [kiểm kê](kiem-ke-website-cu.md) mục 3.2; “Chụp” là cần ảnh mới.
- **Người xác nhận:** vai trò, chưa có tên người. Người dùng (chủ dự án) duyệt bố cục và nội dung biên tập; đầu mối công ty
  xác nhận dữ kiện (số liệu, địa chỉ, giá, đối tác, quyền ảnh); người hiệu đính duyệt bản tiếng Anh.
- **Trạng thái nội dung:** Có nguồn nháp / Một phần / Chờ công ty / Soạn mới / Sinh tự động.

## 2. Trang cố định (13 trang × 2 ngôn ngữ = 26 trang)

| #   | Trang                | URL                  | Section chính (kế hoạch mục)                                                                      | Nguồn nội dung                                       | Ảnh                                     | Người xác nhận                         | Trạng thái nội dung |
| --- | -------------------- | -------------------- | ------------------------------------------------------------------------------------------------- | ---------------------------------------------------- | --------------------------------------- | -------------------------------------- | ------------------- |
| 1   | Trang chủ            | `/`                  | Mở đầu, Sự kiện sắp diễn ra, Giới thiệu ngắn, Không gian, Đã tổ chức, Đối tác, Tin, Liên hệ (3.1) | RE/trang-chu, RR-biên tập; sự kiện, đối tác: Công ty | #82/#88 hoặc Chụp; ảnh dọc mobile: Chụp | Người dùng; công ty (đối tác, số liệu) | Một phần            |
| 2   | Giới thiệu           | `/about`             | Định vị, Loại sự kiện, Năng lực, Tiêu biểu, Đối tác, Liên hệ (3.2)                                | RE/intro_gioi-thieu_introduce, RR-biên tập           | #92, #93, #95                           | Người dùng; công ty (năng lực)         | Một phần            |
| 3   | Không gian & Dịch vụ | `/spaces`            | Tổng quan, lưới không gian, dịch vụ đi kèm, liên hệ (3.3)                                         | RE/intro_dich-vu_services                            | #97, #89                                | Người dùng; công ty (dịch vụ)          | Một phần            |
| 4   | Hội trường lớn       | `/spaces/grand-hall` | Mô tả, thông số, tiện ích, ảnh, sự kiện, FAQ, liên hệ (3.3)                                       | RE/intro_dich-vu_services                            | #83, #84, #88, #89, #100, #104, #105    | Công ty (sức chứa, diện tích)          | Chờ công ty         |
| 5   | Phòng VIP            | `/spaces/vip-rooms`  | như trên                                                                                          | RE/intro_dich-vu_services (6 đặc điểm)               | Chụp                                    | Công ty (số phòng, sức chứa)           | Chờ công ty         |
| 6   | Quầy bar             | `/spaces/bar`        | như trên                                                                                          | RE/intro_dich-vu_services, RE bài quầy bar (ý)       | Chụp (#94, #103 mức B)                  | Công ty                                | Chờ công ty         |
| 7   | Thiết bị & nhạc cụ   | `/spaces/equipment`  | như trên                                                                                          | RE/intro_dich-vu_services                            | Chụp                                    | Công ty (danh mục)                     | Chờ công ty         |
| 8   | Sự kiện              | `/events`            | Tab Sắp diễn ra/Đã tổ chức, lọc, lưới (3.4)                                                       | Sinh từ trang Sự kiện                                | theo sự kiện                            | —                                      | Sinh tự động        |
| 9   | Tin tức              | `/news`              | Nổi bật, lọc, tìm, lưới (3.6)                                                                     | Sinh từ Bài viết                                     | theo bài                                | —                                      | Sinh tự động        |
| 10  | Thư viện ảnh         | `/gallery`           | Danh sách album (3.7)                                                                             | Sinh từ Album                                        | theo album                              | —                                      | Sinh tự động        |
| 11  | Liên hệ              | `/contact`           | Lời mời, thông tin, form tư vấn, địa điểm, bản đồ (3.8)                                           | RE/intro_lien-he_contact_company                     | Chụp (lối vào, sảnh)                    | Công ty (địa chỉ, hotline, email, giờ) | Chờ công ty         |
| 12  | Chính sách bảo mật   | `/privacy`           | Thu thập, mục đích, dữ liệu đặt vé, lưu trữ (3.9)                                                 | Soạn mới theo mẫu redriverco                         | —                                       | Công ty (pháp lý)                      | Soạn mới            |
| 13  | Điều khoản sử dụng   | `/terms`             | Chủ thể, phạm vi, quyền nội dung, liên kết ngoài; điều khoản đặt chỗ, hủy/đổi vé (3.9)            | Soạn mới                                             | —                                       | Công ty (pháp lý)                      | Soạn mới            |

Slug trang không gian là đề xuất; chốt cùng danh sách không gian (P00-T05).

## 3. Trang động

| Loại             | URL               | Section chính (kế hoạch mục)                                           | Nguồn ban đầu             | Số lượng khi ra mắt (đề xuất)         | Người xác nhận                | Trạng thái nội dung |
| ---------------- | ----------------- | ---------------------------------------------------------------------- | ------------------------- | ------------------------------------- | ----------------------------- | ------------------- |
| Chi tiết sự kiện | `/events/{slug}`  | Banner, thông tin nhanh, chương trình, nghệ sĩ, vé, lưu ý, album (3.4) | Công ty                   | ≥ 1 sắp diễn ra, 3–6 đã tổ chức       | Công ty (ngày, giá, nghệ sĩ)  | Chờ công ty         |
| Bài viết         | `/news/{slug}`    | Nhóm, tiêu đề, ảnh, nội dung, liên quan (3.6)                          | Không chuyển 8 bài mẫu cũ | 3 bài thật (để Trang chủ đủ khối Tin) | Người dùng; công ty (dữ kiện) | Chờ công ty         |
| Album            | `/gallery/{slug}` | Lưới ảnh, lightbox (3.7)                                               | Ảnh mức A hiện có         | 1–3 album                             | Công ty (quyền ảnh)           | Một phần            |

## 4. Trang hệ thống và chức năng (không nằm trong sitemap)

| Trang                 | URL                                        | Ghi chú                                    |
| --------------------- | ------------------------------------------ | ------------------------------------------ |
| 404                   | mọi URL không tồn tại, theo ngôn ngữ       | Liên kết về Trang chủ, Sự kiện, Liên hệ    |
| Lỗi máy chủ, bảo trì  | —                                          | Không lộ thông báo kỹ thuật                |
| Xác nhận đặt chỗ      | sau `POST /{vi\|en}/events/{slug}/booking` | Hai ngôn ngữ, cần token (kế hoạch mục 4.7) |
| Gửi tư vấn thành công | trong trang Liên hệ                        | Hai ngôn ngữ                               |
| Khu quản lý vé        | `/quan-ly-ve`                              | Chỉ tiếng Việt, cần đăng nhập Backoffice   |

## 5. Tổng hợp

- 13 trang cố định × 2 ngôn ngữ; 3 loại trang động; 5 trang hệ thống/chức năng.
- 4/13 trang cố định có nguồn nháp một phần; 5 trang chờ công ty; 3 trang sinh tự động; 2 trang soạn mới. Không trang nào
  có nguồn tiếng Anh trên website cũ.
- Trang chặn ra mắt nếu thiếu dữ liệu công ty: Hội trường lớn (sức chứa), Liên hệ (địa chỉ, hotline, email), Chính sách
  bảo mật và Điều khoản (pháp lý). Các trang còn lại dựng được với section tự ẩn khi trống.
