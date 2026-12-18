# Kiểm kê website cũ redriver-entertainment.com.vn và dữ liệu cần chuẩn bị

**Task:** P00-T03, P00-T04, P00-T05. **Lập ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Tính chất:** bản kiểm kê và đề xuất, **chưa được công ty xác nhận**. Mọi giá trị dưới đây là “đọc từ website cũ” hoặc
“đọc từ hồ sơ redriverco”, không phải dữ liệu đã chốt.  
**Nguồn:** [dữ liệu đã lưu](du-lieu-website-cu.md); hồ sơ Phase 0 và bản biên tập nội dung của dự án redriverco
(`C:\asp\redriver-website\docs\phase-0\`, `docs\noi-dung\bien-tap-van-phong-2026-12.md`).

## 1. Kết luận quan trọng trước khi thiết kế và lập trình

| #   | Phát hiện                                                                                                                                                                                                                                                                           | Ảnh hưởng tới kế hoạch                                                                                                            |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| 1   | **Website cũ không có tiếng Anh**, không có nút đổi ngôn ngữ.                                                                                                                                                                                                                       | Toàn bộ nội dung `/en` viết mới. Có thể dùng lại bản EN về Entertainment đã biên tập bên redriverco (mục 3.3) làm điểm xuất phát. |
| 2   | **Sơ đồ ghế của trang Đặt vé là ảnh của nhà thi đấu khác**: “2Cellos Seating Chart — Wells Fargo Center — April 1, 2022”, nguồn RateYourSeats.com. Chỉ khu “tier1” có tọa độ chọn; năm hạng ghế không gắn với sự kiện nào.                                                          | Hạng vé, giá và sơ đồ ghế cũ là **dữ liệu demo**, không nhập vào hệ thống. Sơ đồ ghế thật nằm ngoài phạm vi bản khung.            |
| 3   | **23 logo “đối tác”** trên trang chủ (InterContinental, JW Marriott, Lotte, Sheraton, Korean Air, JICA, Oracle, Prudential…) không có nguồn chứng minh quan hệ; nhiều khả năng là logo mẫu của giao diện.                                                                           | Không đưa lên website mới khi công ty chưa xác nhận từng đối tác và quyền dùng logo. Section Đối tác tự ẩn khi trống.             |
| 4   | **8 bài viết là nội dung mẫu**: cùng ngày giờ nhập 20/02/2025 15:18–15:21; không có tên sự kiện, ngày, địa điểm thật; một bài còn ô trống mẫu `[Số điện thoại]`, `[Link đặt phòng]`, `[Tên địa điểm/sự kiện]`.                                                                      | Không chuyển nguyên bài. Mặc định đề xuất: không đăng lại, URL cũ chuyển hướng theo [bảng URL](chuyen-url-va-du-lieu-cho.md).     |
| 5   | **Số liệu trang Giới thiệu chưa có căn cứ**: “10+ sự kiện sắp tổ chức, 500+ người theo dõi, 20+ đối tác, 500+ người tham dự”.                                                                                                                                                       | Không dùng.                                                                                                                       |
| 6   | **Sức chứa hội trường mâu thuẫn**: 700 khách (website sự kiện) và tối đa 800 người (trang cho thuê trên redriverco.com).                                                                                                                                                            | Không hiển thị số cho đến khi công ty xác nhận (như redriverco: sức chứa đi kèm trạng thái xác nhận).                             |
| 7   | **Địa điểm mâu thuẫn**: trang Liên hệ cũ ghi “Số 68 Lê Văn Lương, P. Nhân Chính, Q. Thanh Xuân”; hồ sơ và bản biên tập redriverco ghi trung tâm sự kiện ở **tầng 6 tòa Sông Hồng Gamuda** (Lô CC8, đường 2.4, Gamuda Gardens, Hoàng Mai), có chỗ ghi cả tầng 6 tòa 68 Lê Văn Lương. | Phải chốt địa điểm tổ chức (một hay hai nơi) và địa chỉ hành chính hiện hành trước Phase 5.                                       |
| 8   | **Tên thương hiệu không thống nhất**: “RedRiver Media”, “RedRiverMedia” (website cũ) và “Red River Entertainment” (tên miền, redriverco). Logo trên header là logo “Red River Corporation”, chưa có logo riêng.                                                                     | Chốt tên và logo (P00-T04). Kế hoạch đang dùng “Red River Entertainment”.                                                         |
| 9   | **Website cũ dựng trên giao diện của redriverco** (`/static/themes/redriverco/…` cho logo, `/static/themes/redrivermedia/…` cho phần riêng). Chân trang còn huy hiệu “Thông báo Bộ Công Thương” và DMCA lấy từ CDN của SunGroup.                                                    | Không chuyển các huy hiệu này; chỉ đặt huy hiệu Bộ Công Thương khi công ty đã đăng ký thật.                                       |
| 10  | **Mô tả meta mọi trang là câu sứ mệnh của tập đoàn** (“Người Khai Mở…”), không nói về sự kiện.                                                                                                                                                                                      | Viết mô tả riêng từng trang ở Phase 9.                                                                                            |
| 11  | **Đặt vé cũ** có form: Họ tên, Email, chọn khu ghế (bị khóa đến khi chọn trên sơ đồ), Giá vé (chỉ đọc), phương thức thanh toán **Ví Heovang** hoặc **Chuyển khoản**. Không có số điện thoại, không có số lượng vé.                                                                  | Bản khung mới khác: nhiều hạng, có số lượng, bắt buộc điện thoại (kế hoạch mục 3.5). Không làm ví Heovang khi chưa có yêu cầu.    |
| 12  | **Không có sự kiện thật nào** trên website: chỉ có khối “Nhạc hội 2025” với đồng hồ đếm ngược về 0, không ngày, không địa điểm.                                                                                                                                                     | Section Sự kiện sắp diễn ra phải ẩn được khi trống; cần công ty cung cấp sự kiện thật cho Phase 9.                                |
| 13  | **Trang hỏng**: `/page/lien-he.contact_company` và `/page/dat-ve.ticket` trả 500 (nút “Liên hệ ngay”, “Đặt vé”, “Đặt phòng” trỏ vào đây); `/term-and-condition`, `/new/tin-tuc.news` trả 404; không có robots.txt, sitemap.xml.                                                     | Đưa vào bảng chuyển hướng để không mất lượt truy cập từ liên kết cũ.                                                              |
| 14  | **Liên hệ**: hotline 19003099 trùng hotline tập đoàn; email trên trang là hộp thư miễn phí (đã che khi lưu); giờ “T2–T6 7AM–7PM, T7–CN 8AM–6PM” giống giờ văn phòng, không phải giờ sự kiện.                                                                                        | Cần hotline/email riêng của mảng sự kiện nếu có, và giờ tiếp nhận thật (P00-T04).                                                 |

## 2. Danh mục URL website cũ

| URL cũ (http://redriver-entertainment.com.vn…)                                   | HTTP | Nội dung                                                                                                        | Phân loại                       |
| -------------------------------------------------------------------------------- | ---- | --------------------------------------------------------------------------------------------------------------- | ------------------------------- |
| `/`                                                                              | 200  | Slider 4 ảnh, đếm ngược “Nhạc hội 2025”, Về chúng tôi, 23 logo, 4 ô dịch vụ, 3 tin (hiện toàn văn)              | Viết lại                        |
| `/intro/gioi-thieu.introduce`                                                    | 200  | Giới thiệu, 4 loại hình, 4 số liệu, Tầm nhìn & Sứ mệnh (3 ý)                                                    | Viết lại                        |
| `/intro/dich-vu.services`                                                        | 200  | Live concert (hội trường 700), Phòng VIP (6 đặc điểm), Hội trường lớn (6 đặc điểm), Quầy bar, Nhạc cụ, Thiết bị | Viết lại, tách trang không gian |
| `/intro/tin-tuc.news`                                                            | 200  | 8 bài, hiện toàn văn                                                                                            | Thay bằng Tin tức mới           |
| `/intro/lien-he.contact_company`                                                 | 200  | Địa chỉ, hotline, email, giờ, nút “Liên hệ nào” (không có form thật)                                            | Viết lại                        |
| `/intro/dat-ve.ticket`                                                           | 200  | Sơ đồ ghế (ảnh bên khác), 5 hạng ghế, form đặt vé                                                               | Loại; thay bằng Sự kiện         |
| `/login`                                                                         | 200  | Đăng nhập tài khoản                                                                                             | Loại                            |
| `/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung`           | 200  | Bài mẫu: tiệc sinh nhật thượng lưu                                                                              | Loại (mặc định)                 |
| `/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho`            | 200  | Bài mẫu: đám cưới “vừa qua”, không tên/ngày                                                                     | Loại (mặc định)                 |
| `/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien`                | 200  | Bài mẫu: không gian quầy bar                                                                                    | Gộp ý vào trang Quầy bar        |
| `/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho`                | 200  | Bài mẫu: lễ hội “vừa qua”, “hàng ngàn người”, “DJ quốc tế” — không kiểm chứng được                              | Loại                            |
| `/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien`                         | 200  | Bài kiến thức chung về thiết kế sân khấu                                                                        | Loại (mặc định)                 |
| `/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-`            | 200  | Bài mẫu đặt phòng tiệc rượu, còn ô trống mẫu                                                                    | Loại                            |
| `/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao` | 200  | Bài mẫu: tiệc cưới                                                                                              | Loại (mặc định)                 |
| `/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-`            | 200  | Kêu gọi đề cử bài hát qua “form trên website” (không tồn tại)                                                   | Loại                            |
| `/page/lien-he.contact_company`, `/page/dat-ve.ticket`                           | 500  | Trang lỗi                                                                                                       | Chuyển hướng                    |
| `/term-and-condition`, `/new/tin-tuc.news`                                       | 404  | Không tồn tại                                                                                                   | Chuyển hướng                    |

“Loại (mặc định)” = đề xuất bỏ vì là nội dung mẫu; nếu công ty muốn giữ, viết lại thành bài có dữ kiện thật rồi đăng ở
`/vi/news/{slug}` kèm bản EN. Slug cũ bị cắt chữ đầu (“am-cuoi”, “iem-nhan”) do lỗi tạo slug, không giữ.

## 3. Nội dung dùng lại được (P00-T03)

### 3.1. Phân loại theo section mới

| Section website mới             | Nguồn cũ                                                                                                                 | Xử lý                                                                         |
| ------------------------------- | ------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------- |
| Định vị (Trang chủ, Giới thiệu) | RE trang chủ “Về chúng tôi”; RE Giới thiệu đoạn mở đầu; bản biên tập redriverco mục 9                                    | Viết lại, thống nhất tên thương hiệu; dùng bản redriverco làm chuẩn giọng văn |
| Loại sự kiện phục vụ            | RE: concert, tiệc cưới & lễ kỷ niệm, tiệc liên hoan, sinh nhật, khai trương, khánh thành, tất niên, hội nghị, tiệc riêng | Dùng làm danh mục Loại sự kiện (nháp)                                         |
| Tầm nhìn & giá trị              | RE Giới thiệu: Trải nghiệm ấn tượng, Kết nối & Gắn kết, Dịch vụ đẳng cấp                                                 | Viết lại gọn, bỏ từ ngữ phóng đại                                             |
| Hội trường lớn                  | RE Dịch vụ: hội trường hiện đại, âm thanh ánh sáng chuyên nghiệp, phù hợp tiệc cưới & hội nghị                           | Viết lại; sức chứa chờ xác nhận                                               |
| Phòng VIP                       | RE Dịch vụ: 6 đặc điểm chung chung                                                                                       | Viết lại; thiếu số phòng, sức chứa, ảnh thật                                  |
| Quầy bar                        | RE Dịch vụ “Quầy Bar Premium”; RE trang chủ ô “Phục Vụ”; ý trong bài quầy bar                                            | Viết lại                                                                      |
| Thiết bị & nhạc cụ              | RE Dịch vụ: trống, guitar, piano; âm thanh, ánh sáng, màn hình LED                                                       | Viết lại; thiếu danh mục thiết bị cụ thể                                      |
| Sự kiện                         | Không có sự kiện thật                                                                                                    | Chờ công ty                                                                   |
| Tin tức                         | 8 bài mẫu                                                                                                                | Không chuyển (mục 2)                                                          |
| Liên hệ                         | RE Liên hệ                                                                                                               | Chờ xác nhận (mục 4)                                                          |
| Chính sách, điều khoản          | Không có (`/term-and-condition` 404)                                                                                     | Soạn mới, công ty duyệt                                                       |

### 3.2. Ảnh

Ảnh có trên website sự kiện (số theo [dữ liệu đã lưu](du-lieu-website-cu.md) mục 4):

| Nhóm                 |      A |     B |     C |      D |   Tổng |
| -------------------- | -----: | ----: | ----: | -----: | -----: |
| Ảnh nội dung sự kiện |     15 |     4 |     3 |      7 |     29 |
| Logo đối tác         |      0 |     0 |     0 |     23 |     23 |
| Logo công ty         |      0 |     0 |     2 |      0 |      2 |
| Ảnh giao diện        |      0 |     0 |     0 |      5 |      5 |
| **Tổng**             | **15** | **4** | **5** | **35** | **59** |

**Ảnh mức A** (khung 6720×4480 hoặc 1500×1000, cùng một buổi chụp): #82 không gian sân khấu và đèn chùm; #83, #84, #92,
#97, #100, #105 sân khấu biểu diễn; #88 sân khấu và hệ thống đèn; #85, #90, #93, #106 bàn tiệc; #95 trang trí bàn tiệc
(dọc); #89, #104 hội trường tiệc. Đủ cho banner và thư viện ảnh Hội trường lớn; **không có ảnh mức A nào cho Phòng VIP,
Quầy bar (chỉ #94, #103 mức B có người), Thiết bị**.

**Ảnh mức B** (#94, #101, #103, #107): có người nhận diện được hoặc tên người trên màn hình — chỉ dùng sau khi làm mờ hoặc
có đồng ý.  
**Ảnh mức C** (#99, #102, #109): lounge/quầy bar chưa rõ nguồn, nghi ảnh kho.  
**Ảnh mức D**: ảnh kho, ảnh có logo kênh khác, ảnh vé concert, toàn bộ logo đối tác và ảnh nền giao diện — không dùng.

Số ảnh mức D (35): #86, #87, #91, #96, #98, #108, #110 (ảnh nội dung); #136, #140–#166 (giao diện, logo đối tác, logo bên thứ ba).

**Video:** trang chủ RE có 1 video YouTube `trg6feWwnxA` trong mã trang (không phải khung nhúng thấy được), dùng chung với redriverco.com; chỉ ghi ID, chưa tải. Đánh giá: không dùng cho đến khi có file gốc và quyền dùng ([DL-24](chuyen-url-va-du-lieu-cho.md)). Ba ID YouTube khác trong dữ liệu redriverco không xuất hiện trên website RE.

Ảnh mảng sự kiện trên redriverco.com: #4 (mức A, bàn tiệc ngọt), #30 (mức A, sân khấu sự kiện), #5, #8 (mức B, đám cưới
có người), #7, #23 (mức C).

**Trùng ảnh với redriverco:** trang Entertainment mới của redriverco đã dùng gần hết ảnh mức A ở trên (#4, #30, #82–#85,
#88–#90, #92, #97, #104–#106; theo `docs\phase-6\noi-dung\noi-dung-phase-6.md` bên đó), kèm ảnh đã chỉnh
`artifacts\image-final\giai-tri-san-khau-*.jpg`. Ảnh đã chỉnh dùng lại được để giữ màu thống nhất, nhưng website sự kiện sẽ
lặp ảnh với trang Entertainment của tập đoàn nếu không chụp thêm. Không dùng #94, #103, #107 (redriverco cũng đã loại vì
có người nhận diện được).

**Cần chụp thêm:** Phòng VIP, Quầy bar không người, thiết bị và nhạc cụ, sảnh đón, lối vào và chỉ đường, ảnh dọc cho
mobile, ảnh sự kiện thật có đồng ý của khách.

### 3.3. Bản tiếng Anh có sẵn

Không có trên website cũ. Bản biên tập redriverco (`docs\noi-dung\bien-tap-van-phong-2026-12.md`, mục 9 “Red River
Entertainment” và phần mô tả lĩnh vực) đã có đoạn giới thiệu Việt–Anh song song, ví dụ “An event venue on the sixth floor
of the Song Hong Gamuda building for concerts, weddings, anniversaries, corporate events and private functions.” Dùng làm
chuẩn thuật ngữ và giọng văn, sau khi chốt địa điểm (mục 1, ý 7).

### 3.4. Bảng thuật ngữ Việt–Anh (nháp)

Áp dụng cho Dictionary, menu và nội dung. Tên riêng trong cột EN chốt cùng công ty.

| Tiếng Việt                  | Tiếng Anh (đề xuất)          | Ghi chú                                     |
| --------------------------- | ---------------------------- | ------------------------------------------- |
| Red River Entertainment     | Red River Entertainment      | Không dịch                                  |
| Trang chủ                   | Home                         |                                             |
| Giới thiệu                  | About                        |                                             |
| Không gian & Dịch vụ        | Spaces & Services            |                                             |
| Sự kiện                     | Events                       |                                             |
| Tin tức                     | News                         |                                             |
| Thư viện ảnh                | Gallery                      |                                             |
| Liên hệ                     | Contact                      |                                             |
| Trung tâm tổ chức sự kiện   | Event venue                  | Theo bản redriverco                         |
| Hội trường lớn              | Grand Hall                   | Theo bản redriverco (“grand hall”)          |
| Phòng VIP                   | VIP Rooms                    |                                             |
| Quầy bar                    | Bar                          | Không dùng “Premium Bar” nếu chưa có căn cứ |
| Thiết bị & nhạc cụ          | Equipment & Instruments      |                                             |
| Tòa nhà Sông Hồng Gamuda    | Song Hong Gamuda building    | Theo bản redriverco                         |
| Sắp diễn ra                 | Upcoming                     | Tab danh sách sự kiện                       |
| Đã tổ chức                  | Past events                  |                                             |
| Sắp mở bán                  | On sale soon                 | Trạng thái vé                               |
| Đang mở đặt chỗ             | Booking open                 |                                             |
| Hết vé                      | Sold out                     |                                             |
| Đã diễn ra                  | Event ended                  |                                             |
| Không bán vé                | Free entry / No ticketing    | Chọn theo ngữ cảnh                          |
| Đặt vé                      | Book tickets                 | Nút đặt chỗ trên website                    |
| Mua vé (liên kết ngoài)     | Buy tickets                  |                                             |
| Hạng vé                     | Ticket tier                  |                                             |
| Mã đơn                      | Booking reference            |                                             |
| Giữ chỗ                     | Reservation                  |                                             |
| Liên hệ tư vấn              | Enquire now                  |                                             |
| Thuê hội trường             | Hire the Grand Hall          | Giá trị trường Nhu cầu                      |
| Tổ chức sự kiện trọn gói    | Full-service event planning  |                                             |
| Concert                     | Concert                      | Loại sự kiện                                |
| Tiệc cưới & lễ kỷ niệm      | Weddings & anniversaries     |                                             |
| Tiệc doanh nghiệp, tất niên | Corporate & year-end parties |                                             |
| Sinh nhật                   | Birthdays                    |                                             |
| Khai trương, khánh thành    | Openings & inaugurations     |                                             |
| Hội nghị                    | Conferences                  |                                             |
| Tiệc riêng                  | Private functions            |                                             |

## 4. Dữ liệu thương hiệu và liên hệ (P00-T04)

| Trường           | Đọc từ website cũ                                          | Đọc từ hồ sơ redriverco                                                                                          | Cần công ty xác nhận                                                |
| ---------------- | ---------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------- |
| Tên thương hiệu  | RedRiver Media, RedRiverMedia                              | Red River Entertainment                                                                                          | **Có — chốt một tên**, cách viết VI/EN                              |
| Logo             | Dùng logo Red River Corporation                            | Logo tập đoàn (2 phiên bản)                                                                                      | **Có — có logo riêng không**; nếu không, quy định ghép chữ          |
| Pháp nhân        | Không ghi                                                  | Công ty TNHH Du lịch và Thương mại Sông Hồng (tập đoàn)                                                          | **Có — mảng sự kiện thuộc pháp nhân nào**, ghi ở chân trang         |
| Địa điểm tổ chức | Số 68 – Lê Văn Lương, P. Nhân Chính, Q. Thanh Xuân, Hà Nội | Tầng 6 tòa Sông Hồng Gamuda, Lô CC8, đường 2.4, Gamuda Gardens, Hoàng Mai; có chỗ ghi tầng 6 tòa 68 Lê Văn Lương | **Có — mâu thuẫn**; địa chỉ theo đơn vị hành chính hiện hành        |
| Hotline          | 19003099                                                   | 1900 3099 (hotline chung tập đoàn)                                                                               | **Có — có số riêng cho sự kiện/đặt vé không**                       |
| Email            | Một hộp thư miễn phí (đã che khi lưu)                      | info@redriverco.com (chung)                                                                                      | **Có — email nhận tư vấn và đơn vé**; không công bố hộp thư cá nhân |
| Giờ tiếp nhận    | T2–T6 7:00–19:00; T7–CN 8:00–18:00                         | Mỗi website phụ ghi một khung giờ khác nhau                                                                      | **Có**                                                              |
| Mạng xã hội      | Mục “Theo dõi” trống                                       | facebook.com/Redrivercorporation; một trang Facebook thứ hai chưa rõ lĩnh vực                                    | **Có — có trang riêng cho mảng sự kiện không**                      |
| Tên miền         | redriver-entertainment.com.vn (HTTPS hết hạn)              | redriverco.com dự kiến trỏ sang website này                                                                      | **Có — ai quản lý tên miền, DNS, chứng chỉ**                        |

## 5. Không gian, dịch vụ, sự kiện và vé (P00-T05)

### 5.1. Không gian

| Không gian (đề xuất) | Đọc từ website cũ                                                                                               | Thiếu                                                                                                            |
| -------------------- | --------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| Hội trường lớn       | “Sức chứa lên tới 700 khách”, công nghệ hiện đại, âm thanh ánh sáng chuyên nghiệp, phù hợp tiệc cưới & hội nghị | Sức chứa xác nhận (700 hay 800) theo kiểu bố trí (rạp hát, bàn tròn, đứng), diện tích, kích thước sân khấu, tầng |
| Phòng VIP            | Thiết kế sang trọng, âm thanh, ánh sáng, nội thất cao cấp, riêng tư, thoải mái                                  | Số phòng, sức chứa mỗi phòng, ảnh thật                                                                           |
| Quầy bar             | “Quầy Bar Premium — pha chế cocktail chuyên nghiệp theo yêu cầu”                                                | Vị trí, giờ, có phục vụ ngoài sự kiện không, ảnh không người                                                     |
| Thiết bị & nhạc cụ   | Trống, guitar, piano; âm thanh, ánh sáng, màn hình LED                                                          | Danh mục và thông số được phép công bố                                                                           |

Có nên tách Quầy bar và Thiết bị thành trang riêng hay gộp vào Hội trường lớn: quyết định theo lượng nội dung công ty cung
cấp; mẫu trang không gian dùng chung nên đổi được mà không sửa mã.

### 5.2. Dịch vụ

Đọc được: tổ chức concert và sự kiện âm nhạc; tiệc cưới, lễ kỷ niệm; tiệc liên hoan, sinh nhật, khai trương, khánh thành,
tất niên cho doanh nghiệp; hội nghị; cho thuê phòng riêng và VIP lounge; quầy bar và cocktail; đồ uống, ăn nhẹ (ô “Phục
Vụ”). **Thiếu:** dịch vụ nào công ty tự làm, dịch vụ nào thuê ngoài (trang trí, MC, ẩm thực), gói dịch vụ, điều kiện thuê.

### 5.3. Sự kiện

Không có dữ liệu sự kiện thật. **Cần:** danh sách sự kiện sắp tới (tên, ngày giờ, địa điểm, chương trình, nghệ sĩ được
phép công bố, có bán vé không) và 3–6 sự kiện đã tổ chức có ảnh được phép dùng, để Trang chủ và danh sách “Đã tổ chức”
không trống khi ra mắt.

### 5.4. Vé

| Mục             | Website cũ                                                         | Kết luận                                                                                                  |
| --------------- | ------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------- |
| Hạng vé, giá    | Tier 1 100.000đ; Tier 2 80.000đ; Tier 3A/3B/3C 60.000đ             | Demo, không gắn sự kiện; không nhập                                                                       |
| Sơ đồ ghế       | Ảnh Wells Fargo Center (RateYourSeats), không phải hội trường thật | Không dùng; xóa khỏi mọi tài liệu công khai                                                               |
| Thanh toán      | Ví Heovang, Chuyển khoản                                           | Cần công ty cho biết cách thu tiền đang áp dụng thật (ví dụ chuyển khoản tài khoản công ty, thu tại quầy) |
| Thông tin khách | Họ tên, Email                                                      | Bản khung mới thu thêm điện thoại, số lượng (kế hoạch mục 3.5)                                            |
| Chính sách      | Không có                                                           | Cần chính sách hủy/đổi vé, hạn giữ chỗ, xác nhận thanh toán                                               |

## 6. Dữ liệu không được công bố khi chưa xác nhận

Sức chứa (700/800), địa chỉ, tên thương hiệu, logo đối tác, số liệu “10+/500+/20+/500+”, giá vé, nghệ sĩ, mọi câu
“hàng ngàn người”, “DJ quốc tế”, “nghệ sĩ hàng đầu” trong bài mẫu, huy hiệu Bộ Công Thương/DMCA. Danh sách đầy đủ việc chờ
công ty ở [bảng dữ liệu chờ](chuyen-url-va-du-lieu-cho.md) mục 2.
