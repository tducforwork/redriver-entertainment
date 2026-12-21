# Kế hoạch triển khai website Red River Entertainment theo 12 phase

**Nguồn yêu cầu:** [Kế hoạch website](KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md).  
**Trạng thái thực tế:** [Nhật ký triển khai](NHAT-KY-TRIEN-KHAI.md).  
**Baseline:** 12 phase (0–11), 74 task. Danh sách dưới đây là công việc cần làm, không phải công việc đã hoàn thành.

## 1. Phạm vi và nguyên tắc

- Website giới thiệu mảng sự kiện: Giới thiệu, Không gian & Dịch vụ, Sự kiện, Tin tức, Thư viện ảnh, Liên hệ; Việt–Anh,
  mặc định tiếng Việt.
- Umbraco 17 LTS và .NET cùng bản redriverco, Razor, CSS/TypeScript, SQL Server, Examine, Media Library, SMTP,
  Windows/IIS/HTTPS. Module đặt vé viết ASP.NET Core MVC + EF Core trong project riêng, chạy cùng ứng dụng.
- Đặt vé chỉ làm bản khung: hạng vé, form giữ chỗ, email, khu `/quan-ly-ve`. Không sơ đồ ghế, thanh toán trực tuyến, vé
  QR hoặc tài khoản khách.
- Kế thừa tối đa từ redriverco (`C:\asp\redriver-website`): header, layout, hệ thống thiết kế, form tư vấn, chuyển hướng,
  SEO, script, CI, quy trình theo dõi. Mỗi lần sao chép ghi nguồn trong nhật ký.
- Format tất cả file tạo/sửa (code, cấu hình, script, tài liệu), loại trừ build/vendor/generated.
- Task hoàn thành phải có kết quả, bằng chứng, kiểm tra và tồn đọng; code chạy với placeholder chỉ là hoàn thành kỹ thuật.
- Giữ nguyên mã task khi đổi tên/di chuyển; task bổ sung lấy mã tiếp theo và ghi thay đổi baseline, không tái sử dụng mã.

## 2. Thứ tự và phụ thuộc

| Phase                                            | Phụ thuộc                                            | Số task |
| ------------------------------------------------ | ---------------------------------------------------- | ------: |
| 0 — Kiểm kê website cũ và chuẩn bị dữ liệu       | Không                                                |       6 |
| 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh    | Phase 0                                              |       6 |
| 2 — Khởi tạo Umbraco và chuẩn hóa môi trường     | Phase 0; có thể thực hiện khi Phase 1 đang tiến hành |       7 |
| 3 — Mô hình nội dung, ngôn ngữ và quản trị       | Phase 2; cấu trúc đã chốt ở Phase 1                  |       6 |
| 4 — Giao diện chung và trang mẫu Sự kiện         | Phase 1, 2 và 3                                      |       6 |
| 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ  | Phase 4                                              |       5 |
| 6 — Sự kiện, Tin tức và Thư viện ảnh             | Phase 4                                              |       6 |
| 7 — Liên hệ và form tư vấn                       | Phase 3 và 4                                         |       6 |
| 8 — Module đặt vé bản khung                      | Phase 6 (trang sự kiện) và Phase 7 (hàng đợi email)  |       7 |
| 9 — Nội dung thật, SEO và chuyển dữ liệu         | Phase 5, 6, 7 và 8                                   |       6 |
| 10 — Kiểm thử tổng thể và nghiệm thu             | Phase 9                                              |       6 |
| 11 — Triển khai production, bàn giao và theo dõi | Phase 10                                             |       7 |

## 3. Chi tiết công việc

<a id="phase-0"></a>

### Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu

**Mục tiêu:** Có đủ dữ liệu website cũ, ma trận trang mới, danh sách dữ liệu công ty cần cung cấp.  
**Phụ thuộc:** Không.

#### P00-T01 — Cào và lưu dữ liệu website cũ

Dùng công cụ `C:\asp\redriver-cong-cu-cao` cào `redriver-entertainment.com.vn` qua http (HTTPS hết hạn): HTML, chữ, ảnh,
video, liên kết; lưu ngoài Git ở `C:\asp\redriver-entertainment-du-lieu-cu`; viết chỉ dẫn dữ liệu ở
`docs/phase-0/du-lieu-website-cu.md`.

#### P00-T02 — Lập ma trận trang mới

Liệt kê trang cố định, trang động (sự kiện, bài viết, album), URL, section, ảnh, nguồn nội dung, người xác nhận, trạng thái.

#### P00-T03 — Kiểm kê nội dung, ảnh và video website cũ

Phân loại giữ, viết lại, gộp, loại bỏ; ghi ngày xuất bản bài cũ; đánh giá ảnh dùng được/cần chỉnh/cần chụp lại; lập bảng thuật ngữ Việt–Anh (tên menu, không gian, loại sự kiện, trạng thái vé).

#### P00-T04 — Chuẩn hóa dữ liệu thương hiệu và liên hệ

Chốt tên thương hiệu (Red River Entertainment hay RedRiver Media), logo, tên pháp lý, địa chỉ, hotline, email; ghi nguồn
xác nhận.

#### P00-T05 — Chuẩn hóa không gian, dịch vụ, sự kiện và vé

Danh sách không gian và thông số, dịch vụ, sự kiện sắp tới/đã tổ chức, nghệ sĩ được công bố, hạng vé, giá, cách thanh
toán đang áp dụng.

#### P00-T06 — Lập bảng chuyển URL và danh sách dữ liệu chờ công ty

Ánh xạ URL cũ sang URL mới; danh sách dữ liệu thiếu, người phụ trách, quyền dùng logo/ảnh.

**Đầu ra phase:** Dữ liệu website cũ ngoài Git và chỉ dẫn; ma trận trang; kiểm kê tài sản; bảng URL cũ–mới; danh sách dữ
liệu chờ xác nhận.

**Tiêu chí kết thúc:**

- Mọi trang mới có dòng theo dõi và nguồn nội dung dự kiến.
- Không tự bịa sức chứa, giá vé, nghệ sĩ hoặc đối tác.
- Có đầu mối duyệt nội dung, thiết kế và danh sách phụ thuộc.

<a id="phase-1"></a>

### Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh

**Mục tiêu:** Chốt luồng sử dụng, bố cục và phần mở rộng thiết kế so với redriverco trước khi dựng.  
**Phụ thuộc:** Phase 0.

#### P01-T01 — Thiết kế hành trình truy cập

Mô tả các luồng Trang chủ → sự kiện → đặt chỗ; Không gian → liên hệ đặt không gian; Tin tức; Thư viện ảnh; Liên hệ.

#### P01-T02 — Dựng wireframe

Trang chủ, Giới thiệu, Tổng quan không gian, Trang không gian, Danh sách và Chi tiết sự kiện, form giữ chỗ, Tin tức, Album,
Liên hệ.

#### P01-T03 — Kế thừa design system redriverco và thêm biến thể nền tối

Sao chép token, font, component, header, footer, banner từ redriverco; định nghĩa nền tối, màu chữ và màu nhấn trên nền
tối, kiểm tra tương phản; thêm thẻ sự kiện, nhãn trạng thái vé, đồng hồ đếm ngược.

#### P01-T04 — Thiết kế Trang chủ và Chi tiết sự kiện

Desktop/mobile; đủ trạng thái vé (mục 3.5 kế hoạch website); trường hợp không có sự kiện sắp tới.

#### P01-T05 — Thiết kế Không gian, Liên hệ và form giữ chỗ

Trang không gian, trang Liên hệ với trường “Nhu cầu”, form giữ chỗ và trang xác nhận đơn với trạng thái lỗi/thành công.

#### P01-T06 — Đặc tả responsive, chuyển động và bản duyệt

Crop, điểm lấy nét, focus, hover, loading/rỗng/lỗi; chuẩn bị bản xem được, ghi góp ý và kết quả duyệt.

**Đầu ra phase:** Wireframe; token và component bổ sung; bản thiết kế desktop/mobile; ghi chép duyệt.

**Tiêu chí kết thúc:**

- Header, footer, chữ và lưới nhận ra ngay là cùng hệ thống với redriverco.
- Biến thể nền tối đạt tương phản WCAG AA.
- Có mobile và các trạng thái thiếu dữ liệu/lỗi; chữ tiếng Anh dài không vỡ bố cục; ghi rõ nội dung còn chờ duyệt.

<a id="phase-2"></a>

### Phase 2 — Khởi tạo Umbraco và chuẩn hóa môi trường

**Mục tiêu:** Có solution chạy được từ checkout sạch, cùng chuẩn công cụ với redriverco.  
**Phụ thuộc:** Phase 0; có thể thực hiện khi Phase 1 đang tiến hành.

#### P02-T01 — Kiểm tra và cấu hình SDK

Khóa .NET SDK và Node theo redriverco (`global.json`, `dotnet-tools.json`, `engines`).

#### P02-T02 — Khởi tạo solution Umbraco và project Ticketing

Tạo `RedRiver.Entertainment.sln` với Web, Core, Ticketing và test; quản lý phiên bản package tập trung như redriverco.

#### P02-T03 — Cấu hình SQL Server

Database development riêng; connection string ngoài mã nguồn; script cấp database như redriverco.

#### P02-T04 — Tách cấu hình các môi trường

Development, Staging, Production; cấu hình nhạy cảm không vào Git.

#### P02-T05 — Thiết lập format toàn dự án

Sao chép và chạy `.editorconfig`, Prettier, format Razor/PowerShell/SQL, lệnh `format` và `format:check`.

#### P02-T06 — Thiết lập build, kiểm tra và CI

Build assets esbuild, `npm run check`, test, workflow GitHub như redriverco.

#### P02-T07 — Xác minh chạy từ checkout sạch

Clone mới, chạy setup, build, test, mở website và Backoffice; viết `docs/van-hanh/dung-local.md`.

**Đầu ra phase:** Solution chạy được; công cụ format/check; CI; tài liệu dựng local.

**Tiêu chí kết thúc:**

- Checkout sạch setup/build/test/run đạt.
- Format và check đạt trên toàn bộ file đang quản lý.

<a id="phase-3"></a>

### Phase 3 — Mô hình nội dung, ngôn ngữ và quản trị

**Mục tiêu:** Cấu trúc CMS chính thức, có phiên bản trong uSync, phân quyền rõ.  
**Phụ thuộc:** Phase 2; cấu trúc đã chốt ở Phase 1.

#### P03-T01 — Tạo Document Types

Các trang và dữ liệu dùng chung theo mục 4.4 kế hoạch website, gồm Sự kiện với chế độ vé và liên kết vé ngoài.

#### P03-T02 — Tạo Compositions và Element Types

SEO, banner, liên hệ cuối trang; khối nội dung, nghệ sĩ, FAQ, tiện ích; giới hạn loại và số lượng khối.

#### P03-T03 — Tổ chức cây nội dung

Theo mục 4.5; node dữ liệu không sinh trang; chặn tạo sai loại con.

#### P03-T04 — Cấu hình ngôn ngữ

Việt–Anh như redriverco: `/vi`, `/en`, gốc tên miền chuyển về `/vi`, hai ngôn ngữ bắt buộc trước lần xuất bản đầu; Dictionary cho nhãn giao diện, nút, thông báo.

#### P03-T05 — Thiết lập quyền và quy trình duyệt

Quản trị viên, Người duyệt, Biên tập viên, Quản lý vé, Xem đơn vé; thông báo khi lưu gửi người duyệt.

#### P03-T06 — Đồng bộ schema và kiểm tra

uSync theo môi trường; dựng lại trên database trống; kiểm tra quyền và dữ liệu.

**Đầu ra phase:** Schema trong uSync; nhóm quyền; biên bản kiểm tra.

**Tiêu chí kết thúc:**

- Database trống dựng lại đủ cấu trúc từ uSync.
- Biên tập viên không xuất bản được và không thấy dữ liệu tư vấn, đơn vé.

<a id="phase-4"></a>

### Phase 4 — Giao diện chung và trang mẫu Sự kiện

**Mục tiêu:** Layout chung giống redriverco và một trang mẫu hoàn chỉnh từ CMS.  
**Phụ thuộc:** Phase 1, 2 và 3.

#### P04-T01 — Dựng layout dùng chung

Header (sao chép từ redriverco, đổi menu), footer, banner trang con, breadcrumb, trang 404.

#### P04-T02 — Dựng component tái sử dụng

Thẻ sự kiện, nhãn trạng thái vé, đồng hồ đếm ngược, thẻ tin, lưới ảnh, lightbox, khối nền tối.

#### P04-T03 — Hoàn thiện Chi tiết sự kiện từ CMS

Đủ section mục 3.4 kế hoạch website; khối vé hiển thị theo chế độ “Không bán vé” và “Liên kết ngoài” (đặt chỗ làm ở Phase 8).

#### P04-T04 — Xử lý thiếu dữ liệu

Ẩn section rỗng, ảnh thay thế, sự kiện đã qua tự chuyển trạng thái, đếm ngược tự ẩn.

#### P04-T05 — Kiểm tra luồng xuất bản

Sửa trong Backoffice phản ánh đúng trên trang ở cả hai ngôn ngữ; bộ chọn VI/EN mở đúng trang; bản nháp không lộ.

#### P04-T06 — Kiểm tra giao diện mẫu

360–1920px, bàn phím, so sánh header với redriverco; ảnh bằng chứng.

**Đầu ra phase:** Layout chung, component, trang Chi tiết sự kiện chạy từ CMS.

**Tiêu chí kết thúc:**

- Header hoạt động như redriverco trên desktop/mobile/bàn phím.
- Trang mẫu không vỡ khi thiếu dữ liệu.

<a id="phase-5"></a>

### Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ

**Mục tiêu:** Các trang giới thiệu chính chạy từ CMS.  
**Phụ thuộc:** Phase 4.

#### P05-T01 — Xây Trang chủ

Tám section theo mục 3.1 kế hoạch website; section tự ẩn khi thiếu dữ liệu.

#### P05-T02 — Xây Giới thiệu

Theo mục 3.2.

#### P05-T03 — Xây Tổng quan Không gian & Dịch vụ

Theo mục 3.3; bảng menu rộng của header đọc danh sách từ CMS.

#### P05-T04 — Xây trang không gian

Một mẫu cho Hội trường, Phòng VIP, Quầy bar, Thiết bị; nút liên hệ điền sẵn tên không gian.

#### P05-T05 — Kiểm tra nhóm trang giới thiệu

Responsive, bàn phím, thiếu dữ liệu, xuất bản; ảnh bằng chứng.

**Đầu ra phase:** Trang chủ, Giới thiệu, các trang không gian chạy từ CMS.

**Tiêu chí kết thúc:**

- Trang chủ không hiện toàn văn bài viết, không hiện đếm ngược đã qua.
- Mọi trang không gian dùng chung một mẫu, đủ trạng thái thiếu dữ liệu.

<a id="phase-6"></a>

### Phase 6 — Sự kiện, Tin tức và Thư viện ảnh

**Mục tiêu:** Nội dung động hoạt động đầy đủ.  
**Phụ thuộc:** Phase 4.

#### P06-T01 — Xây danh sách Sự kiện

Tab Sắp diễn ra/Đã tổ chức, lọc theo loại, phân trang, trạng thái lưu trong URL.

#### P06-T02 — Xây danh sách Tin tức

Bài nổi bật, lọc nhóm, tìm kiếm, phân trang.

#### P06-T03 — Xây bài viết chi tiết

Mục lục, sao chép liên kết, bài liên quan, liên kết sự kiện/không gian.

#### P06-T04 — Cấu hình Examine

Chỉ mục tin đã xuất bản, tiếng Việt có dấu và không dấu.

#### P06-T05 — Xây Thư viện ảnh

Danh sách album, album, lightbox, gắn album với sự kiện.

#### P06-T06 — Kiểm tra nội dung động

Sự kiện qua ngày tự chuyển tab; lọc, tìm, phân trang, nút quay lại; album rỗng.

**Đầu ra phase:** Sự kiện, Tin tức, Thư viện ảnh chạy từ CMS.

**Tiêu chí kết thúc:**

- Sự kiện chuyển “Đã tổ chức” đúng theo thời điểm kết thúc, múi giờ Asia/Bangkok.
- Tìm kiếm tin không lộ bản nháp.

<a id="phase-7"></a>

### Phase 7 — Liên hệ và form tư vấn

**Mục tiêu:** Tiếp nhận yêu cầu tư vấn đầy đủ, tái dùng module của redriverco.  
**Phụ thuộc:** Phase 3 và 4.

#### P07-T01 — Xây trang Liên hệ

Theo mục 3.8 kế hoạch website; bản đồ tải khi nhấn.

#### P07-T02 — Tạo endpoint POST /api/contact

Sao chép từ redriverco, đổi “Lĩnh vực” thành “Nhu cầu”, thêm ngày và số khách dự kiến.

#### P07-T03 — Kiểm tra và chống spam

Kiểm tra máy chủ, chống giả mạo, giới hạn tần suất, trường ẩn, mã chống gửi trùng.

#### P07-T04 — Tạo bảng, migration và hàng đợi email

Bảng tư vấn, bảng email chờ gửi dùng chung cho đặt vé, worker thử lại ba lần.

#### P07-T05 — Xây quản lý Tư vấn trong Backoffice

Xem, lọc, đổi trạng thái; nhóm quyền; cấu hình người nhận theo nhu cầu.

#### P07-T06 — Kiểm thử tích hợp tư vấn

Chỉ email, chỉ điện thoại, dữ liệu sai, gửi lặp, spam, lỗi SMTP.

**Đầu ra phase:** Trang Liên hệ, form, hàng đợi email, mục Tư vấn trong Backoffice.

**Tiêu chí kết thúc:**

- Lưu trước, gửi email sau; email lỗi không mất yêu cầu.
- Biên tập viên không xem được yêu cầu tư vấn.

<a id="phase-8"></a>

### Phase 8 — Module đặt vé bản khung

**Mục tiêu:** Khách giữ chỗ được trên trang sự kiện; nhân viên xử lý đơn ở `/quan-ly-ve`; không bán vượt.  
**Phụ thuộc:** Phase 6 (trang sự kiện) và Phase 7 (hàng đợi email).

#### P08-T01 — Thử xác thực khu quản lý bằng tài khoản Backoffice

Thử Area MVC `/quan-ly-ve` dùng đăng nhập và nhóm quyền Backoffice Umbraco 17; nếu không ổn định, chuyển phương án mục “Đặt
vé” trong Backoffice; ghi biên bản và quyết định.

#### P08-T02 — Mô hình dữ liệu và migration EF Core

Bảng `TicketEvents`, `TicketTiers`, `Bookings`, `BookingItems`, `BookingEvents` trong schema `ticketing`; migration chạy khi
khởi động và từ script deploy.

#### P08-T03 — Dịch vụ giữ chỗ chống bán vượt

Tính vé còn, tạo đơn trong giao dịch có khóa, kiểm tra thời gian mở bán, mã đơn, mã chống gửi trùng; test đặt đồng thời.

#### P08-T04 — Form đặt vé và trang xác nhận

Khối vé theo trạng thái, form giữ chỗ, tạm tính, trang xác nhận có token; chống spam như form tư vấn.

#### P08-T05 — Email xác nhận và thông báo

Email cho khách theo ngôn ngữ đặt (VI/EN) và cho người phụ trách (VI) qua hàng đợi dùng chung; mẫu email có mã đơn, chi tiết và hướng dẫn thanh toán.

#### P08-T06 — Xây khu quản lý `/quan-ly-ve`

Cấu hình bán vé và hạng vé, danh sách và chi tiết đơn, đổi trạng thái có lịch sử, xuất CSV, thống kê nhanh; phân quyền
Quản lý vé/Xem đơn vé.

#### P08-T07 — Kiểm thử tích hợp đặt vé

Hết vé, đặt đồng thời, ngoài giờ bán, sự kiện chưa xuất bản, giá sửa từ trình duyệt, gửi lặp, lỗi SMTP, phân quyền, dữ
liệu đơn không lộ qua URL đoán được.

**Đầu ra phase:** Project Ticketing, migration, form giữ chỗ, email, khu quản lý; biên bản kiểm thử.

**Tiêu chí kết thúc:**

- Không bán vượt khi đặt đồng thời (có test tự động).
- Đơn được lưu, gửi email, xử lý và xuất được.
- Project Ticketing không tham chiếu Umbraco.

<a id="phase-9"></a>

### Phase 9 — Nội dung thật, SEO và chuyển dữ liệu

**Mục tiêu:** Website đủ nội dung được duyệt, sẵn sàng lập chỉ mục.  
**Phụ thuộc:** Phase 5, 6, 7 và 8.  
**Bước chuẩn bị (người dùng chọn 21/12/2026):** trước khi có nội dung thật, dựng ở môi trường development một bộ nội dung
demo giống thật (chữ và ảnh đa dạng, VI/EN) để xem và duyệt giao diện. Bộ này thuộc P09-T01 và P09-T02, chỉ nằm trong
database development, không đưa lên staging hoặc production, không tính là nội dung thật, và bị xóa ở P09-T06. Địa điểm
dùng cho bộ demo: tầng 6 Sông Hồng Gamuda. Phần đặt vé của bộ demo (hạng vé, giá) làm sau Phase 8.

#### P09-T01 — Nhập nội dung

Trang cố định, không gian, sự kiện, bài cũ còn giá trị (giữ ngày xuất bản), album; tiếng Việt trước, sau đó bản dịch tiếng Anh đã hiệu đính.

#### P09-T02 — Hoàn thiện Media

Ảnh nén, chú thích, văn bản thay thế, điểm lấy nét.

#### P09-T03 — Hoàn thiện chính sách

Bảo mật (gồm dữ liệu đặt vé), điều khoản, chính sách hủy/đổi vé; công ty duyệt.

#### P09-T04 — Thiết lập SEO

Metadata, canonical, sitemap, robots, ảnh chia sẻ, JSON-LD Organization/BreadcrumbList/Article/Event.

#### P09-T05 — Chuyển URL cũ

301 theo bảng Phase 0; `/login` trả 410; kiểm tra từng URL.

#### P09-T06 — Dọn dữ liệu phát triển

Xóa nội dung mẫu, đơn thử, tư vấn thử, tài khoản thử.

**Đầu ra phase:** Nội dung thật, SEO, chuyển hướng, bản ứng viên phát hành.

**Tiêu chí kết thúc:**

- Không còn nội dung mẫu hoặc dữ liệu chưa xác nhận trên trang công khai.
- Mọi URL cũ có kết quả đúng bảng.

<a id="phase-10"></a>

### Phase 10 — Kiểm thử tổng thể và nghiệm thu

**Mục tiêu:** Bản phát hành đạt kiểm thử và được nghiệm thu.  
**Phụ thuộc:** Phase 9.

#### P10-T01 — Lập và chạy ma trận chức năng

Theo tiêu chuẩn hoàn thành mục 5.4 kế hoạch website, gồm luồng đặt vé và tư vấn.

#### P10-T02 — Kiểm tra responsive/trình duyệt

360, 390, 768, 1024, 1440, 1920px; Chrome, Edge, Firefox, Safari; zoom 200%; WCAG 2.2 AA.

#### P10-T03 — Đo và tối ưu hiệu năng

Lighthouse mobile ≥ 90 trên trang chính; LCP ≤ 2,5 giây, CLS ≤ 0,1, INP ≤ 200ms.

#### P10-T04 — Kiểm tra chất lượng mã và migration

Format/check, test, migration Umbraco và EF Core chạy trên database trống và database có dữ liệu.

#### P10-T05 — Diễn tập sao lưu và phục hồi

Database (gồm đơn vé) và Media; ghi thời gian phục hồi.

#### P10-T06 — Nghiệm thu và chốt release candidate

Phân loại tồn đọng, người dùng nghiệm thu, đóng gói bản phát hành.

**Đầu ra phase:** Biên bản kiểm thử, nghiệm thu và bản phát hành.

**Tiêu chí kết thúc:**

- Không còn lỗi chặn; tồn đọng có hướng xử lý.
- Người dùng nghiệm thu.

<a id="phase-11"></a>

### Phase 11 — Triển khai production, bàn giao và theo dõi

**Mục tiêu:** Website mới chạy trên tên miền thật, có bàn giao và theo dõi.  
**Phụ thuộc:** Phase 10.

#### P11-T01 — Chuẩn bị production

Site IIS riêng, SQL Server, SMTP, chứng chỉ HTTPS cho `redriver-entertainment.com.vn` có tự gia hạn; script deploy theo mẫu
redriverco.

#### P11-T02 — Diễn tập staging

Cài bản phát hành trên staging có bảo vệ truy cập, chạy smoke test.

#### P11-T03 — Chuyển website

Sao lưu website cũ, chuyển tên miền sang website mới.

#### P11-T04 — Smoke test tên miền thật

HTTPS, trang chính, chuyển hướng, form tư vấn, đặt chỗ thử rồi hủy, email.

#### P11-T05 — Chuẩn bị và xác minh rollback

Giữ bản trước; thử quay lại trên staging.

#### P11-T06 — Bàn giao và đào tạo

Tài liệu vận hành, hướng dẫn biên tập, đăng sự kiện, cấu hình vé, xử lý đơn và tư vấn.

#### P11-T07 — Theo dõi 7 ngày đầu và đóng triển khai

Lỗi, liên kết, email, đơn vé; báo cáo đóng.

**Đầu ra phase:** Website production, bộ bàn giao, báo cáo theo dõi.

**Tiêu chí kết thúc:**

- Website chạy trên tên miền thật với HTTPS hợp lệ.
- Bàn giao đủ và có báo cáo 7 ngày.

## 4. Các mốc bàn giao

| Mốc | Sau phase | Đầu ra cần xem được                                        |
| --- | --------- | ---------------------------------------------------------- |
| M1  | 0–1       | Dữ liệu cũ, ma trận nội dung, thiết kế và biến thể tối     |
| M2  | 2–3       | Umbraco, schema, phân quyền                                |
| M3  | 4         | Chi tiết sự kiện hoàn chỉnh từ CMS đến giao diện           |
| M4  | 5–6       | Trang chủ, Giới thiệu, Không gian, Sự kiện, Tin tức, Album |
| M5  | 7–8       | Tư vấn và đặt chỗ xuyên suốt                               |
| M6  | 9–10      | Nội dung thật, SEO, URL, kiểm thử và nghiệm thu            |
| M7  | 11        | Production, bàn giao và theo dõi 7 ngày                    |

## 5. Theo dõi và báo cáo

- Trước mỗi phase, đọc ba tài liệu, kiểm tra thực tế, rà checklist và chuyển trạng thái.
- Cập nhật nhật ký sau nhóm việc có kết quả và trước khi kết thúc mỗi phiên; phân biệt kiểm tra đã chạy/chưa chạy.
- Kết thúc phase phải đối chiếu task/tiêu chí, format/check, ghi báo cáo và gửi tóm tắt trong chat kèm link.
- Không xóa task bị hoãn/bỏ; ghi lý do, ảnh hưởng và hướng xử lý. Không tự đánh dấu phase khi thiếu nghiệm thu.
- Không yêu cầu xác nhận ở mọi phase; ghi rõ mốc cần duyệt nội dung/thiết kế hoặc quyết định ảnh hưởng lớn.
- Nhật ký là nguồn trạng thái thực tế; kế hoạch là nguồn phạm vi. Hướng dẫn bắt buộc nằm ở [AGENTS.md](AGENTS.md).

## 6. Giả định và giới hạn

- Công ty cung cấp dữ liệu, quyền công bố, người duyệt và hạ tầng trước mốc liên quan.
- Thiếu dữ liệu có thể tiếp tục component với dữ liệu thử nhưng không công bố trang bắt buộc chưa đủ nội dung.
- Bản đầu không phụ thuộc Umbraco Forms, workflow trả phí hoặc cổng thanh toán.
- Phần đặt vé đầy đủ (sơ đồ ghế, thanh toán, vé QR…) là yêu cầu bổ sung sau, ghi thành thay đổi phạm vi khi có.
- Mục tiêu hiệu năng/khả năng tiếp cận không tuyên bố đã đạt khi chưa đo.
- Bàn giao cuối gồm website, mã nguồn, dữ liệu, tài liệu và báo cáo đủ 12 phase.
