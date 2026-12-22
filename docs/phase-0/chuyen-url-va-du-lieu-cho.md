# Bảng chuyển URL và dữ liệu chờ công ty

**Task:** P00-T06. **Lập ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Nguồn:** [kiểm kê website cũ](kiem-ke-website-cu.md) mục 1, 2, 4–6; [ma trận trang](ma-tran-trang.md); danh sách 19 URL
cũ `C:\asp\redriver-entertainment-du-lieu-cu\url-cu.txt` (13 trang, 3 URL lỗi, 3 URL bị công cụ bỏ qua; xem
[dữ liệu website cũ](du-lieu-website-cu.md)).  
**Kiểm tra:** `node scripts/check-phase-0.mjs --only chuyen-url-va-du-lieu-cho.md --url-list <url-cu.txt>`.

## Bảng chuyển URL

Website cũ chỉ có tiếng Việt nên mọi 301 trỏ về `/vi/…` (kế hoạch website mục 4.9). Làm ở P09-T05. Slug trang không gian
(`grand-hall`, `vip-rooms`, `bar`, `equipment`) là đề xuất ở ma trận trang; nếu P00-T05 đổi danh sách không gian thì sửa
dòng tương ứng ở đây.

| URL cũ                                                                           | Kết quả | URL mới                | Ghi chú                                                                        |
| -------------------------------------------------------------------------------- | ------- | ---------------------- | ------------------------------------------------------------------------------ |
| `/`                                                                              | 301     | `/vi/`                 | Gốc tên miền chuyển về tiếng Việt (kế hoạch 2.2)                               |
| `/intro/gioi-thieu.introduce`                                                    | 301     | `/vi/about`            | Cố định theo kế hoạch 4.9                                                      |
| `/intro/dich-vu.services`                                                        | 301     | `/vi/spaces`           | Cố định theo kế hoạch 4.9                                                      |
| `/intro/tin-tuc.news`                                                            | 301     | `/vi/news`             | Cố định theo kế hoạch 4.9                                                      |
| `/intro/dat-ve.ticket`                                                           | 301     | `/vi/events`           | Cố định theo kế hoạch 4.9; đặt chỗ mới nằm trong trang sự kiện                 |
| `/intro/lien-he.contact_company`                                                 | 301     | `/vi/contact`          | Cố định theo kế hoạch 4.9                                                      |
| `/login`                                                                         | 410     | —                      | Website mới không có tài khoản khách (kế hoạch 2.3, 4.9)                       |
| `/page/lien-he.contact_company`                                                  | 301     | `/vi/contact`          | Trang cũ trả 500; nút “Liên hệ ngay”, “Đặt phòng” trỏ vào đây                  |
| `/page/dat-ve.ticket`                                                            | 301     | `/vi/events`           | Trang cũ trả 500; nút “Đặt vé” trỏ vào đây                                     |
| `/term-and-condition`                                                            | 301     | `/vi/terms`            | Trang cũ trả 404; liên kết “Điểu khoản sử dụng” ở chân trang cũ                |
| `/new/tin-tuc.news`                                                              | 301     | `/vi/news`             | Trang cũ trả 404 nhưng còn liên kết trong trang                                |
| `/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien`                | 301     | `/vi/spaces/bar`       | Kiểm kê: gộp ý vào trang Quầy bar                                              |
| `/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-`            | 301     | `/vi/spaces/vip-rooms` | Bài mẫu, loại; chủ đề đặt phòng riêng gần trang Phòng VIP nhất                 |
| `/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung`           | 301     | `/vi/news`             | Bài mẫu, loại mặc định; nếu công ty viết lại thành bài thật thì trỏ về bài mới |
| `/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho`            | 301     | `/vi/news`             | Như trên                                                                       |
| `/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho`                | 301     | `/vi/news`             | Bài mẫu, số liệu không kiểm chứng; loại                                        |
| `/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien`                         | 301     | `/vi/news`             | Bài kiến thức chung, loại mặc định; như trên                                   |
| `/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao` | 301     | `/vi/news`             | Bài mẫu, loại mặc định; như trên                                               |
| `/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-`            | 301     | `/vi/news`             | Kêu gọi qua form không tồn tại; loại                                           |

Không chuyển `/robots.txt`, `/sitemap.xml` (website cũ trả 404; website mới tự sinh ở P09-T04). URL có tham số không có
trong dữ liệu cũ; khi triển khai, chuyển hướng bỏ tham số rồi áp dụng bảng trên.

## Danh sách

Dữ liệu công ty cần cung cấp hoặc xác nhận. Người dùng liên hệ công ty; dự án chỉ theo dõi. “Dùng cho” ghi số dòng ở [ma
trận trang](ma-tran-trang.md) mục 2 (TR) hoặc task. Không công bố dữ liệu chưa xác nhận (kiểm kê mục 6).

| Mã    | Dữ liệu cần                                                                                                       | Dùng cho                          | Người phụ trách           | Hạn cần        | Trạng thái |
| ----- | ----------------------------------------------------------------------------------------------------------------- | --------------------------------- | ------------------------- | -------------- | ---------- |
| DL-01 | Tên thương hiệu chính thức và cách viết VI/EN (RedRiver Media hay Red River Entertainment)                        | P00-T04; header, footer, SEO      | Chưa giao                 | Trước Phase 1  | Chưa gửi   |
| DL-02 | Logo riêng của mảng sự kiện, hoặc quy định ghép chữ “Entertainment” với logo Red River                            | P00-T04; P01-T03; header          | Đã giao logo (22/12/2026) | Trước Phase 1  | Chưa gửi   |
| DL-03 | Pháp nhân sở hữu mảng sự kiện, ghi ở chân trang và chính sách                                                     | P00-T04; TR 12, 13; footer        | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-04 | Địa điểm tổ chức (68 Lê Văn Lương hay tầng 6 Sông Hồng Gamuda, một hay hai nơi), địa chỉ hành chính hiện hành     | P00-T04; TR 4, 11                 | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-05 | Hotline riêng cho sự kiện/đặt vé, hay dùng hotline chung tập đoàn                                                 | P00-T04; header, TR 11            | Chưa giao                 | Trước Phase 4  | Chưa gửi   |
| DL-06 | Email nhận tư vấn và email nhận đơn vé (hộp thư công ty, không dùng hộp thư cá nhân)                              | P00-T04; P07-T05; P08-T05         | Chưa giao                 | Trước Phase 7  | Chưa gửi   |
| DL-07 | Giờ tiếp nhận thật của mảng sự kiện                                                                               | P00-T04; TR 11                    | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-08 | Trang mạng xã hội chính thức của mảng sự kiện                                                                     | P00-T04; footer                   | Chưa giao                 | Trước Phase 4  | Chưa gửi   |
| DL-09 | Người quản lý tên miền, DNS, chứng chỉ HTTPS `redriver-entertainment.com.vn`                                      | P11-T01, P11-T03                  | Chưa giao                 | Trước Phase 11 | Chưa gửi   |
| DL-10 | Danh sách không gian chốt (tách hay gộp Quầy bar, Thiết bị & nhạc cụ) và tên tiếng Anh                            | P00-T05; TR 3–7; header menu rộng | Chưa giao                 | Trước Phase 1  | Chưa gửi   |
| DL-11 | Hội trường lớn: sức chứa (700 hay 800) theo kiểu bố trí, diện tích, kích thước sân khấu, tầng                     | P00-T05; TR 4                     | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-12 | Phòng VIP: số phòng, sức chứa mỗi phòng                                                                           | P00-T05; TR 5                     | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-13 | Quầy bar: vị trí, giờ phục vụ, phục vụ ngoài sự kiện hay không                                                    | P00-T05; TR 6                     | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-14 | Danh mục thiết bị âm thanh, ánh sáng, màn hình LED, nhạc cụ được phép công bố                                     | P00-T05; TR 7                     | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-15 | Dịch vụ công ty tự làm và thuê ngoài (trang trí, MC, ẩm thực), gói dịch vụ, điều kiện thuê                        | P00-T05; TR 3                     | Chưa giao                 | Trước Phase 5  | Chưa gửi   |
| DL-16 | Sự kiện sắp tới: tên, ngày giờ, địa điểm, chương trình, có bán vé không                                           | P00-T05; trang Sự kiện, Trang chủ | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-17 | 3–6 sự kiện đã tổ chức kèm ảnh được phép dùng                                                                     | P00-T05; Trang chủ, Album         | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-18 | Nghệ sĩ, khách mời được phép công bố                                                                              | P00-T05; Chi tiết sự kiện         | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-19 | Hạng vé, giá, số lượng thật; cách thu tiền và xác nhận thanh toán đang áp dụng (giá Tier 1–3C cũ là dữ liệu demo) | P00-T05; Phase 8                  | Chưa giao                 | Trước Phase 8  | Chưa gửi   |
| DL-20 | Chính sách hủy/đổi vé, hạn giữ chỗ                                                                                | P09-T03; TR 13                    | Chưa giao                 | Trước Phase 8  | Chưa gửi   |
| DL-21 | Chính sách bảo mật (gồm dữ liệu đặt vé) và điều khoản sử dụng, người duyệt pháp lý                                | P09-T03; TR 12, 13                | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-22 | Danh sách đối tác được công bố và quyền dùng logo (23 logo trên website cũ không dùng)                            | Trang chủ, Giới thiệu             | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-23 | Quyền dùng ảnh website cũ (#82–#110) và lịch chụp ảnh mới: Phòng VIP, Quầy bar, thiết bị, sảnh, lối vào           | P09-T02; TR 4–7, 11               | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-24 | File gốc video YouTube `trg6feWwnxA` trên trang chủ cũ (1 video, dùng chung với redriverco; chỉ có ID, chưa tải)  | Trang chủ                         | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-25 | Xác nhận bỏ 8 bài cũ, hoặc dữ kiện thật để viết lại                                                               | P09-T01; bảng chuyển URL          | Chưa giao                 | Trước Phase 9  | Chưa gửi   |
| DL-26 | Người dịch/hiệu đính tiếng Anh; duyệt bảng thuật ngữ (kiểm kê mục 3.4)                                            | P00-T03; P09-T01                  | Chưa giao                 | Trước Phase 3  | Chưa gửi   |
| DL-27 | Người vận hành: quản trị, người duyệt, biên tập, người nhận tư vấn, quản lý vé, xem đơn vé                        | P03-T05; P07-T05; P08-T06         | Chưa giao                 | Trước Phase 3  | Chưa gửi   |
| DL-28 | Hạ tầng: Windows Server/IIS, SQL Server, SMTP cho môi trường staging và production                                | P02-T03; P11-T01                  | Chưa giao                 | Trước Phase 11 | Chưa gửi   |
| DL-29 | Đăng ký với Bộ Công Thương (nếu có) để đặt huy hiệu thật ở chân trang                                             | Footer                            | Chưa giao                 | Trước Phase 9  | Chưa gửi   |

## Đầu mối duyệt

Tiêu chí kết thúc Phase 0 cần tên người duyệt. Người dùng chưa nêu tên (18/12/2026); cột Người duyệt cập nhật khi có.

| Hạng mục            | Người duyệt | Trạng thái         |
| ------------------- | ----------- | ------------------ |
| Nội dung            | Chưa giao   | Chờ người dùng nêu |
| Thiết kế            | Chưa giao   | Chờ người dùng nêu |
| Bản dịch tiếng Anh  | Chưa giao   | Chờ người dùng nêu |
| Thương hiệu và logo | Chưa giao   | Chờ người dùng nêu |
