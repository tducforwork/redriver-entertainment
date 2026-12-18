# Nhật ký triển khai Red River Entertainment

## 1. Tổng quan mới nhất

- **Cập nhật:** 18/12/2026 (Asia/Bangkok, UTC+07:00). Khởi tạo bộ theo dõi: kế hoạch website, kế hoạch 12 phase, nhật ký, hướng dẫn và script đối soát.
- **Phase đang thực hiện:** Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu (bắt đầu 18/12/2026 13:44).
- **Task đang làm:** Chưa có; đã viết đặc tả và kế hoạch thực hiện Phase 0, chờ người dùng xem.
- **Kết quả mới nhất:** Bộ tài liệu khởi tạo theo khuôn dự án redriverco; 74 task, 12 phase.
- **Vấn đề ảnh hưởng tiến độ:** Website cũ hết hạn chứng chỉ HTTPS (cào qua http). Chưa chốt tên thương hiệu và danh sách không gian (tiếng Anh đã chốt: có, theo CR-001). Website cũ không có tiếng Anh, toàn bộ bản tiếng Anh phải viết mới.
- **Tiếp theo:** Người dùng xem [đặc tả Phase 0](docs/superpowers/specs/2026-12-18-phase-0-kiem-ke-design.md) và [kế hoạch thực hiện](docs/superpowers/plans/2026-12-18-phase-0-kiem-ke.md), trả lời câu hỏi mở mục 6 đặc tả; sau đó Task 1 (script kiểm tra) rồi P00-T01.
- **Nội dung cần người dùng xem:** [Kế hoạch website](KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md), [Kế hoạch triển khai](KE-HOACH-TRIEN-KHAI.md).
- **Hoàn thành website:** 0/74 task.

### Bảng tổng hợp

| Phase                                            | Trạng thái   | Task hoàn thành | Kết quả chính                | Tồn đọng                          |
| ------------------------------------------------ | ------------ | --------------: | ---------------------------- | --------------------------------- |
| 0 — Kiểm kê website cũ và chuẩn bị dữ liệu       | Đang làm     |             0/6 | Đặc tả và kế hoạch thực hiện | Chờ người dùng xem; chưa làm task |
| 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh    | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 2 — Khởi tạo Umbraco và chuẩn hóa môi trường     | Chưa bắt đầu |             0/7 | Chưa có                      | Chưa thực hiện                    |
| 3 — Mô hình nội dung, ngôn ngữ và quản trị       | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 4 — Giao diện chung và trang mẫu Sự kiện         | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ  | Chưa bắt đầu |             0/5 | Chưa có                      | Chưa thực hiện                    |
| 6 — Sự kiện, Tin tức và Thư viện ảnh             | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 7 — Liên hệ và form tư vấn                       | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 8 — Module đặt vé bản khung                      | Chưa bắt đầu |             0/7 | Chưa có                      | Chưa thực hiện                    |
| 9 — Nội dung thật, SEO và chuyển dữ liệu         | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 10 — Kiểm thử tổng thể và nghiệm thu             | Chưa bắt đầu |             0/6 | Chưa có                      | Chưa thực hiện                    |
| 11 — Triển khai production, bàn giao và theo dõi | Chưa bắt đầu |             0/7 | Chưa có                      | Chưa thực hiện                    |

## 2. Quy tắc cập nhật và đối soát

### Trạng thái và nguồn dữ liệu

- Task: Chưa làm, Đang làm, Hoàn thành, Bị chặn hoặc Không áp dụng.
- Phase: Chưa bắt đầu, Đang làm, Bị chặn, Hoàn thành kỹ thuật — chờ nội dung/duyệt hoặc Hoàn thành.
- Checklist chi tiết bên dưới là nguồn trạng thái task. Bảng tổng hợp phải cập nhật cùng lúc.
- Chỉ [x] khi task có trạng thái Hoàn thành, kết quả và bằng chứng. Không áp dụng vẫn [ ], có lý do và ảnh hưởng.
- Bộ đếm là số task Hoàn thành/tổng task baseline hiện tại; không tính Không áp dụng là đã làm, không dùng phần trăm ước đoán.
- Phase chỉ Hoàn thành khi mọi task bắt buộc đạt; task Không áp dụng phải có lý do hợp lệ.
- Mã task giữ ổn định. Thêm/hoãn/bỏ task phải ghi thay đổi phạm vi; không xóa lịch sử.
- Dùng thời gian Asia/Bangkok (UTC+07:00); không ghi thời gian tương lai như một sự kiện đã xảy ra.

### Trước và trong khi làm

1. Đọc kế hoạch yêu cầu, kế hoạch phase và nhật ký; kiểm tra mã nguồn trước khi tiếp tục.
2. Rà checklist/mục tiêu/tiêu chí, xác nhận phụ thuộc rồi chuyển phase và task sang Đang làm.
3. Sau nhóm việc có kết quả, cập nhật task, bảng tổng hợp và thêm nhật ký phiên.
4. Ghi ngay lỗi/phụ thuộc; phân biệt đã kiểm tra với chưa chạy hoặc không chạy được.
5. Format mọi file thay đổi, xem diff và chạy kiểm tra phù hợp; ghi kết quả thực tế.
6. Trước khi kết thúc phiên, ghi task xong/dở, tồn đọng và bước tiếp theo đủ cụ thể.

### Kết thúc phase

1. Đối chiếu task và tiêu chí trong kế hoạch phase.
2. Kiểm tra bắt buộc, format và cập nhật bằng chứng.
3. Cập nhật bảng tổng hợp và trạng thái phase.
4. Ghi báo cáo theo mẫu ở cuối file; không viết lại lịch sử đã báo cáo, đính chính bằng mục mới có ngày giờ.
5. Báo trong chat: Đã làm → Đạt được → Đã kiểm tra → Còn thiếu → Xem tại → Tiếp theo.
6. Tiếp tục công việc độc lập đã được ủy quyền; không tự tạo bước xin duyệt ở mọi phase.

### Bằng chứng và bảo mật

| Nhóm               | Bằng chứng                                                 |
| ------------------ | ---------------------------------------------------------- |
| Thiết kế/giao diện | Ảnh desktop/mobile hoặc bản xem thử                        |
| Chức năng/CMS      | Bước kiểm tra và kết quả, thay đổi CMS phản ánh trên trang |
| Backend/đặt vé     | Lệnh/test tích hợp và kết quả thực tế                      |
| Format/build       | Lệnh đã chạy, kết quả và thời điểm                         |

Không ghi mật khẩu, connection string, SMTP, dữ liệu khách hoặc đơn vé thật vào nhật ký và bằng chứng.

### Lệnh đối soát tiến độ

Chạy `node scripts/check-tracking.mjs` từ thư mục dự án sau mỗi lần cập nhật bộ theo dõi. Script kiểm tra mã task, checklist, trạng thái, bộ đếm, liên kết tài liệu và bằng chứng bắt buộc khi đánh dấu hoàn thành; người thực hiện vẫn phải kiểm tra tính đúng đắn của bằng chứng.

## 3. Checklist và kết quả theo phase

<a id="phase-0"></a>

### Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu

**Trạng thái:** Đang làm.  
**Bắt đầu:** 18/12/2026 13:44 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Có đủ dữ liệu website cũ, ma trận trang mới, danh sách dữ liệu công ty cần cung cấp.  
**Phụ thuộc:** Không.  
**Tiêu chí:** [Xem kế hoạch Phase 0](KE-HOACH-TRIEN-KHAI.md#phase-0).

- [ ] **P00-T01 — Cào và lưu dữ liệu website cũ**
  - Công việc: Dùng công cụ `C:\asp\redriver-cong-cu-cao` cào `redriver-entertainment.com.vn` qua http (HTTPS hết hạn): HTML, chữ, ảnh,
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P00-T02 — Lập ma trận trang mới**
  - Công việc: Liệt kê trang cố định, trang động (sự kiện, bài viết, album), URL, section, ảnh, nguồn nội dung, người xác nhận, trạng thái.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P00-T03 — Kiểm kê nội dung, ảnh và video website cũ**
  - Công việc: Phân loại giữ, viết lại, gộp, loại bỏ; ghi ngày xuất bản bài cũ; đánh giá ảnh dùng được/cần chỉnh/cần chụp lại; lập bảng thuật ngữ Việt–Anh (tên menu, không gian, loại sự kiện, trạng thái vé).
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P00-T04 — Chuẩn hóa dữ liệu thương hiệu và liên hệ**
  - Công việc: Chốt tên thương hiệu (Red River Entertainment hay RedRiver Media), logo, tên pháp lý, địa chỉ, hotline, email; ghi nguồn
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P00-T05 — Chuẩn hóa không gian, dịch vụ, sự kiện và vé**
  - Công việc: Danh sách không gian và thông số, dịch vụ, sự kiện sắp tới/đã tổ chức, nghệ sĩ được công bố, hạng vé, giá, cách thanh
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P00-T06 — Lập bảng chuyển URL và danh sách dữ liệu chờ công ty**
  - Công việc: Ánh xạ URL cũ sang URL mới; danh sách dữ liệu thiếu, người phụ trách, quyền dùng logo/ảnh.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-1"></a>

### Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Chốt luồng sử dụng, bố cục và phần mở rộng thiết kế so với redriverco trước khi dựng.  
**Phụ thuộc:** Phase 0.  
**Tiêu chí:** [Xem kế hoạch Phase 1](KE-HOACH-TRIEN-KHAI.md#phase-1).

- [ ] **P01-T01 — Thiết kế hành trình truy cập**
  - Công việc: Mô tả các luồng Trang chủ → sự kiện → đặt chỗ; Không gian → liên hệ đặt không gian; Tin tức; Thư viện ảnh; Liên hệ.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P01-T02 — Dựng wireframe**
  - Công việc: Trang chủ, Giới thiệu, Tổng quan không gian, Trang không gian, Danh sách và Chi tiết sự kiện, form giữ chỗ, Tin tức, Album,
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P01-T03 — Kế thừa design system redriverco và thêm biến thể nền tối**
  - Công việc: Sao chép token, font, component, header, footer, banner từ redriverco; định nghĩa nền tối, màu chữ và màu nhấn trên nền
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P01-T04 — Thiết kế Trang chủ và Chi tiết sự kiện**
  - Công việc: Desktop/mobile; đủ trạng thái vé (mục 3.5 kế hoạch website); trường hợp không có sự kiện sắp tới.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P01-T05 — Thiết kế Không gian, Liên hệ và form giữ chỗ**
  - Công việc: Trang không gian, trang Liên hệ với trường “Nhu cầu”, form giữ chỗ và trang xác nhận đơn với trạng thái lỗi/thành công.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P01-T06 — Đặc tả responsive, chuyển động và bản duyệt**
  - Công việc: Crop, điểm lấy nét, focus, hover, loading/rỗng/lỗi; chuẩn bị bản xem được, ghi góp ý và kết quả duyệt.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-2"></a>

### Phase 2 — Khởi tạo Umbraco và chuẩn hóa môi trường

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Có solution chạy được từ checkout sạch, cùng chuẩn công cụ với redriverco.  
**Phụ thuộc:** Phase 0; có thể thực hiện khi Phase 1 đang tiến hành.  
**Tiêu chí:** [Xem kế hoạch Phase 2](KE-HOACH-TRIEN-KHAI.md#phase-2).

- [ ] **P02-T01 — Kiểm tra và cấu hình SDK**
  - Công việc: Khóa .NET SDK và Node theo redriverco (`global.json`, `dotnet-tools.json`, `engines`).
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T02 — Khởi tạo solution Umbraco và project Ticketing**
  - Công việc: Tạo `RedRiver.Entertainment.sln` với Web, Core, Ticketing và test; quản lý phiên bản package tập trung như redriverco.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T03 — Cấu hình SQL Server**
  - Công việc: Database development riêng; connection string ngoài mã nguồn; script cấp database như redriverco.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T04 — Tách cấu hình các môi trường**
  - Công việc: Development, Staging, Production; cấu hình nhạy cảm không vào Git.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T05 — Thiết lập format toàn dự án**
  - Công việc: Sao chép và chạy `.editorconfig`, Prettier, format Razor/PowerShell/SQL, lệnh `format` và `format:check`.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T06 — Thiết lập build, kiểm tra và CI**
  - Công việc: Build assets esbuild, `npm run check`, test, workflow GitHub như redriverco.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P02-T07 — Xác minh chạy từ checkout sạch**
  - Công việc: Clone mới, chạy setup, build, test, mở website và Backoffice; viết `docs/van-hanh/dung-local.md`.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-3"></a>

### Phase 3 — Mô hình nội dung, ngôn ngữ và quản trị

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Cấu trúc CMS chính thức, có phiên bản trong uSync, phân quyền rõ.  
**Phụ thuộc:** Phase 2; cấu trúc đã chốt ở Phase 1.  
**Tiêu chí:** [Xem kế hoạch Phase 3](KE-HOACH-TRIEN-KHAI.md#phase-3).

- [ ] **P03-T01 — Tạo Document Types**
  - Công việc: Các trang và dữ liệu dùng chung theo mục 4.4 kế hoạch website, gồm Sự kiện với chế độ vé và liên kết vé ngoài.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P03-T02 — Tạo Compositions và Element Types**
  - Công việc: SEO, banner, liên hệ cuối trang; khối nội dung, nghệ sĩ, FAQ, tiện ích; giới hạn loại và số lượng khối.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P03-T03 — Tổ chức cây nội dung**
  - Công việc: Theo mục 4.5; node dữ liệu không sinh trang; chặn tạo sai loại con.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P03-T04 — Cấu hình ngôn ngữ**
  - Công việc: Việt–Anh như redriverco: `/vi`, `/en`, gốc tên miền chuyển về `/vi`, hai ngôn ngữ bắt buộc trước lần xuất bản đầu; Dictionary cho nhãn giao diện, nút, thông báo.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P03-T05 — Thiết lập quyền và quy trình duyệt**
  - Công việc: Quản trị viên, Người duyệt, Biên tập viên, Quản lý vé, Xem đơn vé; thông báo khi lưu gửi người duyệt.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P03-T06 — Đồng bộ schema và kiểm tra**
  - Công việc: uSync theo môi trường; dựng lại trên database trống; kiểm tra quyền và dữ liệu.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-4"></a>

### Phase 4 — Giao diện chung và trang mẫu Sự kiện

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Layout chung giống redriverco và một trang mẫu hoàn chỉnh từ CMS.  
**Phụ thuộc:** Phase 1, 2 và 3.  
**Tiêu chí:** [Xem kế hoạch Phase 4](KE-HOACH-TRIEN-KHAI.md#phase-4).

- [ ] **P04-T01 — Dựng layout dùng chung**
  - Công việc: Header (sao chép từ redriverco, đổi menu), footer, banner trang con, breadcrumb, trang 404.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P04-T02 — Dựng component tái sử dụng**
  - Công việc: Thẻ sự kiện, nhãn trạng thái vé, đồng hồ đếm ngược, thẻ tin, lưới ảnh, lightbox, khối nền tối.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P04-T03 — Hoàn thiện Chi tiết sự kiện từ CMS**
  - Công việc: Đủ section mục 3.4 kế hoạch website; khối vé hiển thị theo chế độ “Không bán vé” và “Liên kết ngoài” (đặt chỗ làm ở Phase 8).
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P04-T04 — Xử lý thiếu dữ liệu**
  - Công việc: Ẩn section rỗng, ảnh thay thế, sự kiện đã qua tự chuyển trạng thái, đếm ngược tự ẩn.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P04-T05 — Kiểm tra luồng xuất bản**
  - Công việc: Sửa trong Backoffice phản ánh đúng trên trang ở cả hai ngôn ngữ; bộ chọn VI/EN mở đúng trang; bản nháp không lộ.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P04-T06 — Kiểm tra giao diện mẫu**
  - Công việc: 360–1920px, bàn phím, so sánh header với redriverco; ảnh bằng chứng.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-5"></a>

### Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Các trang giới thiệu chính chạy từ CMS.  
**Phụ thuộc:** Phase 4.  
**Tiêu chí:** [Xem kế hoạch Phase 5](KE-HOACH-TRIEN-KHAI.md#phase-5).

- [ ] **P05-T01 — Xây Trang chủ**
  - Công việc: Tám section theo mục 3.1 kế hoạch website; section tự ẩn khi thiếu dữ liệu.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P05-T02 — Xây Giới thiệu**
  - Công việc: Theo mục 3.2.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P05-T03 — Xây Tổng quan Không gian & Dịch vụ**
  - Công việc: Theo mục 3.3; bảng menu rộng của header đọc danh sách từ CMS.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P05-T04 — Xây trang không gian**
  - Công việc: Một mẫu cho Hội trường, Phòng VIP, Quầy bar, Thiết bị; nút liên hệ điền sẵn tên không gian.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P05-T05 — Kiểm tra nhóm trang giới thiệu**
  - Công việc: Responsive, bàn phím, thiếu dữ liệu, xuất bản; ảnh bằng chứng.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-6"></a>

### Phase 6 — Sự kiện, Tin tức và Thư viện ảnh

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Nội dung động hoạt động đầy đủ.  
**Phụ thuộc:** Phase 4.  
**Tiêu chí:** [Xem kế hoạch Phase 6](KE-HOACH-TRIEN-KHAI.md#phase-6).

- [ ] **P06-T01 — Xây danh sách Sự kiện**
  - Công việc: Tab Sắp diễn ra/Đã tổ chức, lọc theo loại, phân trang, trạng thái lưu trong URL.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P06-T02 — Xây danh sách Tin tức**
  - Công việc: Bài nổi bật, lọc nhóm, tìm kiếm, phân trang.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P06-T03 — Xây bài viết chi tiết**
  - Công việc: Mục lục, sao chép liên kết, bài liên quan, liên kết sự kiện/không gian.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P06-T04 — Cấu hình Examine**
  - Công việc: Chỉ mục tin đã xuất bản, tiếng Việt có dấu và không dấu.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P06-T05 — Xây Thư viện ảnh**
  - Công việc: Danh sách album, album, lightbox, gắn album với sự kiện.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P06-T06 — Kiểm tra nội dung động**
  - Công việc: Sự kiện qua ngày tự chuyển tab; lọc, tìm, phân trang, nút quay lại; album rỗng.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-7"></a>

### Phase 7 — Liên hệ và form tư vấn

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Tiếp nhận yêu cầu tư vấn đầy đủ, tái dùng module của redriverco.  
**Phụ thuộc:** Phase 3 và 4.  
**Tiêu chí:** [Xem kế hoạch Phase 7](KE-HOACH-TRIEN-KHAI.md#phase-7).

- [ ] **P07-T01 — Xây trang Liên hệ**
  - Công việc: Theo mục 3.8 kế hoạch website; bản đồ tải khi nhấn.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P07-T02 — Tạo endpoint POST /api/contact**
  - Công việc: Sao chép từ redriverco, đổi “Lĩnh vực” thành “Nhu cầu”, thêm ngày và số khách dự kiến.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P07-T03 — Kiểm tra và chống spam**
  - Công việc: Kiểm tra máy chủ, chống giả mạo, giới hạn tần suất, trường ẩn, mã chống gửi trùng.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P07-T04 — Tạo bảng, migration và hàng đợi email**
  - Công việc: Bảng tư vấn, bảng email chờ gửi dùng chung cho đặt vé, worker thử lại ba lần.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P07-T05 — Xây quản lý Tư vấn trong Backoffice**
  - Công việc: Xem, lọc, đổi trạng thái; nhóm quyền; cấu hình người nhận theo nhu cầu.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P07-T06 — Kiểm thử tích hợp tư vấn**
  - Công việc: Chỉ email, chỉ điện thoại, dữ liệu sai, gửi lặp, spam, lỗi SMTP.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-8"></a>

### Phase 8 — Module đặt vé bản khung

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Khách giữ chỗ được trên trang sự kiện; nhân viên xử lý đơn ở `/quan-ly-ve`; không bán vượt.  
**Phụ thuộc:** Phase 6 (trang sự kiện) và Phase 7 (hàng đợi email).  
**Tiêu chí:** [Xem kế hoạch Phase 8](KE-HOACH-TRIEN-KHAI.md#phase-8).

- [ ] **P08-T01 — Thử xác thực khu quản lý bằng tài khoản Backoffice**
  - Công việc: Thử Area MVC `/quan-ly-ve` dùng đăng nhập và nhóm quyền Backoffice Umbraco 17; nếu không ổn định, chuyển phương án mục “Đặt
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T02 — Mô hình dữ liệu và migration EF Core**
  - Công việc: Bảng `TicketEvents`, `TicketTiers`, `Bookings`, `BookingItems`, `BookingEvents` trong schema `ticketing`; migration chạy khi
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T03 — Dịch vụ giữ chỗ chống bán vượt**
  - Công việc: Tính vé còn, tạo đơn trong giao dịch có khóa, kiểm tra thời gian mở bán, mã đơn, mã chống gửi trùng; test đặt đồng thời.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T04 — Form đặt vé và trang xác nhận**
  - Công việc: Khối vé theo trạng thái, form giữ chỗ, tạm tính, trang xác nhận có token; chống spam như form tư vấn.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T05 — Email xác nhận và thông báo**
  - Công việc: Email cho khách theo ngôn ngữ đặt (VI/EN) và cho người phụ trách (VI) qua hàng đợi dùng chung; mẫu email có mã đơn, chi tiết và hướng dẫn thanh toán.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T06 — Xây khu quản lý `/quan-ly-ve`**
  - Công việc: Cấu hình bán vé và hạng vé, danh sách và chi tiết đơn, đổi trạng thái có lịch sử, xuất CSV, thống kê nhanh; phân quyền
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P08-T07 — Kiểm thử tích hợp đặt vé**
  - Công việc: Hết vé, đặt đồng thời, ngoài giờ bán, sự kiện chưa xuất bản, giá sửa từ trình duyệt, gửi lặp, lỗi SMTP, phân quyền, dữ
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-9"></a>

### Phase 9 — Nội dung thật, SEO và chuyển dữ liệu

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Website đủ nội dung được duyệt, sẵn sàng lập chỉ mục.  
**Phụ thuộc:** Phase 5, 6, 7 và 8.  
**Tiêu chí:** [Xem kế hoạch Phase 9](KE-HOACH-TRIEN-KHAI.md#phase-9).

- [ ] **P09-T01 — Nhập nội dung**
  - Công việc: Trang cố định, không gian, sự kiện, bài cũ còn giá trị (giữ ngày xuất bản), album; tiếng Việt trước, sau đó bản dịch tiếng Anh đã hiệu đính.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P09-T02 — Hoàn thiện Media**
  - Công việc: Ảnh nén, chú thích, văn bản thay thế, điểm lấy nét.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P09-T03 — Hoàn thiện chính sách**
  - Công việc: Bảo mật (gồm dữ liệu đặt vé), điều khoản, chính sách hủy/đổi vé; công ty duyệt.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P09-T04 — Thiết lập SEO**
  - Công việc: Metadata, canonical, sitemap, robots, ảnh chia sẻ, JSON-LD Organization/BreadcrumbList/Article/Event.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P09-T05 — Chuyển URL cũ**
  - Công việc: 301 theo bảng Phase 0; `/login` trả 410; kiểm tra từng URL.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P09-T06 — Dọn dữ liệu phát triển**
  - Công việc: Xóa nội dung mẫu, đơn thử, tư vấn thử, tài khoản thử.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-10"></a>

### Phase 10 — Kiểm thử tổng thể và nghiệm thu

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Bản phát hành đạt kiểm thử và được nghiệm thu.  
**Phụ thuộc:** Phase 9.  
**Tiêu chí:** [Xem kế hoạch Phase 10](KE-HOACH-TRIEN-KHAI.md#phase-10).

- [ ] **P10-T01 — Lập và chạy ma trận chức năng**
  - Công việc: Theo tiêu chuẩn hoàn thành mục 5.4 kế hoạch website, gồm luồng đặt vé và tư vấn.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P10-T02 — Kiểm tra responsive/trình duyệt**
  - Công việc: 360, 390, 768, 1024, 1440, 1920px; Chrome, Edge, Firefox, Safari; zoom 200%; WCAG 2.2 AA.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P10-T03 — Đo và tối ưu hiệu năng**
  - Công việc: Lighthouse mobile ≥ 90 trên trang chính; LCP ≤ 2,5 giây, CLS ≤ 0,1, INP ≤ 200ms.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P10-T04 — Kiểm tra chất lượng mã và migration**
  - Công việc: Format/check, test, migration Umbraco và EF Core chạy trên database trống và database có dữ liệu.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P10-T05 — Diễn tập sao lưu và phục hồi**
  - Công việc: Database (gồm đơn vé) và Media; ghi thời gian phục hồi.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P10-T06 — Nghiệm thu và chốt release candidate**
  - Công việc: Phân loại tồn đọng, người dùng nghiệm thu, đóng gói bản phát hành.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

<a id="phase-11"></a>

### Phase 11 — Triển khai production, bàn giao và theo dõi

**Trạng thái:** Chưa bắt đầu.  
**Bắt đầu:** Chưa có.  
**Kết thúc:** Chưa có.  
**Mục tiêu:** Website mới chạy trên tên miền thật, có bàn giao và theo dõi.  
**Phụ thuộc:** Phase 10.  
**Tiêu chí:** [Xem kế hoạch Phase 11](KE-HOACH-TRIEN-KHAI.md#phase-11).

- [ ] **P11-T01 — Chuẩn bị production**
  - Công việc: Site IIS riêng, SQL Server, SMTP, chứng chỉ HTTPS cho `redriver-entertainment.com.vn` có tự gia hạn; script deploy theo mẫu
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T02 — Diễn tập staging**
  - Công việc: Cài bản phát hành trên staging có bảo vệ truy cập, chạy smoke test.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T03 — Chuyển website**
  - Công việc: Sao lưu website cũ, chuyển tên miền sang website mới.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T04 — Smoke test tên miền thật**
  - Công việc: HTTPS, trang chính, chuyển hướng, form tư vấn, đặt chỗ thử rồi hủy, email.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T05 — Chuẩn bị và xác minh rollback**
  - Công việc: Giữ bản trước; thử quay lại trên staging.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T06 — Bàn giao và đào tạo**
  - Công việc: Tài liệu vận hành, hướng dẫn biên tập, đăng sự kiện, cấu hình vé, xử lý đơn và tư vấn.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.
- [ ] **P11-T07 — Theo dõi 7 ngày đầu và đóng triển khai**
  - Công việc: Lỗi, liên kết, email, đơn vé; báo cáo đóng.
  - Trạng thái: Chưa làm.
  - Kết quả: Chưa có.
  - Bằng chứng: Chưa có.
  - Tồn đọng: Chưa thực hiện.

## 4. Nhật ký các phiên làm việc

### 18/12/2026 (Asia/Bangkok, UTC+07:00) — INIT-001 — Khởi tạo cơ chế theo dõi

**Phân loại:** Thiết lập tài liệu, không phải task hoàn thành của Phase 0–11.

**Công việc thực hiện:**

- Khảo sát website cũ `redriver-entertainment.com.vn` (Trang chủ, Dịch vụ, Đặt vé) qua trình duyệt; HTTPS hết hạn nên đọc qua http.
- Đọc bộ tài liệu gốc của redriverco (`AGENTS.md`, kế hoạch website, kế hoạch 12 phase, nhật ký, `scripts/check-tracking.mjs`) và giữ cùng khuôn.
- Viết kế hoạch website, kế hoạch 74 task trong 12 phase, nhật ký, hướng dẫn; sao chép cấu hình format và script đối soát từ redriverco.

**Quyết định của người dùng trong chat 18/12/2026:** làm lai Umbraco + MVC; header giống redriverco, menu khác; giữ khung 12 phase như redriverco; đặt vé chỉ làm bản khung.

**Mặc định tạm, chờ chốt:** chỉ tiếng Việt (sẵn sàng bật tiếng Anh); tên thương hiệu; danh sách không gian.

**File/thành phần:**

- [Kế hoạch website](KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md).
- [Kế hoạch phase](KE-HOACH-TRIEN-KHAI.md).
- [Hướng dẫn](AGENTS.md).
- [Script đối soát](scripts/check-tracking.mjs).

**Kiểm tra đã chạy:** `node scripts/check-tracking.mjs` — Đạt: 12 phase, 74 task, 0 hoàn thành. `npx prettier --check .`
(Prettier 3.6.2) — Đạt cho toàn bộ tài liệu và script.  
**Chưa chạy:** Build/test website vì chưa có mã nguồn.  
**Tiếp theo:** P00-T01.

### 18/12/2026 11:48:12 (Asia/Bangkok, UTC+07:00) — CR-001 — Thêm tiếng Anh từ bản đầu

**Phân loại:** Thay đổi phạm vi theo yêu cầu người dùng trong chat; không phải task hoàn thành.

**Công việc thực hiện:**

- Người dùng chốt website có cả tiếng Anh. Thay mặc định tạm “chỉ tiếng Việt” ở INIT-001 (mục trên giữ nguyên làm lịch sử).
- Cập nhật kế hoạch website: mục 2.2 (`/vi`, `/en`, gốc chuyển về `/vi`), 2.3 (bộ chọn VI/EN hiện trên header), 3.5 (email theo ngôn ngữ), 4.1, 4.4 (Language Variants), 4.7 (hạng vé, hướng dẫn thanh toán VI/EN; đơn lưu ngôn ngữ; endpoint có tiền tố ngôn ngữ), 4.9 (`hreflang`, 301 về `/vi/…`), 5.3, 5.4 và mặc định đã chốt.
- Cập nhật kế hoạch phase, không đổi mã task: P00-T03, P03-T04, P04-T05, P08-T05, P09-T01, phạm vi mục 1 và tiêu chí Phase 1; checklist tương ứng trong nhật ký.

**Ảnh hưởng:** Baseline giữ 74 task, 12 phase. Khối lượng nội dung tăng: website cũ không có tiếng Anh, toàn bộ bản tiếng Anh viết mới; cần người dịch/hiệu đính.

**Kiểm tra đã chạy:** `node scripts/check-tracking.mjs` và `npx prettier --check .` — kết quả ghi ở commit của thay đổi này.  
**Tiếp theo:** P00-T01.

### 18/12/2026 13:44 (Asia/Bangkok, UTC+07:00) — Phase 0 — Bắt đầu, viết đặc tả và kế hoạch thực hiện

**Phân loại:** Chuẩn bị phase; chưa task nào hoàn thành.

**Công việc thực hiện:**

- Rà phụ thuộc Phase 0 (không có) và checklist P00-T01 → P00-T06; chuyển Phase 0 sang Đang làm.
- Kiểm tra thực tế: công cụ `C:\asp\redriver-cong-cu-cao` đã cào RE ngày 03/12/2026 cho redriverco (13 trang, 3 URL lỗi, 3 URL bỏ qua, gồm trang đặt vé chưa lưu); `crawl.mjs` gắn cứng ba website nên không chạy riêng RE được.
- Viết [đặc tả Phase 0](docs/superpowers/specs/2026-12-18-phase-0-kiem-ke-design.md): dùng lại bản 03/12 và cào bổ sung trang đặt vé/trang mới, 8 tài liệu `docs/phase-0/`, định dạng bảng cố định, quy tắc không bịa và không chép dữ liệu cá nhân, script `check-phase-0`, tiêu chí từng task.
- Viết [kế hoạch thực hiện](docs/superpowers/plans/2026-12-18-phase-0-kiem-ke.md): 8 task (script kiểm tra, T01, T03, T04, T05, T02, T06, kết thúc phase).

**Kiểm tra đã chạy:** `node scripts/check-tracking.mjs`, `npx prettier --check .` — kết quả ghi ở cuối phiên trong chat.  
**Chưa chạy:** Chưa cào, chưa viết script; chờ người dùng xem đặc tả.  
**Tồn đọng:** Câu hỏi mở mục 6 đặc tả (đầu mối duyệt; dùng lại bản cào 03/12 hay cào lại; thông tin công ty đã có).  
**Tiếp theo:** Task 1 của kế hoạch thực hiện, rồi P00-T01.

## 5. Mẫu nhật ký và báo cáo (chưa phải kết quả thực tế)

### Mẫu phiên làm việc

Thời điểm: [ngày giờ, UTC+07:00].  
Task: [mã và tên].

- Công việc thực hiện: [thao tác].
- Kết quả đạt được: [hành vi/đầu ra].
- File/thành phần thay đổi: [link].
- Kiểm tra đã chạy: [lệnh/thao tác, kết quả, bằng chứng].
- Kiểm tra chưa chạy: [nội dung và lý do].
- Format: [phạm vi, lệnh/công cụ và kết quả].
- Tồn đọng: [phần chưa đạt].
- Tiếp theo: [task/bước cụ thể].

### Mẫu báo cáo kết thúc Phase X — [Tên phase]

- Thời gian bắt đầu: [thời điểm].
- Thời gian kết thúc: [thời điểm].
- Trạng thái: [thực tế].

**Công việc đã hoàn thành:** [các mã task; chỉ đánh dấu khi có bằng chứng].

**Kết quả đạt được:** [những gì có thể xem hoặc sử dụng].

| Nội dung kiểm tra | Cách kiểm tra   | Kết quả                       | Bằng chứng     |
| ----------------- | --------------- | ----------------------------- | -------------- |
| [Nội dung]        | [Lệnh/thao tác] | [Đạt/Không đạt/Chưa kiểm tra] | [Link/kết quả] |

**Đối chiếu tiêu chí hoàn thành:** [từng tiêu chí đạt/chưa đạt].

| Task chưa hoàn thành    | Phần thiếu   | Lý do   | Xử lý tiếp  |
| ----------------------- | ------------ | ------- | ----------- |
| [Mã task hoặc Không có] | [Phần thiếu] | [Lý do] | [Bước tiếp] |

**Thay đổi so với kế hoạch:** [Không có hoặc thay đổi và ảnh hưởng].  
**Nội dung cần người dùng xem:** [link].  
**Bước tiếp theo:** [phase/task và phụ thuộc].

## 6. Lịch sử thay đổi phạm vi và kết luận

| Thời điểm                                     | Thay đổi                                                                             | Ảnh hưởng baseline              | Lý do/nguồn                                  |
| --------------------------------------------- | ------------------------------------------------------------------------------------ | ------------------------------- | -------------------------------------------- |
| 18/12/2026 (Asia/Bangkok, UTC+07:00)          | Khởi tạo theo dõi                                                                    | 74 task, 12 phase; 0 hoàn thành | Người dùng yêu cầu làm theo khuôn redriverco |
| 18/12/2026 11:48:12 (Asia/Bangkok, UTC+07:00) | Thêm tiếng Anh từ bản đầu (CR-001): URL `/vi`, `/en`, nội dung và email hai ngôn ngữ | Không đổi baseline 74 task      | Yêu cầu người dùng trong chat 18/12/2026     |
