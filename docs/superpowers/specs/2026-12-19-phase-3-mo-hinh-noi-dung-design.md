# Thiết kế Phase 3 — Mô hình nội dung, ngôn ngữ và quản trị

**Ngày:** 19/12/2026. **Trạng thái:** người dùng đã duyệt 19/12/2026. **Task:** P03-T01 đến P03-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 2–4,
[kế hoạch Phase 3](../../../KE-HOACH-TRIEN-KHAI.md#phase-3), bộ mẫu Phase 1, Phase 3 của redriverco (commit `d8fdd6e`).

## 1. Mục đích

Nhân viên nhập được nội dung hai ngôn ngữ trong Backoffice, đúng quyền; Phase 4–8 dựng giao diện và đặt vé trên một cấu
trúc ổn định; database trống dựng lại được cấu trúc đó.

**Không làm:** giao diện Razor và template hoàn chỉnh (Phase 4–6), form và mục “Tư vấn” (Phase 7), hạng vé, đơn vé và
`/quan-ly-ve` (Phase 8), nội dung thật (Phase 9).

**Phải tránh:** trình dựng trang tự do; nội dung, ảnh, tài khoản hoặc dữ liệu cá nhân trong Git; số liệu, giá, nghệ sĩ,
đối tác tự bịa.

## 2. Cách làm đã xét

| Cách                                          | Được                           | Mất                                    |
| --------------------------------------------- | ------------------------------ | -------------------------------------- |
| Script gọi Management API, uSync xuất ra file | Nhanh, đồng đều, chạy lại được | Phải viết script dùng một lần          |
| Bấm tay trong Backoffice                      | Không cần script               | Rất nhiều trường, chậm, dễ sai         |
| Migration C# cho toàn bộ cấu trúc             | Không thêm gói                 | Nhiều mã; mỗi lần đổi trường thêm bước |

**Đã chọn cách 1** (người dùng, 19/12/2026). Script tạo cấu trúc không vào repo: file uSync trong Git là nguồn gốc.

## 3. Đồng bộ cấu trúc

- uSync 17.6.4, cấu hình như redriverco: chỉ ghi nhóm `Settings` (Data Type, loại tài liệu, Template, Language,
  Dictionary). Development chỉ tự nhập ở lần cài đầu; Staging/Production không tự nhập, không tự ghi.
- Models Builder `SourceCodeManual`, model commit ở `Models/Generated`.
- Chép `check-usync.mjs` và test vào `build.ps1`: chặn thư mục nội dung/media/người dùng, cấu hình tự nhập trên máy chủ,
  template ở loại không phải trang, model lệch cấu trúc.
- Nhóm người dùng tạo bằng package migration C# (uSync không đồng bộ nhóm).

## 4. Ngôn ngữ

- `vi-VN` mặc định, `en-US`; cả hai bắt buộc trước lần xuất bản đầu (Umbraco có sẵn).
- Trang chủ gắn hai đường dẫn `/vi`, `/en`; `/` chuyển về `/vi/`, giữ chuỗi truy vấn. Slug tiếng Anh, giống nhau hai bản.
- Block List biến thể ở cấp khối, như redriverco.
- Dictionary: nhãn menu, nút, trạng thái vé, form, thông báo lấy từ cặp chữ `data-vi`/`data-en` của bộ mẫu Phase 1. Nhãn
  phát sinh ở phase sau thêm cùng trang đó.

## 5. Mô hình nội dung

Alias tiếng Anh, tên hiển thị tiếng Việt. **V** = nhập riêng hai ngôn ngữ, **C** = dùng chung. `*` = bắt buộc.

### 5.1. Phần ghép (Compositions)

| Alias      | Trường                                                                       |
| ---------- | ---------------------------------------------------------------------------- |
| `compSeo`  | Tiêu đề, mô tả, tiêu đề chia sẻ (V); ảnh chia sẻ, chặn lập chỉ mục (C)       |
| `compUrl`  | Đường dẫn (V)                                                                |
| `compHero` | Tiêu đề H1\*, chú thích ảnh (V); ảnh desktop, ảnh mobile (C)                 |
| `compCta`  | Tiêu đề, lời mời, nhãn nút (V); ảnh, “Nhu cầu” chọn sẵn, chủ đề điền sẵn (C) |

“Nhu cầu” là danh sách cố định: Thuê hội trường, Thuê phòng VIP, Tổ chức sự kiện trọn gói, Hợp tác biểu diễn/nghệ sĩ,
Đặt vé/hỗ trợ đơn, Thông tin chung.

### 5.2. Khối (Element Types)

| Alias              | Trường                                                             |
| ------------------ | ------------------------------------------------------------------ |
| `blockStat`        | Con số, nhãn (V); nguồn*, ngày rà soát* (C)                        |
| `blockSpec`        | Thông số, giá trị (V); nguồn*, ngày rà soát* (C)                   |
| `blockServiceCard` | Tên\*, mô tả (V); icon hoặc ảnh (C)                                |
| `blockImageText`   | Tiêu đề, chữ (V); ảnh (C)                                          |
| `blockFaq`         | Câu hỏi*, trả lời* (V)                                             |
| `blockGalleryItem` | Ảnh\* (C); chú thích (V)                                           |
| `blockVideo`       | Liên kết YouTube\* (C); tiêu đề (V); ảnh chờ (C). Chỉ tải khi nhấn |

### 5.3. Trang

Mọi trang có `compSeo`, `compUrl`; trang con có `compHero`. Số tối đa không ghi nguồn là đề xuất của tôi.

| Alias           | Trường và khối                                                                                                                                                                                                                                                                                    |
| --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `homePage`      | Mở đầu: tên, dòng phụ (V), ảnh ngang, ảnh dọc, video không tiếng (C). Giới thiệu ngắn: chữ (V), ảnh (C), `blockStat` ≤ 4. Đã tổ chức: chọn ≤ 3 bài viết hoặc album. Đối tác: chọn ≤ 12. Tin: chọn ≤ 3, trống thì tự lấy bài mới. `compCta`. Sự kiện nổi bật, sắp diễn ra và ô không gian: tự động |
| `aboutPage`     | Định vị, năng lực (rich text, V); loại sự kiện phục vụ (chọn `eventType`); `blockStat` ≤ 4; sự kiện tiêu biểu (chọn bài/album ≤ 6); đối tác (chọn ≤ 12); `compCta`                                                                                                                                |
| `spacesPage`    | Đoạn dẫn (V); dịch vụ đi kèm `blockServiceCard` ≤ 8; `compCta`. Lưới không gian: tự động từ trang con                                                                                                                                                                                             |
| `spacePage`     | Mô tả ngắn\* cho ô lưới, mô tả (V); ảnh ô (C); loại sự kiện phù hợp (chọn); `blockSpec` ≤ 8; tiện ích `blockServiceCard` ≤ 8; ảnh `blockGalleryItem` + `blockVideo` ≤ 24; `blockFaq` ≤ 8; `compCta`                                                                                               |
| `eventListPage` | Đoạn dẫn, thông báo khi không có sự kiện (V). Tab, lọc, lưới: tự động                                                                                                                                                                                                                             |
| `eventPage`     | Xem mục 5.4                                                                                                                                                                                                                                                                                       |
| `newsListPage`  | Đoạn dẫn (V); bài nổi bật (chọn 1)                                                                                                                                                                                                                                                                |
| `articlePage`   | Mô tả ngắn*, nội dung rich text giới hạn* (V); ảnh đại diện*, ngày xuất bản*, nhóm\* (C); ảnh trong bài `blockGalleryItem` ≤ 12; sự kiện, không gian liên quan (C). Nhóm: Hoạt động, Sự kiện đã tổ chức, Kiến thức tổ chức sự kiện (tạm, chờ Phase 0)                                             |
| `galleryPage`   | Đoạn dẫn (V). Danh sách album: tự động                                                                                                                                                                                                                                                            |
| `albumPage`     | Ảnh bìa*, ngày* (C); sự kiện liên quan (C); `blockGalleryItem` + `blockVideo` ≤ 60                                                                                                                                                                                                                |
| `contactPage`   | Lời mời (V); địa điểm (chọn `location` ≤ 3). Thông tin chung: từ cấu hình; form: Phase 7                                                                                                                                                                                                          |
| `policyPage`    | Nội dung rich text* (V); ngày cập nhật* (C)                                                                                                                                                                                                                                                       |

### 5.4. Sự kiện (`eventPage`)

| Trường                                                | V/C | Ghi chú                                              |
| ----------------------------------------------------- | --- | ---------------------------------------------------- |
| Mô tả ngắn\*, giới thiệu chương trình, lưu ý/quy định | V   | Tên sự kiện là tên node                              |
| Độ tuổi                                               | V   | Tùy chọn                                             |
| Bắt đầu*, kết thúc*, mở cửa                           | C   | Giờ Asia/Bangkok                                     |
| Địa điểm\*                                            | C   | Chọn một `location` hoặc `spacePage`                 |
| Loại sự kiện\*                                        | C   | Chọn `eventType`                                     |
| Ảnh poster\*, ảnh banner                              | C   | Có điểm lấy nét                                      |
| Nghệ sĩ/khách mời                                     | C   | Chọn `artist` ≤ 12                                   |
| Câu hỏi thường gặp                                    | V   | `blockFaq` ≤ 8                                       |
| Chế độ vé\*                                           | C   | Không bán vé / Đặt chỗ trên website / Liên kết ngoài |
| Liên kết vé ngoài                                     | C   | Bắt buộc khi chọn Liên kết ngoài                     |
| Khi không bán vé                                      | C   | Không hiện gì / Vào cửa tự do / Nút liên hệ          |
| Đếm ngược, nổi bật                                    | C   | Bật/tắt                                              |
| Album liên quan                                       | C   | Chọn `albumPage`                                     |

Hạng vé, giá, số lượng, thời gian mở bán không nằm trong Umbraco (Phase 8).

**Chặn xuất bản** (C#, có unit test): kết thúc không sau bắt đầu; mở cửa sau giờ bắt đầu; chọn Liên kết ngoài mà liên kết
trống hoặc không phải `http(s)`; chọn đối tác chưa được phép công bố.

### 5.5. Dữ liệu dùng chung và cấu hình (không có trang riêng)

| Alias            | Trường                                                                                                              |
| ---------------- | ------------------------------------------------------------------------------------------------------------------- |
| `location`       | Tên, địa chỉ (V); liên kết bản đồ (C)                                                                               |
| `partner`        | Logo\*, liên kết, **được phép công bố** (C)                                                                         |
| `artist`         | Ảnh (C); vai trò, giới thiệu ngắn (V). Tên là tên node                                                              |
| `eventType`      | Tên hiển thị\* (V)                                                                                                  |
| `redirectRecord` | URL cũ, URL mới, mã 301/410 (C). Xử lý chuyển hướng làm sau                                                         |
| `siteSettings`   | Logo, tên thương hiệu, tên pháp lý (C); địa chỉ (V); hotline, email, mạng xã hội, liên kết redriverco, SEO mặc định |

Câu hỏi thường gặp là khối trong từng trang (khác mục 4.4 kế hoạch website, ghi vào thay đổi phạm vi).

### 5.6. Cây nội dung

```text
Trang chủ (gắn /vi, /en)
├── Giới thiệu
├── Không gian & Dịch vụ → Hội trường lớn, Phòng VIP, Quầy bar, Thiết bị & nhạc cụ
├── Sự kiện → các sự kiện
├── Tin tức → bài viết
├── Thư viện ảnh → album
├── Liên hệ
└── Chính sách bảo mật, Điều khoản sử dụng
Dữ liệu dùng chung → Địa điểm, Đối tác, Nghệ sĩ/khách mời, Loại sự kiện, Chuyển hướng
Cấu hình website
```

Mỗi loại chỉ cho tạo đúng loại con. Nội dung không nằm trong Git, nên thêm `scripts/seed-noi-dung.mjs` dựng cây với dữ
liệu ghi rõ “MẪU”, chỉ chạy được với máy chủ `localhost`, không ghi đè node đã có.

## 6. Quyền và quy trình duyệt

| Nhóm                           | Khu vực         | Được làm                                                      |
| ------------------------------ | --------------- | ------------------------------------------------------------- |
| `admin`                        | Tất cả          | Tất cả                                                        |
| `rrReviewer` “Người duyệt”     | Nội dung, Media | Sửa, xuất bản, gỡ, xóa, di chuyển, sắp xếp, đăng ký thông báo |
| `rrEditor` “Biên tập viên”     | Nội dung, Media | Đọc, tạo, sửa nháp, khôi phục phiên bản                       |
| `rrTicketManager` “Quản lý vé” | Không           | Chỉ dùng cho `/quan-ly-ve` (Phase 8)                          |
| `rrTicketViewer` “Xem đơn vé”  | Không           | Chỉ dùng cho `/quan-ly-ve` (Phase 8)                          |

- Nhóm “Tiếp nhận tư vấn” tạo ở Phase 7 cùng mục “Tư vấn”.
- Biên tập viên và Người duyệt không sửa được “Cấu hình website” (quyền theo node, thử trên cây mẫu).
- Umbraco 17 không có “gửi duyệt”: người duyệt đăng ký thông báo, biên tập viên lưu thì nhận email. Development ghi email
  ra thư mục; SMTP thật ở Phase 7.
- Nếu Umbraco không cho nhóm không có khu vực nào, tôi báo phương án thay trước khi làm.

## 7. Kiểm tra nghiệm thu

1. Database trống: khởi động là đủ ngôn ngữ, Data Type, loại tài liệu, Dictionary, bốn nhóm; nhập lại lần hai 0 thay đổi.
2. Xuất bản lần đầu thiếu tiếng Anh bị chặn; sửa nháp không đổi bản đã xuất bản.
3. Bốn lỗi ở mục 5.4 đều bị chặn, có thông báo.
4. Biên tập viên xuất bản, gỡ, xóa qua API đều bị từ chối; nhóm vé không đọc được nội dung, media, người dùng.
5. URL của node dữ liệu dùng chung trả 404; không tạo được node sai loại con.
6. Người duyệt nhận email khi biên tập viên lưu.
7. `build.ps1` và CI đạt.

**Còn nợ sau phase:** “biên tập viên không thấy dữ liệu tư vấn, đơn vé” kiểm đủ ở Phase 7 và 8, khi có dữ liệu. Xem
trước bản nháp kiểm ở Phase 4, khi có template. Danh sách người vận hành thật (DL-27) chưa có; phase này dùng tài khoản
thử trên máy local.

## 8. Để người làm tự quyết

Data Type cụ thể, thứ tự tab trong Backoffice, tên hàm, cách chia file script.
