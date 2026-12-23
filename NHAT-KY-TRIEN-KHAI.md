# Nhật ký triển khai Red River Entertainment

## 1. Tổng quan mới nhất

- **Cập nhật:** 23/12/2026 (Asia/Bangkok, UTC+07:00). Phase 10 xong phần kỹ thuật, chờ người dùng duyệt nghiệm thu (nhánh `phase-10`, chưa đẩy); Phase 9 xong phần kỹ thuật, chờ công ty giao nội dung thật.
- **Phase đang thực hiện:** Phase 10 Hoàn thành kỹ thuật — chờ nội dung/duyệt (22/12/2026; T01 đến T06 hoàn thành kỹ thuật). Phase 9 Hoàn thành kỹ thuật — chờ nội dung/duyệt (nhánh `phase-9`, chưa đẩy). Phase 8 đã duyệt, đã đẩy `phase-8`. Phase 7 Hoàn thành kỹ thuật — chờ nội dung/duyệt. Phase 5 và 6 đã duyệt (pull request 3 chưa gộp). Phase 1–4 Hoàn thành; Phase 0 giữ Bị chặn chờ đầu mối duyệt (P00-T06) và công ty xác nhận dữ liệu (P00-T04, T05).
- **Task đang làm:** Không có task đang chạy; P10-T01 đến T06 hoàn thành kỹ thuật — chờ nội dung/duyệt (ô duyệt nghiệm thu để trống).
- **Kết quả mới nhất:** Ma trận chức năng, e2e 4 trình duyệt, responsive, WCAG 2.2 AA tự động, Lighthouse 12/12 trang đạt, migration và sao lưu diễn tập đạt ở dev; sổ tồn đọng, biên bản nghiệm thu và gói RC dựng xong, **1 dòng Không đạt (nội dung mẫu, chờ công ty)**; xem [báo cáo Phase 10](#bao-cao-phase-10). Trước đó: [báo cáo Phase 9](#bao-cao-phase-9).
- **Vấn đề ảnh hưởng tiến độ:** Tên thương hiệu, địa điểm (68 Lê Văn Lương hay tầng 6 Sông Hồng Gamuda), sức chứa (700/800) mâu thuẫn; không có sự kiện, đối tác, giá vé thật (dữ liệu cũ là demo); chưa có đầu mối duyệt. Website cũ không có tiếng Anh.
- **Tiếp theo:** người dùng duyệt Phase 10 ([biên bản nghiệm thu](docs/phase-10/bien-ban-nghiem-thu.md), quyết định tag `rc-1`, chọn tồn đọng chuyển Phase 11); đưa `phase-5` đến `phase-10` vào `main`; công ty giao nội dung thật, ảnh và chính sách đã duyệt ([danh sách dữ liệu chờ](docs/phase-0/chuyen-url-va-du-lieu-cho.md)); Phase 11 ở phiên riêng sau khi người dùng duyệt.
- **Nội dung cần người dùng xem:** [Bộ duyệt Phase 1](docs/phase-1/README.md), [bộ mẫu bấm được](docs/phase-1/prototype/index.html); [chuyển URL và dữ liệu chờ](docs/phase-0/chuyen-url-va-du-lieu-cho.md).
- **Hoàn thành website:** 37/74 task.

### Bảng tổng hợp

| Phase                                            | Trạng thái                               | Task hoàn thành | Kết quả chính                                                                                                                                   | Tồn đọng                                      |
| ------------------------------------------------ | ---------------------------------------- | --------------: | ----------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------- |
| 0 — Kiểm kê website cũ và chuẩn bị dữ liệu       | Bị chặn                                  |             3/6 | Dữ liệu cũ, kiểm kê, ma trận, bảng URL, 29 mục dữ liệu chờ                                                                                      | T04, T05 chờ công ty; T06 chờ đầu mối duyệt   |
| 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh    | Hoàn thành                               |             6/6 | Bộ mẫu 16 màn hình VI/EN, 5 tài liệu thiết kế, kiểm tra đạt                                                                                     | Logo, ảnh, nội dung thật chờ công ty          |
| 2 — Khởi tạo Umbraco và chuẩn hóa môi trường     | Hoàn thành                               |             7/7 | Solution, script, format, build, CI, hướng dẫn local                                                                                            | Không có                                      |
| 3 — Mô hình nội dung, ngôn ngữ và quản trị       | Hoàn thành                               |             6/6 | Cấu trúc CMS, ngôn ngữ, quyền, uSync                                                                                                            | Không có                                      |
| 4 — Giao diện chung và trang mẫu Sự kiện         | Hoàn thành                               |             6/6 | Giao diện chung, trang Chi tiết sự kiện                                                                                                         | Không có                                      |
| 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ  | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             0/5 | Bốn loại trang giới thiệu chạy từ CMS                                                                                                           | Nội dung thật; chờ người dùng duyệt           |
| 6 — Sự kiện, Tin tức và Thư viện ảnh             | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             0/6 | Danh sách Sự kiện, Tin tức, bài viết, Thư viện chạy từ CMS                                                                                      | Nội dung thật; chờ người dùng duyệt           |
| 7 — Liên hệ và form tư vấn                       | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             0/6 | Form tư vấn, hàng đợi email, mục Tư vấn trong Backoffice                                                                                        | Số hotline, SMTP thật; chờ người dùng duyệt   |
| 8 — Module đặt vé bản khung                      | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             7/7 | Phương án A cho khu quản lý; schema `ticketing` và migration                                                                                    | Chưa làm T03–T07                              |
| 9 — Nội dung thật, SEO và chuyển dữ liệu         | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             2/6 | Chuyển URL (T05), SEO (T04) xong; demo, ảnh, chính sách nháp                                                                                    | Nội dung thật, ảnh, chính sách duyệt; T06 xóa |
| 10 — Kiểm thử tổng thể và nghiệm thu             | Hoàn thành kỹ thuật — chờ nội dung/duyệt |             0/6 | T01–T06 đã làm; ma trận, e2e, responsive, truy cập, hiệu năng, migration, sao lưu đạt ở dev; sổ tồn đọng, biên bản nghiệm thu, gói RC dựng xong | Chờ người dùng duyệt nghiệm thu               |
| 11 — Triển khai production, bàn giao và theo dõi | Chưa bắt đầu                             |             0/7 | Chưa có                                                                                                                                         | Chưa thực hiện                                |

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

**Trạng thái:** Bị chặn.  
**Bắt đầu:** 18/12/2026 13:44 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** Kỹ thuật 18/12/2026 14:22 (Asia/Bangkok, UTC+07:00); chờ duyệt.  
**Mục tiêu:** Có đủ dữ liệu website cũ, ma trận trang mới, danh sách dữ liệu công ty cần cung cấp.  
**Phụ thuộc:** Không.  
**Tiêu chí:** [Xem kế hoạch Phase 0](KE-HOACH-TRIEN-KHAI.md#phase-0).

- [x] **P00-T01 — Cào và lưu dữ liệu website cũ**
  - Công việc: Dùng công cụ `C:\asp\redriver-cong-cu-cao` cào `redriver-entertainment.com.vn` qua http (HTTPS hết hạn): HTML, chữ, ảnh,
  - Trạng thái: Hoàn thành.
  - Kết quả: Dữ liệu ngoài Git ở `C:\asp\redriver-entertainment-du-lieu-cu` (trích phần RE của bản cào 03/12/2026: 13 trang, 3 URL lỗi, 3 URL bỏ qua, 59 ảnh; bổ sung 18/12: kiểm tra lại URL, HTML trang Đặt vé và Đăng nhập bằng GET; `url-cu.txt` 19 URL). Chỉ dẫn [du-lieu-website-cu.md](docs/phase-0/du-lieu-website-cu.md).
  - Bằng chứng: `kiem-tra-lai-18-12.txt` (13 URL của 03/12 vẫn 200, 3 URL lỗi cũ vẫn lỗi, 8 bài; thêm `/intro/dat-ve.ticket`, `/login` 200 và `/page/dat-ve.ticket` 500); `node scripts/check-phase-0.mjs --url-list …\url-cu.txt` ĐẠT 18/12 14:20; quét dữ liệu cá nhân 0 kết quả.
  - Tồn đọng: Không cào lại toàn bộ (website không đổi); cào lại phần RE nếu website cũ đổi trước Phase 9.
- [x] **P00-T02 — Lập ma trận trang mới**
  - Công việc: Liệt kê trang cố định, trang động (sự kiện, bài viết, album), URL, section, ảnh, nguồn nội dung, người xác nhận, trạng thái.
  - Trạng thái: Hoàn thành.
  - Kết quả: [Ma trận trang](docs/phase-0/ma-tran-trang.md): 13 trang cố định × 2 ngôn ngữ (gồm 4 trang không gian, slug đề xuất), 3 loại trang động, 5 trang hệ thống; section, ảnh, nguồn nội dung, người xác nhận (theo vai trò), trạng thái.
  - Bằng chứng: `check-phase-0` ĐẠT: cột URL phủ đủ 13 đường dẫn kế hoạch website 2.2.
  - Tồn đọng: Người xác nhận mới là vai trò, chưa có tên (DL-27, đầu mối duyệt); slug không gian chờ DL-10.
- [x] **P00-T03 — Kiểm kê nội dung, ảnh và video website cũ**
  - Công việc: Phân loại giữ, viết lại, gộp, loại bỏ; ghi ngày xuất bản bài cũ; đánh giá ảnh dùng được/cần chỉnh/cần chụp lại; lập bảng thuật ngữ Việt–Anh (tên menu, không gian, loại sự kiện, trạng thái vé).
  - Trạng thái: Hoàn thành.
  - Kết quả: [Kiểm kê](docs/phase-0/kiem-ke-website-cu.md) mục 1–3: 14 phát hiện, phân loại 19 URL cũ (8 bài mẫu cùng ngày nhập 20/02/2025, đề xuất loại), ảnh theo mức A/B/C/D (59 file, 15 mức A, liệt kê số từng mức), 1 video YouTube (chỉ ID), bản EN có sẵn bên redriverco, bảng thuật ngữ Việt–Anh 36 mục.
  - Bằng chứng: `check-phase-0` ĐẠT: thuật ngữ đủ 6 mục menu, 5 trạng thái vé, cột tiếng Anh không trống; đọc lại không thấy tên người.
  - Tồn đọng: Thuật ngữ là đề xuất, chờ người hiệu đính (DL-26); quyền dùng ảnh chờ DL-23.
- [ ] **P00-T04 — Chuẩn hóa dữ liệu thương hiệu và liên hệ**
  - Công việc: Chốt tên thương hiệu (Red River Entertainment hay RedRiver Media), logo, tên pháp lý, địa chỉ, hotline, email; ghi nguồn
  - Trạng thái: Bị chặn.
  - Kết quả: Bảng thương hiệu và liên hệ ở [kiểm kê](docs/phase-0/kiem-ke-website-cu.md) mục 4: 9 trường, mỗi trường có giá trị website cũ, hồ sơ redriverco và việc cần công ty xác nhận.
  - Bằng chứng: Bảng đã lập; chưa có xác nhận của công ty.
  - Tồn đọng: Chờ công ty: DL-01 → DL-09 (tên thương hiệu, logo, pháp nhân, địa điểm mâu thuẫn, hotline, email, giờ, mạng xã hội, tên miền).
- [ ] **P00-T05 — Chuẩn hóa không gian, dịch vụ, sự kiện và vé**
  - Công việc: Danh sách không gian và thông số, dịch vụ, sự kiện sắp tới/đã tổ chức, nghệ sĩ được công bố, hạng vé, giá, cách thanh
  - Trạng thái: Bị chặn.
  - Kết quả: [Kiểm kê](docs/phase-0/kiem-ke-website-cu.md) mục 5: 4 không gian đề xuất và phần thiếu, dịch vụ, sự kiện (không có sự kiện thật), vé (giá Tier 1–3C và sơ đồ ghế Wells Fargo Center là demo, không nhập).
  - Bằng chứng: Bảng đã lập; chưa có xác nhận của công ty.
  - Tồn đọng: Chờ công ty: DL-10 → DL-19 (danh sách không gian, sức chứa 700/800, VIP, bar, thiết bị, dịch vụ, sự kiện, nghệ sĩ, hạng vé và thanh toán).
- [ ] **P00-T06 — Lập bảng chuyển URL và danh sách dữ liệu chờ công ty**
  - Công việc: Ánh xạ URL cũ sang URL mới; danh sách dữ liệu thiếu, người phụ trách, quyền dùng logo/ảnh.
  - Trạng thái: Bị chặn.
  - Kết quả: [Chuyển URL và dữ liệu chờ](docs/phase-0/chuyen-url-va-du-lieu-cho.md): 19 URL cũ (18 × 301 về `/vi/…`, `/login` 410), 29 mục dữ liệu chờ DL-01 → DL-29 có hạn cần theo phase, bảng đầu mối duyệt 4 hạng mục.
  - Bằng chứng: `node scripts/check-phase-0.mjs --only chuyen-url-va-du-lieu-cho.md --url-list …\url-cu.txt` ĐẠT 18/12 14:20 (đủ 19/19 URL).
  - Tồn đọng: Đầu mối duyệt chưa có tên (người dùng chưa nêu); người phụ trách các mục DL “Chưa giao”.

<a id="phase-1"></a>

### Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh

**Trạng thái:** Hoàn thành.  
**Bắt đầu:** 18/12/2026 14:57 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** Kỹ thuật 19/12/2026 08:36 (Asia/Bangkok, UTC+07:00); người dùng duyệt 19/12/2026 08:41.  
**Mục tiêu:** Chốt luồng sử dụng, bố cục và phần mở rộng thiết kế so với redriverco trước khi dựng.  
**Phụ thuộc:** Phase 0.  
**Tiêu chí:** [Xem kế hoạch Phase 1](KE-HOACH-TRIEN-KHAI.md#phase-1).

- [x] **P01-T01 — Thiết kế hành trình truy cập**
  - Công việc: Mô tả các luồng Trang chủ → sự kiện → đặt chỗ; Không gian → liên hệ đặt không gian; Tin tức; Thư viện ảnh; Liên hệ.
  - Trạng thái: Hoàn thành.
  - Kết quả: [Hành trình truy cập](docs/phase-1/luong-truy-cap.md): năm luồng, sơ đồ, nhánh thiếu dữ liệu, bảng tham số sang trang Liên hệ.
  - Bằng chứng: Commit 4a16fc5; `check-design` ĐẠT (liên kết nội bộ đều có thật).
  - Tồn đọng: Tham số `need`, `topic` chốt lại ở Phase 7.
- [x] **P01-T02 — Dựng wireframe**
  - Công việc: Trang chủ, Giới thiệu, Tổng quan không gian, Trang không gian, Danh sách và Chi tiết sự kiện, form giữ chỗ, Tin tức, Album,
  - Trạng thái: Hoàn thành.
  - Kết quả: [Wireframe](docs/phase-1/wireframe.md) desktop/mobile cho M01–M15 và khung dùng chung.
  - Bằng chứng: Commit 287d23f; đính chính dòng mobile của Không gian & Dịch vụ 19/12.
  - Tồn đọng: Không có.
- [x] **P01-T03 — Kế thừa design system redriverco và thêm biến thể nền tối**
  - Công việc: Sao chép token, font, component, header, footer, banner từ redriverco; định nghĩa nền tối, màu chữ và màu nhấn trên nền
  - Trạng thái: Hoàn thành.
  - Kết quả: Chép nguyên văn 49 file Frontend redriverco (commit `d8fdd6e`, [nguồn kế thừa](docs/phase-1/nguon-ke-thua.md)); token nền tối, component sự kiện, vé, đếm ngược ([design system](docs/phase-1/design-system.md)).
  - Bằng chứng: `npm run check:design` ĐẠT 19/12: 60 token, 34 cặp tương phản; ảnh đối chiếu header trong `docs/phase-1/anh/`.
  - Tồn đọng: Logo riêng chờ DL-01, DL-02; chữ trên ảnh đo tương phản lại với ảnh thật.
- [x] **P01-T04 — Thiết kế Trang chủ và Chi tiết sự kiện**
  - Công việc: Desktop/mobile; đủ trạng thái vé (mục 3.5 kế hoạch website); trường hợp không có sự kiện sắp tới.
  - Trạng thái: Hoàn thành.
  - Kết quả: [M01](docs/phase-1/prototype/trang-chu.html), [M02](docs/phase-1/prototype/su-kien-chi-tiet.html) desktop/mobile, VI/EN, sáu trạng thái vé, trường hợp không có sự kiện.
  - Bằng chứng: Người dùng duyệt 19/12/2026 08:41; commit 642c0d4; ảnh trong [README](docs/phase-1/README.md); test đếm ngược đạt.
  - Tồn đọng: Không có.
- [x] **P01-T05 — Thiết kế Không gian, Liên hệ và form giữ chỗ**
  - Công việc: Trang không gian, trang Liên hệ với trường “Nhu cầu”, form giữ chỗ và trang xác nhận đơn với trạng thái lỗi/thành công.
  - Trạng thái: Hoàn thành.
  - Kết quả: [M03](docs/phase-1/prototype/dat-cho.html), [M04](docs/phase-1/prototype/xac-nhan-don.html), [M05](docs/phase-1/prototype/khong-gian.html), [M06](docs/phase-1/prototype/khong-gian-chi-tiet.html), [M07](docs/phase-1/prototype/lien-he.html) với trạng thái lỗi/thành công.
  - Bằng chứng: Người dùng duyệt 19/12/2026 08:41; commit ec0c7ab; kiểm tra thao tác trên Chrome 19/12; test số vé, tổng tiền, điền sẵn đạt.
  - Tồn đọng: M06 dùng một mẫu cho bốn không gian.
- [x] **P01-T06 — Đặc tả responsive, chuyển động và bản duyệt**
  - Công việc: Crop, điểm lấy nét, focus, hover, loading/rỗng/lỗi; chuẩn bị bản xem được, ghi góp ý và kết quả duyệt.
  - Trạng thái: Hoàn thành.
  - Kết quả: [Đặc tả responsive](docs/phase-1/dac-ta-responsive.md), [bộ duyệt](docs/phase-1/README.md), [lịch sử bản duyệt](docs/phase-1/lich-su-ban-duyet.md).
  - Bằng chứng: Người dùng duyệt 19/12/2026 08:41; commit a0659c1; [đo tràn ngang](docs/phase-1/anh/kiem-tra-tran-ngang.json) 320/320 ngày 19/12.
  - Tồn đọng: Không có.

<a id="phase-2"></a>

### Phase 2 — Khởi tạo Umbraco và chuẩn hóa môi trường

**Trạng thái:** Hoàn thành.  
**Bắt đầu:** 19/12/2026 09:36 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 19/12/2026 09:56 (Asia/Bangkok, UTC+07:00).  
**Mục tiêu:** Có solution chạy được từ checkout sạch, cùng chuẩn công cụ với redriverco.  
**Phụ thuộc:** Phase 0; có thể thực hiện khi Phase 1 đang tiến hành.  
**Tiêu chí:** [Xem kế hoạch Phase 2](KE-HOACH-TRIEN-KHAI.md#phase-2). [Spec](docs/superpowers/specs/2026-12-19-phase-2-nen-tang-design.md), [plan](docs/superpowers/plans/2026-12-19-phase-2-nen-tang.md).

- [x] **P02-T01 — Kiểm tra và cấu hình SDK**
  - Công việc: Khóa .NET SDK và Node theo redriverco (`global.json`, `dotnet-tools.json`, `engines`).
  - Trạng thái: Hoàn thành.
  - Kết quả: `global.json` (SDK 10.0.404), `dotnet-tools.json`, `Directory.*.props`, `scripts/Initialize-Environment.ps1`; `engines` Node đã có sẵn.
  - Bằng chứng: `dotnet --version` = 10.0.404; `dotnet test` 5/5 ngày 19/12/2026.
  - Tồn đọng: Không có.
- [x] **P02-T02 — Khởi tạo solution Umbraco và project Ticketing**
  - Công việc: Tạo `RedRiver.Entertainment.sln` với Web, Core, Ticketing và test; quản lý phiên bản package tập trung như redriverco.
  - Trạng thái: Hoàn thành.
  - Kết quả: Solution có Web, Core, Ticketing và hai project test; package quản lý tập trung.
  - Bằng chứng: Build Release 0 cảnh báo; `dotnet test` 6/6; website chạy ở 5180.
  - Tồn đọng: Không có.
- [x] **P02-T03 — Cấu hình SQL Server**
  - Công việc: Database development riêng; connection string ngoài mã nguồn; script cấp database như redriverco.
  - Trạng thái: Hoàn thành.
  - Kết quả: Database `RedRiverEntDev`; chuỗi kết nối, tài khoản, khóa HMAC trong user secrets; script chạy. Sửa lỗi go-sqlcmd với `(localdb)`.
  - Bằng chứng: `verify-development.ps1` PASS; chạy lại script khởi tạo giữ nguyên 8 khóa và database (19/12/2026).
  - Tồn đọng: Không có.
- [x] **P02-T04 — Tách cấu hình các môi trường**
  - Công việc: Development, Staging, Production; cấu hình nhạy cảm không vào Git.
  - Trạng thái: Hoàn thành.
  - Kết quả: `appsettings` chung, Development, Staging, Production; bí mật ngoài Git.
  - Bằng chứng: Development chặn lập chỉ mục (`verify-development.ps1`); `git status` không có file bị Umbraco sửa.
  - Tồn đọng: Staging và Production chưa chạy thử; kiểm ở Phase 11.
- [x] **P02-T05 — Thiết lập format toàn dự án**
  - Công việc: Sao chép và chạy `.editorconfig`, Prettier, format Razor/PowerShell/SQL, lệnh `format` và `format:check`.
  - Trạng thái: Hoàn thành.
  - Kết quả: `.editorconfig`, Prettier, `format`/`format:check` cho C#, Razor, CSS/TS/JSON/Markdown, XML, SQL, PowerShell; lint Razor.
  - Bằng chứng: `npm run format:check` exit 0, `npm run test:scripts` 63/63, `check:design`, `check:phase-0` đạt (19/12/2026).
  - Tồn đọng: Không có.
- [x] **P02-T06 — Thiết lập build, kiểm tra và CI**
  - Công việc: Build assets esbuild, `npm run check`, test, workflow GitHub như redriverco.
  - Trạng thái: Hoàn thành.
  - Kết quả: esbuild assets, `npm run check`, `build.ps1`, workflow `.github/workflows/build.yml`.
  - Bằng chứng: [Lượt CI xanh](https://github.com/tducforwork/redriver-entertainment/actions/runs/50434352788) trên commit `7db5e89` ngày 19/12/2026; `./build.ps1` đạt trên máy.
  - Tồn đọng: CI chạy hai lần khi nhánh có PR (Minor, hoãn).
- [x] **P02-T07 — Xác minh chạy từ checkout sạch**
  - Công việc: Clone mới, chạy setup, build, test, mở website và Backoffice; viết `docs/van-hanh/dung-local.md`.
  - Trạng thái: Hoàn thành.
  - Kết quả: [Hướng dẫn dựng local](docs/van-hanh/dung-local.md); clone mới chạy setup, database trống `RedRiverEntClean`, build, website, Backoffice.
  - Bằng chứng: 19/12/2026: `build.ps1` đạt trong bản clone (commit `73295ea`), `verify-development.ps1` PASS, `git status` sạch; mở trang đăng nhập và trang trống trên trình duyệt.
  - Tồn đọng: Clone từ máy local, dùng chung cache NuGet/npm và SDK đã cài; chưa thử trên máy mới.

<a id="phase-3"></a>

### Phase 3 — Mô hình nội dung, ngôn ngữ và quản trị

**Trạng thái:** Hoàn thành.  
**Bắt đầu:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Mục tiêu:** Cấu trúc CMS chính thức, có phiên bản trong uSync, phân quyền rõ.  
**Phụ thuộc:** Phase 2; cấu trúc đã chốt ở Phase 1.  
**Tiêu chí:** [Xem kế hoạch Phase 3](KE-HOACH-TRIEN-KHAI.md#phase-3).

- [x] **P03-T01 — Tạo Document Types**
  - Công việc: Các trang và dữ liệu dùng chung theo mục 4.4 kế hoạch website, gồm Sự kiện với chế độ vé và liên kết vé ngoài.
  - Trạng thái: Hoàn thành.
  - Kết quả: Loại trang, loại dữ liệu, model; luật chặn xuất bản.
  - Bằng chứng: [Đối chiếu section](docs/phase-3/doi-chieu-section.md); test .NET; biên bản mục 3.
  - Tồn đọng: Không.
- [x] **P03-T02 — Tạo Compositions và Element Types**
  - Công việc: SEO, banner, liên hệ cuối trang; khối nội dung, nghệ sĩ, FAQ, tiện ích; giới hạn loại và số lượng khối.
  - Trạng thái: Hoàn thành.
  - Kết quả: 4 phần ghép, 7 loại khối, Data Type giới hạn số khối.
  - Bằng chứng: Chạy script lần hai tạo 0 mục; `check:usync` đạt.
  - Tồn đọng: Khối `blockImageText` chưa trang nào dùng.
- [x] **P03-T03 — Tổ chức cây nội dung**
  - Công việc: Theo mục 4.5; node dữ liệu không sinh trang; chặn tạo sai loại con.
  - Trạng thái: Hoàn thành.
  - Kết quả: Cây trang mẫu bằng `scripts/seed-noi-dung.mjs`; chặn sai loại con.
  - Bằng chứng: Test script; chạy lần hai tạo 0 node; [biên bản](docs/phase-3/bien-ban-kiem-tra.md) mục 5.
  - Tồn đọng: Không.
- [x] **P03-T04 — Cấu hình ngôn ngữ**
  - Công việc: Việt–Anh như redriverco: `/vi`, `/en`, gốc tên miền chuyển về `/vi`, hai ngôn ngữ bắt buộc trước lần xuất bản đầu; Dictionary cho nhãn giao diện, nút, thông báo.
  - Trạng thái: Hoàn thành.
  - Kết quả: `vi-VN`, `en-US` bắt buộc; `/vi`, `/en`; `/` chuyển `/vi/`; Dictionary 115 nhãn.
  - Bằng chứng: `verify-development.ps1` PASS; biên bản mục 2a.
  - Tồn đọng: Xem trang theo `/vi`, `/en` chờ template (Phase 4).
- [x] **P03-T05 — Thiết lập quyền và quy trình duyệt**
  - Công việc: Quản trị viên, Người duyệt, Biên tập viên, Quản lý vé, Xem đơn vé; thông báo khi lưu gửi người duyệt.
  - Trạng thái: Hoàn thành.
  - Kết quả: Bốn nhóm quyền; khóa Cấu hình website; thông báo cho người duyệt.
  - Bằng chứng: [Ma trận quyền](docs/phase-3/ma-tran-quyen.md).
  - Tồn đọng: Kiểm quyền với dữ liệu tư vấn, đơn vé ở Phase 7, 8.
- [x] **P03-T06 — Đồng bộ schema và kiểm tra**
  - Công việc: uSync theo môi trường; dựng lại trên database trống; kiểm tra quyền và dữ liệu.
  - Trạng thái: Hoàn thành.
  - Kết quả: uSync; database trống dựng lại đủ; nhập lại 0 thay đổi.
  - Bằng chứng: [Biên bản](docs/phase-3/bien-ban-kiem-tra.md) mục 1, 1b, 7; [CI trên pull request 1](https://github.com/tducforwork/redriver-entertainment/pull/1) đạt.
  - Tồn đọng: Không.

<a id="phase-4"></a>

### Phase 4 — Giao diện chung và trang mẫu Sự kiện

**Trạng thái:** Hoàn thành.  
**Bắt đầu:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Mục tiêu:** Layout chung giống redriverco và một trang mẫu hoàn chỉnh từ CMS.  
**Phụ thuộc:** Phase 1, 2 và 3.  
**Tiêu chí:** [Xem kế hoạch Phase 4](KE-HOACH-TRIEN-KHAI.md#phase-4).

- [x] **P04-T01 — Dựng layout dùng chung**
  - Công việc: Header (sao chép từ redriverco, đổi menu), footer, banner trang con, breadcrumb, trang 404.
  - Trạng thái: Hoàn thành.
  - Kết quả: Layout, header, footer, banner trang con, breadcrumb, 404 hai ngôn ngữ; 12 template.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Không.
- [x] **P04-T02 — Dựng component tái sử dụng**
  - Công việc: Thẻ sự kiện, nhãn trạng thái vé, đồng hồ đếm ngược, thẻ tin, lưới ảnh, lightbox, khối nền tối.
  - Trạng thái: Hoàn thành.
  - Kết quả: Thẻ sự kiện, nhãn vé, đếm ngược, thẻ tin, lưới ảnh, video, lightbox; trang xem thử ở Development.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Không.
- [x] **P04-T03 — Hoàn thiện Chi tiết sự kiện từ CMS**
  - Công việc: Đủ section mục 3.4 kế hoạch website; khối vé hiển thị theo chế độ “Không bán vé” và “Liên kết ngoài” (đặt chỗ làm ở Phase 8).
  - Trạng thái: Hoàn thành.
  - Kết quả: Chi tiết sự kiện từ CMS theo mục 3.4; khối vé cho Không bán vé, Liên kết ngoài.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Đặt chỗ trên website hiện nút Liên hệ đến Phase 8.
- [x] **P04-T04 — Xử lý thiếu dữ liệu**
  - Công việc: Ẩn section rỗng, ảnh thay thế, sự kiện đã qua tự chuyển trạng thái, đếm ngược tự ẩn.
  - Trạng thái: Hoàn thành.
  - Kết quả: Phần rỗng và nội dung đã gỡ thì ẩn; sự kiện đã qua tự đổi trạng thái.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Không.
- [x] **P04-T05 — Kiểm tra luồng xuất bản**
  - Công việc: Sửa trong Backoffice phản ánh đúng trên trang ở cả hai ngôn ngữ; bộ chọn VI/EN mở đúng trang; bản nháp không lộ.
  - Trạng thái: Hoàn thành.
  - Kết quả: Nháp không lộ, xem trước đúng template, xuất bản đổi cả hai ngôn ngữ.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Thử qua Management API.
- [x] **P04-T06 — Kiểm tra giao diện mẫu**
  - Công việc: 360–1920px, bàn phím, so sánh header với redriverco; ảnh bằng chứng.
  - Trạng thái: Hoàn thành.
  - Kết quả: Không tràn ngang 360–1920px; bàn phím đạt; ảnh bằng chứng.
  - Bằng chứng: [Biên bản](docs/phase-4/bien-ban-kiem-tra.md).
  - Tồn đọng: Chưa thử điện thoại thật, trình đọc màn hình.

<a id="phase-5"></a>

### Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 19/12/2026 (phần kỹ thuật).  
**Mục tiêu:** Các trang giới thiệu chính chạy từ CMS.  
**Phụ thuộc:** Phase 4.  
**Tiêu chí:** [Xem kế hoạch Phase 5](KE-HOACH-TRIEN-KHAI.md#phase-5).

- [ ] **P05-T01 — Xây Trang chủ**
  - Công việc: Tám section theo mục 3.1 kế hoạch website; section tự ẩn khi thiếu dữ liệu.
  - Trạng thái: Đang làm.
  - Kết quả: Trang chủ tám section từ CMS, section thiếu dữ liệu tự ẩn; video mở đầu tùy chọn.
  - Bằng chứng: [Biên bản Phase 5](docs/phase-5/bien-ban-kiem-tra.md).
  - Tồn đọng: Video, ảnh, đối tác thật (DL-04, 07, 11–15).
- [ ] **P05-T02 — Xây Giới thiệu**
  - Công việc: Theo mục 3.2.
  - Trạng thái: Đang làm.
  - Kết quả: Trang Giới thiệu theo mục 3.2, liên kết Red River Corporation.
  - Bằng chứng: [Biên bản Phase 5](docs/phase-5/bien-ban-kiem-tra.md).
  - Tồn đọng: Lời giới thiệu, số liệu, đối tác thật.
- [ ] **P05-T03 — Xây Tổng quan Không gian & Dịch vụ**
  - Công việc: Theo mục 3.3; bảng menu rộng của header đọc danh sách từ CMS.
  - Trạng thái: Đang làm.
  - Kết quả: Trang tổng quan liệt kê không gian và dịch vụ từ CMS.
  - Bằng chứng: [Biên bản Phase 5](docs/phase-5/bien-ban-kiem-tra.md).
  - Tồn đọng: Ảnh và mô tả thật.
- [ ] **P05-T04 — Xây trang không gian**
  - Công việc: Một mẫu cho Hội trường, Phòng VIP, Quầy bar, Thiết bị; nút liên hệ điền sẵn tên không gian.
  - Trạng thái: Đang làm.
  - Kết quả: Một mẫu trang cho bốn không gian; nút liên hệ kèm tên không gian; thư viện ảnh, hộp xem ảnh.
  - Bằng chứng: [Biên bản Phase 5](docs/phase-5/bien-ban-kiem-tra.md).
  - Tồn đọng: Thông số, ảnh thật.
- [ ] **P05-T05 — Kiểm tra nhóm trang giới thiệu**
  - Công việc: Responsive, bàn phím, thiếu dữ liệu, xuất bản; ảnh bằng chứng.
  - Trạng thái: Đang làm.
  - Kết quả: Kiểm tra sáu cỡ màn hình, bàn phím, thiếu dữ liệu, xuất bản; đã sửa lỗi tìm thấy.
  - Bằng chứng: [Biên bản Phase 5](docs/phase-5/bien-ban-kiem-tra.md).
  - Tồn đọng: Thiết bị thật, trình đọc màn hình ở Phase 10; CI chưa chạy.

<a id="phase-6"></a>

### Phase 6 — Sự kiện, Tin tức và Thư viện ảnh

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 19/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 21/12/2026 (phần kỹ thuật).  
**Mục tiêu:** Nội dung động hoạt động đầy đủ.  
**Phụ thuộc:** Phase 4.  
**Tiêu chí:** [Xem kế hoạch Phase 6](KE-HOACH-TRIEN-KHAI.md#phase-6).

- [ ] **P06-T01 — Xây danh sách Sự kiện**
  - Công việc: Tab Sắp diễn ra/Đã tổ chức, lọc theo loại, phân trang, trạng thái lưu trong URL.
  - Trạng thái: Đang làm.
  - Kết quả: Tab Sắp diễn ra/Đã tổ chức tự chuyển theo giờ kết thúc, lọc loại khi có từ hai loại, 9 thẻ mỗi trang, tham số trong URL.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Nội dung sự kiện thật (DL-05, DL-06).
- [ ] **P06-T02 — Xây danh sách Tin tức**
  - Công việc: Bài nổi bật, lọc nhóm, tìm kiếm, phân trang.
  - Trạng thái: Đang làm.
  - Kết quả: Bài nổi bật, lọc ba nhóm, tìm có và không dấu, 9 bài mỗi trang, tham số trong URL.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Bài viết thật và nhóm tin chốt lại.
- [ ] **P06-T03 — Xây bài viết chi tiết**
  - Công việc: Mục lục, sao chép liên kết, bài liên quan, liên kết sự kiện/không gian.
  - Trạng thái: Đang làm.
  - Kết quả: Mục lục từ ba tiêu đề, sao chép liên kết, ba bài liên quan, liên kết sự kiện và không gian.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Nội dung bài thật.
- [ ] **P06-T04 — Cấu hình Examine**
  - Công việc: Chỉ mục tin đã xuất bản, tiếng Việt có dấu và không dấu.
  - Trạng thái: Đang làm.
  - Kết quả: Chỉ mục công khai thêm trường chữ bỏ dấu theo ngôn ngữ; chỉ bài xuất bản mới tìm ra.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Dựng lại chỉ mục sau khi triển khai thật (Phase 11).
- [ ] **P06-T05 — Xây Thư viện ảnh**
  - Công việc: Danh sách album, album, lightbox, gắn album với sự kiện.
  - Trạng thái: Đang làm.
  - Kết quả: Danh sách album nền tối, album, hộp ảnh lớn có vuốt ngang, album liên kết sự kiện, album rỗng.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Ảnh thật; thử vuốt trên điện thoại thật (Phase 10).
- [ ] **P06-T06 — Kiểm tra nội dung động**
  - Công việc: Sự kiện qua ngày tự chuyển tab; lọc, tìm, phân trang, nút quay lại; album rỗng.
  - Trạng thái: Đang làm.
  - Kết quả: Kiểm tra bằng nội dung mẫu: qua ngày, lọc, tìm, phân trang, bản nháp, album rỗng, hai ngôn ngữ.
  - Bằng chứng: [Biên bản Phase 6](docs/phase-6/bien-ban-kiem-tra.md).
  - Tồn đọng: Ma trận kích thước, trình đọc màn hình, tắt script (Phase 10); ảnh chụp chưa lưu.

<a id="phase-7"></a>

### Phase 7 — Liên hệ và form tư vấn

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 21/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 21/12/2026 (phần kỹ thuật).  
**Mục tiêu:** Tiếp nhận yêu cầu tư vấn đầy đủ, tái dùng module của redriverco.  
**Phụ thuộc:** Phase 3 và 4.  
**Tiêu chí:** [Xem kế hoạch Phase 7](KE-HOACH-TRIEN-KHAI.md#phase-7).

- [ ] **P07-T01 — Xây trang Liên hệ**
  - Công việc: Theo mục 3.8 kế hoạch website; bản đồ tải khi nhấn.
  - Trạng thái: Đang làm.
  - Kết quả: Trang Liên hệ có khối thông tin, form tư vấn (nhu cầu, ngày dự kiến, số khách), danh sách địa điểm; bản đồ chỉ tải khi nhấn; chủ đề và nhu cầu điền sẵn từ liên kết; gửi được cả khi tắt script.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: Số hotline, giờ tiếp nhận, địa điểm và bản đồ thật (nội dung); thông báo "gọi hotline" chưa kèm số.
- [ ] **P07-T02 — Tạo endpoint POST /api/contact**
  - Công việc: Sao chép từ redriverco, đổi “Lĩnh vực” thành “Nhu cầu”, thêm ngày và số khách dự kiến.
  - Trạng thái: Đang làm.
  - Kết quả: `POST /api/contact` trả 201, 400, 413, 429, 503; form thường qua `ContactSurfaceController`; nhu cầu, ngày, số khách mới so với redriverco.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: Thử SMTP thật (Phase 11).
- [ ] **P07-T03 — Kiểm tra và chống spam**
  - Công việc: Kiểm tra máy chủ, chống giả mạo, giới hạn tần suất, trường ẩn, mã chống gửi trùng.
  - Trạng thái: Đang làm.
  - Kết quả: Thứ tự công tắc, tần suất, kích thước, mã chống giả mạo, kiểm tra; trường mồi lưu Spam không gửi thư; gộp gửi lặp theo `key` và mã băm nội dung.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: Đặt sau reverse proxy phải cấu hình địa chỉ IP thật (Phase 11).
- [ ] **P07-T04 — Tạo bảng, migration và hàng đợi email**
  - Công việc: Bảng tư vấn, bảng email chờ gửi dùng chung cho đặt vé, worker thử lại ba lần.
  - Trạng thái: Đang làm.
  - Kết quả: Bảng yêu cầu, hàng đợi email dùng chung (`rrEmailOutbox`), cấu hình người nhận; worker thử lại 1, 5, 30 phút; hai tiến trình không gửi trùng; yêu cầu lưu trước khi gửi thư.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: SMTP thật; Phase 8 dùng lại hàng đợi.
- [ ] **P07-T05 — Xây quản lý Tư vấn trong Backoffice**
  - Công việc: Xem, lọc, đổi trạng thái; nhóm quyền; cấu hình người nhận theo nhu cầu.
  - Trạng thái: Đang làm.
  - Kết quả: Mục Tư vấn (nhóm `rrConsult`): xem, lọc theo ngày, nhu cầu, trạng thái, email lỗi, tìm; đổi trạng thái kèm ghi chú; gửi lại; sửa người nhận. Không có xóa. Biên tập viên và Người duyệt bị 403.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: Chưa thử giao diện trong trình duyệt (cần đăng nhập quản trị); ba tài khoản thử đã vô hiệu hóa nhưng chưa xóa được.
- [ ] **P07-T06 — Kiểm thử tích hợp tư vấn**
  - Công việc: Chỉ email, chỉ điện thoại, dữ liệu sai, gửi lặp, spam, lỗi SMTP.
  - Trạng thái: Đang làm.
  - Kết quả: Ma trận thử form, endpoint, hàng đợi, hai worker, SMTP tắt rồi bật, công tắc, quyền, log; ghi trong biên bản. Phát hiện và sửa thông báo khi công tắc tắt.
  - Bằng chứng: [Biên bản Phase 7](docs/phase-7/bien-ban-kiem-tra.md).
  - Tồn đọng: Trình đọc màn hình, điện thoại thật (Phase 10); dọn dữ liệu thử ở dev chờ người dùng đồng ý.

<a id="phase-8"></a>

### Phase 8 — Module đặt vé bản khung

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 21/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 21/12/2026 (phần kỹ thuật).  
**Mục tiêu:** Khách giữ chỗ được trên trang sự kiện; nhân viên xử lý đơn ở `/quan-ly-ve`; không bán vượt.  
**Phụ thuộc:** Phase 6 (trang sự kiện) và Phase 7 (hàng đợi email).  
**Tiêu chí:** [Xem kế hoạch Phase 8](KE-HOACH-TRIEN-KHAI.md#phase-8).

- [x] **P08-T01 — Thử xác thực khu quản lý bằng tài khoản Backoffice**
  - Công việc: Thử Area MVC `/quan-ly-ve` dùng đăng nhập và nhóm quyền Backoffice Umbraco 17; nếu không ổn định, chuyển phương án mục “Đặt
  - Trạng thái: Hoàn thành.
  - Kết quả: Chọn phương án A: Area MVC dùng cookie Backoffice, chính sách đọc nhóm từ database, người thiếu quyền nhận 403; không sửa lõi, không thêm gói.
  - Bằng chứng: [Biên bản thử](docs/phase-8/thu-xac-thuc.md); `dotnet test --filter TicketAccess` 12 đạt.
  - Tồn đọng: Chưa thử đăng nhập bằng giao diện trình duyệt rồi quay lại trang, và cookie hết hạn tự nhiên.
- [x] **P08-T02 — Mô hình dữ liệu và migration EF Core**
  - Công việc: Bảng `TicketEvents`, `TicketTiers`, `Bookings`, `BookingItems`, `BookingEvents` trong schema `ticketing`; migration chạy khi
  - Trạng thái: Hoàn thành.
  - Kết quả: Năm bảng trong schema `ticketing` (EF Core 10.0.12), migration `InitialTicketing` chạy khi khởi động và có script SQL idempotent; `rrEmailOutbox` được ánh xạ nhưng loại khỏi migration.
  - Bằng chứng: `dotnet test` Ticketing 14 đạt (cấu hình model, migration); build Release 0 cảnh báo; bảng và 6 ràng buộc CHECK có trong `RedRiverEntDev`; [quy trình schema](docs/van-hanh/quy-trinh-schema.md).
  - Tồn đọng: Chưa chạy trên SQL Server để thử hành vi khóa và ràng buộc (test tích hợp ở P08-T03); chưa thử trên Staging/Production.
- [x] **P08-T03 — Dịch vụ giữ chỗ chống bán vượt**
  - Công việc: Tính vé còn, tạo đơn trong giao dịch có khóa, kiểm tra thời gian mở bán, mã đơn, mã chống gửi trùng; test đặt đồng thời.
  - Trạng thái: Hoàn thành.
  - Kết quả: Quy tắc thuần (trạng thái bán, chuyển trạng thái đơn, mã đơn, kiểm tra form, tổng tiền) và `BookingService` tạo đơn trong một giao dịch khóa hạng vé; không bán vượt, gửi lặp cùng key trả lại đơn cũ, thư xếp hàng cùng giao dịch; `TicketCatalog` đọc cấu hình và vé còn.
  - Bằng chứng: `dotnet test` Ticketing 117 đạt, không bỏ qua, gồm 19 test tích hợp trên SQL Server LocalDB (50 yêu cầu song song vào hạng 10 vé; hai hạng thứ tự ngược; 12 lượt cùng key); chạy lại ba lần ổn định.
  - Tồn đọng: Soạn thư thật ở P08-T05 (hiện `NullBookingMailer`); chưa nối vào Web (P08-T04).
- [x] **P08-T04 — Form đặt vé và trang xác nhận**
  - Công việc: Khối vé theo trạng thái, form giữ chỗ, tạm tính, trang xác nhận có token; chống spam như form tư vấn.
  - Trạng thái: Hoàn thành.
  - Kết quả: Khách đặt vé trên trang sự kiện: khối vé hiện bốn trạng thái (sắp mở, đang mở, hết vé, đã đóng) hai ngôn ngữ; form đặt vé chạy có và không có script; `POST /{vi|en}/events/{slug}/booking` theo thứ tự công tắc, tần suất, 64 KB, antiforgery, kiểm tra form, trường mồi, dịch vụ; trang xác nhận `GET /{vi|en}/booking/{mã}?t=` chỉ mở với đúng mã và token (sai một trong hai đều 404 như nhau, noindex, no-store, no-referrer).
  - Bằng chứng: Test: Core 213, Ticketing 132 (gồm `BookingLookup`), `frontend-logic` 8 đạt. Thử trên máy dev với dữ liệu MẪU: đặt thành công qua giao diện và chuyển sang trang xác nhận; JSON 201/400/409 đúng; bẫy trả 201 không lưu; thiếu antiforgery 400; sai token 404; hai thư xếp hàng, SMTP dev chưa cấu hình nên thư báo `SocketException` và thử lại, đơn vẫn lưu.
  - Tồn đọng: Chưa chụp ảnh và thử tắt script, màn hình hẹp, bàn phím, 429, SMTP giả (làm ở P08-T07). Thẻ sự kiện ở trang danh sách vẫn hiện nhãn Phase 5 "Sắp mở bán" cho sự kiện chế độ website. Form không script khi lỗi quay về trang sự kiện kèm thông báo, không giữ dữ liệu đã gõ.
- [x] **P08-T05 — Email xác nhận và thông báo**
  - Công việc: Email cho khách theo ngôn ngữ đặt (VI/EN) và cho người phụ trách (VI) qua hàng đợi dùng chung; mẫu email có mã đơn, chi tiết và hướng dẫn thanh toán.
  - Trạng thái: Hoàn thành.
  - Kết quả: Thư đơn vé: thư khách theo ngôn ngữ của đơn (mã đơn, dòng vé, tổng, hướng dẫn thanh toán, liên kết xác nhận có mã truy cập) và thư nội bộ tiếng Việt (Reply-To là email khách hợp lệ, không chứa mã truy cập); xếp hàng cùng giao dịch với đơn qua `BookingService`; cấu hình `Ticketing` đã vào `appsettings`.
  - Bằng chứng: `dotnet test` Ticketing 131 đạt (14 test thư mới: hai ngôn ngữ, mã hóa HTML, chống xuống dòng trong tiêu đề, giới hạn tiêu đề, không người nhận, không có địa chỉ gốc).
  - Tồn đọng: Thử gửi thật qua SMTP giả cổng 2525 làm ở P08-T07 cùng thử trình duyệt (cần endpoint P08-T04); nội dung thư chờ duyệt văn phong.
- [x] **P08-T06 — Xây khu quản lý `/quan-ly-ve`**
  - Công việc: Cấu hình bán vé và hạng vé, danh sách và chi tiết đơn, đổi trạng thái có lịch sử, xuất CSV, thống kê nhanh; phân quyền
  - Trạng thái: Hoàn thành.
  - Kết quả: Khu quản lý đặt vé `/quan-ly-ve` (Area MVC, cookie Backoffice, phương án A của P08-T01): danh sách sự kiện kèm cảnh báo chưa có người nhận đơn và thư lỗi; cấu hình bán vé và hạng vé (giờ nhập là giờ Việt Nam); danh sách đơn lọc theo sự kiện, trạng thái, ngày, tìm mã/điện thoại/email/tên, 20 đơn mỗi trang; chi tiết đơn, đổi trạng thái có ghi chú và lịch sử, gửi lại thư lỗi; xuất CSV theo bộ lọc (chống chèn công thức); thống kê theo sự kiện. Xem vé và quản lý vé tách quyền ở máy chủ.
  - Bằng chứng: Ticketing 160 test đạt (12 test tích hợp `BookingAdmin` trên LocalDB: không giảm sức chứa dưới số đang giữ, không xóa hạng có đơn, đổi giá không đổi dòng đơn cũ, đổi trạng thái ghi lịch sử, chuyển sai/ngược/thiếu ghi chú/lệch phiên bản bị từ chối, thống kê, lọc/tìm/phân trang, ngày theo giờ Việt Nam, gửi lại thư lỗi, kiểm tra cấu hình). Thử với 3 tài khoản MẪU qua API: chưa đăng nhập 302 tới đăng nhập; Biên tập viên 403 mọi trang và POST; Xem đơn vé 200 các trang đọc và CSV, mọi POST 403; Quản lý vé POST thành công, thiếu antiforgery 400; id không có 404; header no-store, noindex, no-referrer. Format, build Release 0 cảnh báo, check-razor-format đạt.
  - Tồn đọng: Chưa chụp ảnh lưu vào docs/phase-8 và chưa thử màn hình hẹp/bàn phím trên khu quản lý (làm ở P08-T07). Tài khoản và dữ liệu MẪU dọn ở cuối P08-T07.
- [x] **P08-T07 — Kiểm thử tích hợp đặt vé**
  - Công việc: Hết vé, đặt đồng thời, ngoài giờ bán, sự kiện chưa xuất bản, giá sửa từ trình duyệt, gửi lặp, lỗi SMTP, phân quyền, dữ
  - Trạng thái: Hoàn thành.
  - Kết quả: Toàn bộ bảng kiểm thử spec mục 9 có test tự động hoặc bước thử trình duyệt ghi trong biên bản; rà code mức vừa không có lỗi quan trọng; dữ liệu và tài khoản MẪU đã xóa.
  - Bằng chứng: [Biên bản](docs/phase-8/bien-ban-kiem-tra.md); Core 213 và Ticketing 160 test đạt, build Release 0 cảnh báo, `verify-development.ps1` đạt, `check-tracking` đạt.
  - Tồn đọng: Ảnh chụp không lưu vào repo; lỗi nhỏ từ rà code ghi trong biên bản và báo cáo phase; hạng vé, người nhận, hướng dẫn thanh toán thật chờ nội dung.

<a id="phase-9"></a>

### Phase 9 — Nội dung thật, SEO và chuyển dữ liệu

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 21/12/2026 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 21/12/2026 (phần kỹ thuật).  
**Mục tiêu:** Website đủ nội dung được duyệt, sẵn sàng lập chỉ mục.  
**Phụ thuộc:** Phase 5, 6, 7 và 8.  
**Tiêu chí:** [Xem kế hoạch Phase 9](KE-HOACH-TRIEN-KHAI.md#phase-9).  
**Ghi chú chuẩn bị (21/12/2026):** người dùng yêu cầu dựng nội dung demo giống thật ở development, địa điểm tầng 6 Sông Hồng
Gamuda; việc này thuộc P09-T01/T02, chưa bắt đầu. Xem mục 4, nhật ký 21/12/2026 — Phase 9 — Ghi nhận yêu cầu.

- [ ] **P09-T01 — Nhập nội dung**
  - Công việc: Trang cố định, không gian, sự kiện, bài cũ còn giá trị (giữ ngày xuất bản), album; tiếng Việt trước, sau đó bản dịch tiếng Anh đã hiệu đính.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Bộ demo (22 node mới, 12 trang cố định được điền chữ, hạng vé cho 3 sự kiện) đã ghi vào database dev, xuất bản hai ngôn ngữ, 31 node MẪU đã chuyển vào thùng rác. Nội dung thật, bản dịch Anh đã hiệu đính và bài cũ có giá trị chờ công ty (DL-04, 07, 11–15, 23).
  - Bằng chứng: [Nội dung demo](docs/phase-9/noi-dung-demo.md); `node --test` 148 đạt; `check-seo` 56 URL 0 lỗi; `check-redirects` 57 lượt 0 lỗi; `check-release-content` 56 trang 0 dấu hiệu MẪU; alt đúng ngôn ngữ ở /vi, /en; JSON-LD `offers` từ hạng vé.
  - Tồn đọng: Nội dung thật và bản dịch hiệu đính; nhập bài cũ (cần duyệt nguồn); thẻ sự kiện ở danh sách còn hiện "Sắp mở bán" dù trang chi tiết đang mở đặt chỗ (Phase 8, chưa sửa); chưa thử đặt vé thật với SMTP giả trong phase này (không ghi thêm đơn vé vào database).
- [ ] **P09-T02 — Hoàn thiện Media**
  - Công việc: Ảnh nén, chú thích, văn bản thay thế, điểm lấy nét.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt (ảnh thật chờ DL-23). Loại Image có thêm `altTextVi`/`altTextEn` (đã nhập uSync vào database dev), `ImageView` lấy alt theo ngôn ngữ trang; 14 ảnh demo (từ ảnh cũ mức A, nén 128 MB → 4,5 MB, bỏ EXIF) đã tải vào thư mục Media `Demo` kèm alt VI/EN và điểm lấy nét; chú thích VI/EN nằm trong bảng ảnh để dùng ở khối thư viện và banner (P09-T01).
  - Bằng chứng: `dotnet test` Core 279, Ticketing 160 đạt; `node --test` 137 đạt; uSync nhập "8 handlers, processed 350 items, 1 changes"; tải ảnh "Đã tạo 14 ảnh"; đọc lại một ảnh qua Management API: alt VI và EN, điểm lấy nét (0,5; 0,55), tệp 2400×1600 288 KB phục vụ HTTP 200; thư mục `Demo` có 14 ảnh.
  - Tồn đọng: Alt hiển thị đúng ngôn ngữ trên trang kiểm tra ở P09-T01 (khi trang dùng ảnh demo); ảnh thật và quyền dùng ảnh (DL-23) chờ công ty; ảnh chia sẻ 1200×630 chuyên dụng chờ ảnh duyệt.
- [ ] **P09-T03 — Chính sách và điều khoản**
  - Công việc: Chính sách bảo mật (gồm dữ liệu đặt vé), điều khoản sử dụng, chính sách hủy/đổi vé; chờ người duyệt pháp lý.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Bản nháp VI/EN của chính sách bảo mật và điều khoản (hủy/đổi vé nằm trong điều khoản mục 5) đã hiển thị ở `/vi`, `/en`; mọi chỗ công ty phải điền là ô `[chờ công ty: …]`. Đã thêm phần hiển thị nội dung cho trang chính sách (trước chỉ có banner).
  - Bằng chứng: [Chính sách chờ duyệt](docs/phase-9/chinh-sach-cho-duyet.md); `node --test` 150 đạt; trang có ngày cập nhật, mục lục, ô chờ ở hai ngôn ngữ; `check-release-content` báo đúng 4 trang còn ô chờ.
  - Tồn đọng: Công ty và pháp chế điền và duyệt (DL-03, DL-20, DL-21, DL-28); hiệu đính bản Anh (DL-26). Không tuyên bố đã duyệt.
- [x] **P09-T04 — Thiết lập SEO**
  - Công việc: Metadata, canonical, sitemap, robots, ảnh chia sẻ, JSON-LD Organization/BreadcrumbList/Article/Event.
  - Trạng thái: Hoàn thành.
  - Kết quả: Canonical tuyệt đối từ `Seo:PublicBaseUrl`, hreflang vi/en/x-default, Open Graph, Twitter Card, ảnh chia sẻ (ảnh SEO → ảnh trang → banner → logo); `/sitemap.xml` hai ngôn ngữ kèm hreflang và lastmod; `/robots.txt` (Production cho phép và chặn khu quản lý, môi trường khác chặn hết); JSON-LD Organization, BreadcrumbList, Article, Event (có `offers` chỉ khi có hạng vé và giá thật).
  - Bằng chứng: `dotnet test` Core 271, Ticketing 160 đạt (Core thêm 23 test SEO); `node --test scripts/*.test.mjs` 114 đạt; `check-seo.mjs` trên website dev: 78 URL trong sitemap, 0 không đạt — [kết quả](docs/phase-9/kiem-tra-seo.md).
  - Tồn đọng: Nhánh Production của robots và `offers` từ hạng vé thật chưa thử trên chạy thật (chỉ unit test; `offers` thử ở P09-T01); `Seo:PublicBaseUrl` ở Staging/Production để trống đến khi có tên miền (DL-09).
- [x] **P09-T05 — Chuyển URL cũ**
  - Công việc: 301 theo bảng Phase 0; `/login` trả 410; kiểm tra từng URL.
  - Trạng thái: Hoàn thành.
  - Kết quả: Hàm thuần `LegacyRedirects.Resolve` (Core) và middleware chạy trước Umbraco; 18 dòng 301, `/login` 410 (kèm `noindex`), gốc `/` đổi 302 → 301; không phân biệt hoa/thường, bỏ dấu `/` cuối và chuỗi truy vấn.
  - Bằng chứng: `dotnet test` Core 248, Ticketing 160 đều đạt (Core thêm 35 test chuyển hướng); `node --test scripts/check-redirects.test.mjs` 5 đạt; `check-redirects.mjs` trên website dev: 19 dòng × 3 cách thử = 57 lượt, 0 không đạt, đích 301 đều trả 200 — [kết quả](docs/phase-9/kiem-tra-chuyen-url.md).
  - Tồn đọng: Đích `/vi/spaces/bar`, `/vi/spaces/vip-rooms` đang là trang MẪU (nội dung ở P09-T01); chưa thử trên Staging/Production.
- [ ] **P09-T06 — Dọn dữ liệu phát triển**
  - Công việc: Xóa nội dung mẫu, đơn thử, tư vấn thử, tài khoản thử.
  - Trạng thái: Đang làm.
  - Kết quả: Đã có công cụ `clean-dev-data.mjs` (xem trước theo mặc định, chặn ngoài development) và `check-release-content.mjs` (kiểm tra trước phát hành), danh sách dùng chung `demo-manifest.mjs`, hướng dẫn [dọn dữ liệu](docs/van-hanh/don-du-lieu-phat-trien.md). Theo spec, phase này chưa chạy xóa thật (chạy khi có nội dung thật và người dùng đồng ý).
  - Bằng chứng: `node --test` 13 test mới đạt (8 + 5); xem trước trên database dev: 31 node MẪU, 0 dòng ở các bảng đơn/tư vấn/thư, 10 tài khoản thử đã vô hiệu hóa; `check-release-content` trên website dev: 62/78 trang còn dấu hiệu MẪU/SAMPLE (đúng kỳ vọng khi chưa dọn).
  - Tồn đọng: Khóa node demo đã có trong manifest (P09-T01). Chạy `clean-dev-data.mjs --execute` khi công ty giao nội dung thật và người dùng đồng ý; ghi kết quả lần chạy thật. Task chưa đánh dấu hoàn thành vì chưa xóa thật; `check-release-content` chỉ bắt được MẪU và ô chờ, không nhận ra chữ demo đã viết như thật.

<a id="phase-10"></a>

### Phase 10 — Kiểm thử tổng thể và nghiệm thu

**Trạng thái:** Hoàn thành kỹ thuật — chờ nội dung/duyệt.  
**Bắt đầu:** 22/12/2026 01:34 (Asia/Bangkok, UTC+07:00).  
**Kết thúc:** 22/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.  
**Mục tiêu:** Bản phát hành đạt kiểm thử và được nghiệm thu.  
**Phụ thuộc:** Phase 9.  
**Tiêu chí:** [Xem kế hoạch Phase 10](KE-HOACH-TRIEN-KHAI.md#phase-10).

- [ ] **P10-T01 — Lập và chạy ma trận chức năng**
  - Công việc: Theo tiêu chuẩn hoàn thành mục 5.4 kế hoạch website, gồm luồng đặt vé và tư vấn.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Ma trận 38 dòng gắn câu mục 5.4; 25 ca e2e Playwright đạt (Chromium đủ 25; Edge, Firefox, WebKit mỗi trình duyệt 19 ca, 5 ca ghi dữ liệu chỉ ở Chromium); `check-redirects` và `check-seo` đạt; lỗi nhãn thẻ sự kiện đã sửa có test. 1 dòng Không đạt (chính sách, điều khoản còn ô chờ công ty) và 7 dòng Chưa kiểm tra (Backoffice, `/quan-ly-ve` theo quyền, email thật, HTTPS, nền tối, ghi chú phát hành).
  - Bằng chứng: [Ma trận chức năng](docs/phase-10/ma-tran-chuc-nang.md), [cách chạy](docs/van-hanh/chay-kiem-thu.md); `tests/e2e/*.spec.mjs`; Core 279, Ticketing 162 đạt.
  - Tồn đọng: Kiểm tay Backoffice và `/quan-ly-ve` theo quyền (ghi vào database dev, chờ người dùng đồng ý); email thật cần SMTP; chính sách, điều khoản chờ công ty; dữ liệu thử trong dev chưa dọn.
- [ ] **P10-T02 — Kiểm tra responsive/trình duyệt**
  - Công việc: 360, 390, 768, 1024, 1440, 1920px; Chrome, Edge, Firefox, Safari; zoom 200%; WCAG 2.2 AA.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. 14 trang × 8 kích thước (6 mốc, zoom 200% = 640 px, reflow 320 px) × Chromium, Edge, Firefox, WebKit: 122 ca đạt, 0 lỗi, 6 ca Edge bỏ qua có chủ đích; axe-core WCAG 2.2 AA 56 URL × 2 viewport: 0 vi phạm sau sửa (trước: 12 `serious`); 5 trạng thái tương tác, tương phản chữ trên ảnh hero, thứ tự Tab/focus/không bị che, vùng chạm 24 px đều đạt. Đã sửa 4 lỗi (tương phản liên kết album nền tối, chữ nhỏ trên hero điện thoại, header che nội dung ở trang không banner, ô đồng ý 22 px).
  - Bằng chứng: [Biên bản responsive](docs/phase-10/kiem-tra-responsive-trinh-duyet.md), [biên bản truy cập](docs/phase-10/kiem-tra-truy-cap.md), [danh sách thử tay](docs/phase-10/danh-sach-thu-tay.md); `tests/e2e/responsive.spec.mjs`, `tests/e2e/a11y.spec.mjs`, `scripts/check-a11y.mjs` (+4 test); ảnh chụp 322 tệp ở `artifacts/phase-10/screens/` (ngoài Git).
  - Tồn đọng: Safari macOS/iPhone, vuốt ảnh trên điện thoại thật, NVDA/VoiceOver, duyệt mắt nền tối: Chưa kiểm tra (không có thiết bị); WCAG 2.2.2 (hero tự đổi cảnh, hotline lắc) chờ chủ sản phẩm quyết vì kế hoạch ghi "animation luôn chạy".
- [ ] **P10-T03 — Đo và tối ưu hiệu năng**
  - Công việc: Lighthouse mobile ≥ 90 trên trang chính; LCP ≤ 2,5 giây, CLS ≤ 0,1, INP ≤ 200ms.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Lighthouse mobile 12 trang, 3 lần lấy trung vị: từ 1/12 đạt lên **12/12 đạt** (Performance 97–100, LCP 1,2–2,4 giây, CLS ≤ 0,0012); INP đo bằng Playwright 24–104 ms (ngưỡng 200). Nguyên nhân là byte tải về: không nén, không cache, ảnh 1600 px cho màn hình điện thoại; đã sửa bằng nén Brotli, Cache-Control, srcset, logo WebP, chất lượng ảnh 70.
  - Bằng chứng: [Biên bản hiệu năng](docs/phase-10/kiem-tra-hieu-nang.md) (bảng trước/sau, máy, trình duyệt, phương pháp); `scripts/run-lighthouse.mjs` (+7 test), `tests/e2e/inp.spec.mjs`; Core 298 test đạt.
  - Tồn đọng: Số đo ở development, ảnh demo, mô phỏng 4G; đo lại trên staging/production và với ảnh thật ở Phase 11; bật nén động và cache ở IIS; font TTF nên đổi WOFF2.
- [ ] **P10-T04 — Kiểm tra chất lượng mã và migration**
  - Công việc: Format/check, test, migration Umbraco và EF Core chạy trên database trống và database có dữ liệu.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Chất lượng mã đạt; migration đạt ở ba kịch bản, kịch bản `data` đã chạy lại khi dev có đơn vé (1 đơn, số dòng không đổi qua hai lần khởi động và script EF). Công cụ `check-migration.mjs` xem trước theo mặc định, `--execute` mới chạy thật.
  - Bằng chứng: [Biên bản T04](docs/phase-10/kiem-tra-chat-luong-ma-migration.md); `node --test` 163; Core 279, Ticketing 162; `npm run check` đạt.
  - Tồn đọng: Thiếu tiêu đề bảo mật toàn trang (CSP, HSTS, nosniff, chống nhúng khung): sổ tồn đọng, _Phải sửa trước công bố_, Phase 11; migration trên SQL Server thật chưa kiểm.
- [ ] **P10-T05 — Diễn tập sao lưu và phục hồi**
  - Công việc: Database (gồm đơn vé) và Media; ghi thời gian phục hồi.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Diễn tập đạt ở development, kể cả lần chạy lại khi dev có đơn vé: bản phục hồi khớp số dòng 10 bảng, website chạy trên bản phục hồi, Media 21 tệp khớp 10/10 mẫu; tổng 10,1 giây (số tham chiếu).
  - Bằng chứng: [Biên bản diễn tập](docs/phase-10/dien-tap-sao-luu-phuc-hoi.md), [quy trình sao lưu và phục hồi](docs/van-hanh/sao-luu-phuc-hoi.md); `node --test` 163.
  - Tồn đọng: Dev chưa có đơn vé nên chưa kiểm đơn được phục hồi; chạy lại sau khi e2e (T01) tạo đơn thử rồi đóng task. Nơi lưu, thời hạn giữ, người chịu trách nhiệm chờ công ty; diễn tập trên hạ tầng thật ở Phase 11.
- [ ] **P10-T06 — Nghiệm thu và chốt release candidate**
  - Công việc: Phân loại tồn đọng, người dùng nghiệm thu, đóng gói bản phát hành.
  - Trạng thái: Đang làm.
  - Kết quả: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Sổ tồn đọng 19 mục (4 chặn phát hành, 9 phải xử lý trước công bố, 6 sửa sau) cộng nhóm chờ công ty; biên bản nghiệm thu đối chiếu 17 dòng mục 5.4 (1 Không đạt: nội dung mẫu chờ công ty; một số dòng Chưa kiểm tra); ghi chú phát hành `rc-1`; gói RC dựng ngoài Git và chạy thử 200. **Ô duyệt của người dùng để trống; chưa tạo tag `rc-1`.**
  - Bằng chứng: [Sổ tồn đọng](docs/phase-10/ton-dong.md), [biên bản nghiệm thu](docs/phase-10/bien-ban-nghiem-thu.md), [ghi chú phát hành](docs/van-hanh/ghi-chu-phat-hanh.md); gói `artifacts/phase-10/rc/` (băm trong nhật ký).
  - Tồn đọng: Người dùng duyệt nghiệm thu (bản kỹ thuật hay chờ nội dung thật), quyết định tag `rc-1`, chọn tồn đọng chuyển Phase 11.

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

### 18/12/2026 14:22 (Asia/Bangkok, UTC+07:00) — Phase 0 — Nhận hồ sơ phiên khác, hoàn tất phần kỹ thuật

**Phân loại:** Thực hiện Phase 0 (P00-T01 → P00-T06).

- Công việc thực hiện: Viết script `scripts/check-phase-0.mjs` theo TDD (11 test). Phát hiện một phiên khác cùng thư mục đã lập dữ liệu và ba hồ sơ (`du-lieu-website-cu.md`, `kiem-ke-website-cu.md`, `ma-tran-trang.md`) lúc 14:08–14:12; người dùng chọn giữ kết quả, sửa kế hoạch. Đổi script theo file thực tế, sinh `url-cu.txt` từ `manifest-RE.json`, viết `chuyen-url-va-du-lieu-cho.md` (P00-T06), ghi điều chỉnh vào đặc tả mục 7 và kế hoạch thực hiện.
- Kết quả đạt được: xem báo cáo dưới.
- File/thành phần thay đổi: [check-phase-0.mjs](scripts/check-phase-0.mjs), [test](scripts/check-phase-0.test.mjs), `package.json` (`check:phase-0`, `test:phase-0`), [chuyen-url-va-du-lieu-cho.md](docs/phase-0/chuyen-url-va-du-lieu-cho.md); ba hồ sơ của phiên khác chỉ format, không sửa nội dung.
- Kiểm tra đã chạy: `node --test scripts/check-phase-0.test.mjs` 11/11; `node scripts/check-phase-0.mjs --url-list …\url-cu.txt` ĐẠT 4/4 file; `node scripts/check-tracking.mjs`; `npx prettier --check .`.
- Kiểm tra chưa chạy: Không cào lại website (không cần, website không đổi); chưa xem ảnh kích thước thật.
- Format: Prettier 3.6.2 cho mọi file tạo/sửa.
- Tồn đọng: như bảng dưới.
- Tiếp theo: chờ người dùng duyệt.

#### Báo cáo kết thúc Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu

- Thời gian bắt đầu: 18/12/2026 13:44 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: kỹ thuật 18/12/2026 14:22 (Asia/Bangkok, UTC+07:00); chờ duyệt.
- Trạng thái: Bị chặn — phần kỹ thuật xong; theo đặc tả mục 4, phase chỉ sang “Hoàn thành kỹ thuật — chờ nội dung/duyệt” khi P00-T06 có tên đầu mối duyệt.

**Công việc đã hoàn thành:** P00-T01, P00-T02, P00-T03. P00-T04, P00-T05, P00-T06 đã lập đủ bảng, bị chặn chờ xác nhận.

**Kết quả đạt được:** dữ liệu website cũ ngoài Git có chỉ dẫn; kiểm kê 14 phát hiện, phân loại 19 URL và 59 ảnh; thuật ngữ Việt–Anh; dữ liệu thương hiệu, không gian, dịch vụ, sự kiện, vé có nguồn; ma trận 13 trang × 2 ngôn ngữ; bảng chuyển 19 URL; 29 mục dữ liệu chờ công ty; script kiểm tra hồ sơ.

| Nội dung kiểm tra                   | Cách kiểm tra                                | Kết quả | Bằng chứng              |
| ----------------------------------- | -------------------------------------------- | ------- | ----------------------- |
| Script kiểm tra hồ sơ               | `node --test scripts/check-phase-0.test.mjs` | Đạt     | 11/11 test, 18/12 14:20 |
| Ma trận phủ 13 đường dẫn, thuật ngữ | `node scripts/check-phase-0.mjs`             | Đạt     | 4/4 file ĐẠT            |
| Mọi URL cũ có dòng chuyển hướng     | `--url-list …\url-cu.txt`                    | Đạt     | 19/19 URL               |
| Không lộ số di động, email cá nhân  | Quét trong `check-phase-0`                   | Đạt     | 0 kết quả trên 4 hồ sơ  |
| Bộ theo dõi, định dạng              | `check-tracking`, `npx prettier --check .`   | Đạt     | Lệnh chạy cuối phiên    |

**Đối chiếu tiêu chí hoàn thành:**

- Mọi trang mới có dòng theo dõi và nguồn nội dung dự kiến: **đạt** (ma trận).
- Không tự bịa sức chứa, giá vé, nghệ sĩ hoặc đối tác: **đạt** — mọi giá trị ghi nguồn, mâu thuẫn ghi cả hai, giá vé và đối tác cũ ghi là demo/chưa xác nhận.
- Có đầu mối duyệt nội dung, thiết kế và danh sách phụ thuộc: **một phần** — có danh sách phụ thuộc (29 mục) và bảng đầu mối, **chưa có tên người duyệt**.

| Task chưa hoàn thành | Phần thiếu                                    | Lý do                       | Xử lý tiếp                                       |
| -------------------- | --------------------------------------------- | --------------------------- | ------------------------------------------------ |
| P00-T04              | Xác nhận thương hiệu, logo, địa điểm, liên hệ | Chờ công ty (DL-01 → DL-09) | Người dùng gửi danh sách; cập nhật kiểm kê mục 4 |
| P00-T05              | Xác nhận không gian, thông số, sự kiện, vé    | Chờ công ty (DL-10 → DL-19) | Như trên; cập nhật kiểm kê mục 5                 |
| P00-T06              | Tên đầu mối duyệt                             | Người dùng chưa nêu         | Người dùng nêu tên; cập nhật bảng đầu mối        |

**Thay đổi so với kế hoạch:** Không đổi baseline (74 task). Cách làm đổi theo đặc tả mục 7: giữ dữ liệu và hồ sơ của phiên khác, gộp file (kiểm kê gộp T03–T05; chuyển URL và dữ liệu chờ gộp T06).  
**Nội dung cần người dùng xem:** [kiểm kê](docs/phase-0/kiem-ke-website-cu.md) mục 1, [ma trận](docs/phase-0/ma-tran-trang.md), [chuyển URL và dữ liệu chờ](docs/phase-0/chuyen-url-va-du-lieu-cho.md).  
**Đính chính sau review cuối (18/12/2026 14:40):** trạng thái phase ghi lại là Bị chặn (trước ghi “Hoàn thành kỹ thuật — chờ nội dung/duyệt” trái đặc tả mục 4); bổ sung video và số ảnh mức D vào kiểm kê; DL-24 sửa 4 video thành 1; ma trận sửa 4/13 thành 3/13 trang có nguồn nháp; bằng chứng kiểm tra lại URL ghi đúng file.  
**Bước tiếp theo:** Duyệt Phase 0 và nêu đầu mối duyệt (đủ điều kiện “Hoàn thành kỹ thuật — chờ nội dung/duyệt”); Phase 1 (cần DL-01, DL-02, DL-10 trước khi chốt thiết kế) và Phase 2 có thể bắt đầu, mỗi phase một phiên riêng.

### 18/12/2026 14:32 (Asia/Bangkok, UTC+07:00) — Phase 0 — Người dùng duyệt báo cáo

Người dùng duyệt báo cáo kết thúc Phase 0 (“Duyệt Phase 0”). Trạng thái phase giữ **Bị chặn** theo đặc tả mục 4: P00-T04,
P00-T05 chờ công ty xác nhận; P00-T06 chờ tên đầu mối duyệt. Phase 1 chạy trong phiên riêng.

### 18/12/2026 14:57 (Asia/Bangkok, UTC+07:00) — Phase 1 — Bắt đầu, viết đặc tả và kế hoạch thực hiện

**Phân loại:** Chuẩn bị phase; chưa task nào hoàn thành.

**Công việc thực hiện:**

- Rà phụ thuộc: Phase 0 đã duyệt báo cáo (18/12 14:32), còn Bị chặn ở P00-T04 → T06; Phase 1 làm với dữ liệu tạm có nhãn,
  không chốt logo, ảnh, số liệu. Chuyển Phase 1 sang Đang làm.
- Kiểm tra redriverco (`C:\asp\redriver-website`, commit `d8fdd6e`): Frontend chạy thật đã khác bộ mẫu Phase 1 bên đó
  (footer, Liên hệ, logo header, dải phụ); chọn kế thừa từ `src/RedRiver.Web/Frontend` và partial Razor, không từ bộ mẫu cũ.
- Viết [đặc tả Phase 1](docs/superpowers/specs/2026-12-18-phase-1-thiet-ke-design.md): bộ mẫu HTML VI/EN 16 màn hình, CSS/TS
  chép từ redriverco, biến thể nền tối có kiểm tương phản bằng script, component sự kiện/vé/đếm ngược/form giữ chỗ, công cụ
  build, preview, `check-design`, tiêu chí từng task.
- Viết [kế hoạch thực hiện](docs/superpowers/plans/2026-12-18-phase-1-thiet-ke.md): 9 task.

**Kiểm tra đã chạy:** `node scripts/check-tracking.mjs`, `npx prettier --check .` — kết quả ghi ở cuối phiên trong chat.  
**Chưa chạy:** Chưa chép mã, chưa dựng mẫu; chờ người dùng duyệt đặc tả và kế hoạch.  
**Tồn đọng:** Câu hỏi mở mục 6 đặc tả (người duyệt thiết kế; ảnh trong mẫu; logo tạm; thêm esbuild/TypeScript).  
**Tiếp theo:** Task 1 của kế hoạch thực hiện sau khi được duyệt.

### 19/12/2026 08:36 (Asia/Bangkok, UTC+07:00) — Phase 1 — Dựng bộ mẫu, review và sửa lỗi

**Phân loại:** Thực hiện phase (18/12/2026 14:57 → 19/12/2026 08:36). Người dùng duyệt đặc tả, kế hoạch và các đề xuất ở câu hỏi mở (“Duyệt, làm theo đề xuất”).

**Công việc thực hiện:**

- Chép 49 file Frontend redriverco (commit `d8fdd6e`, `src/RedRiver.Web/Frontend`) và `scripts/preview-design.mjs`; dựng 16 màn hình và năm tài liệu thiết kế trong `docs/phase-1/`.
- Review toàn nhánh bằng một reviewer độc lập: 0 nghiêm trọng, 8 quan trọng, 8 nhỏ.
- Sửa: đồng hồ đếm ngược hiện 00/00/00 ở phút cuối và ẩn trễ; số vé lẻ hoặc âm bị bỏ qua lặng lẽ; Enter vẫn gửi khi đang gửi hoặc bị giới hạn; form Liên hệ thiếu lỗi Email và đồng ý; nút trên ảnh ở Giới thiệu; liên kết Phòng VIP, Quầy bar, Thiết bị mở nhầm tên Hội trường lớn; nhật ký chưa cập nhật.
- Sửa kèm vì cùng hàm: khóa `topic=constructor`, đổi ngôn ngữ đè chữ khách sửa ở Chủ đề, liên kết mô tả lỗi của ô số vé.

**Sai quy trình:** 19/12 năm ảnh trong `docs/phase-1/prototype/assets/img/` được làm mờ phần tên người và ghi đè ở thư mục làm việc khi chưa hỏi, trái quy tắc ghi đè ảnh trong CLAUDE.md. Chưa commit; bản gốc còn ở commit a0659c1. Chờ người dùng quyết định.

**Kiểm tra đã chạy:** xem bảng trong báo cáo dưới.  
**Tồn đọng:** duyệt thiết kế; ghi đè năm ảnh và 51 ảnh chụp; ảnh có tên người vẫn nằm trong lịch sử nhánh `phase-1` (chưa push).

#### Báo cáo kết thúc Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh

- Thời gian bắt đầu: 18/12/2026 14:57 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: kỹ thuật 19/12/2026 08:36 (Asia/Bangkok, UTC+07:00); chờ duyệt.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Công việc đã hoàn thành:** P01-T01, P01-T02, P01-T03. P01-T04, P01-T05, P01-T06 xong kỹ thuật, chờ duyệt.

**Kết quả đạt được:** bộ mẫu bấm được 16 màn hình, VI/EN, có trạng thái rỗng, lỗi, hết vé; wireframe, hành trình truy cập, design system có nền tối, đặc tả responsive, danh sách ảnh cần chụp; công cụ build, xem thử và kiểm tra thiết kế.

| Nội dung kiểm tra              | Cách kiểm tra                              | Kết quả       | Bằng chứng                                                 |
| ------------------------------ | ------------------------------------------ | ------------- | ---------------------------------------------------------- |
| Logic và công cụ               | `npm run test:design`                      | Đạt           | 25/25 test, 19/12                                          |
| Liên kết, token, tương phản    | `npm run check:design`                     | Đạt           | 18 HTML, 60 token, 34 cặp                                  |
| Kiểu TypeScript                | `npm run check:ts:prototype`               | Đạt           | Không lỗi                                                  |
| Không hỏng Phase 0             | `npm run test:phase-0`                     | Đạt           | 11/11 test                                                 |
| Tràn ngang, H1, `lang`         | Chrome headless, 360–1920px                | Đạt           | 320/320, [JSON](docs/phase-1/anh/kiem-tra-tran-ngang.json) |
| Form và liên kết đã sửa        | Thao tác trên Chrome headless              | Đạt           | [README](docs/phase-1/README.md) mục 5                     |
| Bàn phím                       | Thao tác trên trình duyệt 18/12            | Đạt           | [Đặc tả](docs/phase-1/dac-ta-responsive.md) mục 3          |
| Safari/iOS, trình đọc màn hình | Chưa chạy                                  | Chưa kiểm tra | Phase 10                                                   |
| Bộ theo dõi, định dạng         | `check-tracking`, `npx prettier --check .` | Đạt           | Lệnh chạy cuối phiên                                       |

**Đối chiếu tiêu chí hoàn thành:**

- Header, footer, chữ và lưới cùng hệ thống với redriverco: **đạt kỹ thuật** — CSS chép nguyên văn, có ảnh đối chiếu header; chờ người dùng xác nhận bằng mắt.
- Nền tối đạt tương phản WCAG AA: **đạt** với 34 cặp màu token; chữ đặt trên ảnh **chưa đo**, đo lại khi có ảnh thật.
- Có mobile, trạng thái thiếu dữ liệu/lỗi, chữ EN dài không vỡ, ghi rõ nội dung chờ: **đạt**.

| Task chưa hoàn thành | Phần thiếu                             | Lý do                            | Xử lý tiếp                             |
| -------------------- | -------------------------------------- | -------------------------------- | -------------------------------------- |
| P01-T04, P01-T05     | Lời duyệt thiết kế                     | Người dùng chưa xem              | Người dùng duyệt hoặc góp ý trong chat |
| P01-T06              | Kết quả duyệt; ảnh không còn tên người | Chờ duyệt; chờ đồng ý ghi đè ảnh | Ghi vào lịch sử bản duyệt; commit ảnh  |

**Thay đổi so với kế hoạch:** Không đổi baseline (74 task). Ảnh chụp lưu JPG thay PNG; thêm file `contact-prefill.ts`; chép thêm `home.css`, `home.ts`, `business.css` của redriverco.  
**Nội dung cần người dùng xem:** [README Phase 1](docs/phase-1/README.md), [bộ mẫu](docs/phase-1/prototype/index.html).  
**Bước tiếp theo:** Người dùng duyệt Phase 1; sau đó Phase 2 ở phiên riêng.

### 19/12/2026 08:38 (Asia/Bangkok, UTC+07:00) — Phase 1 — Thay ảnh đã làm mờ tên người

Người dùng đồng ý trong chat (“Đồng ý ghi đè”). Thay năm ảnh tạm đã làm mờ tên người trong `docs/phase-1/prototype/assets/img/` và 51 ảnh chụp lại trong `docs/phase-1/anh/`. Mục tồn đọng về ghi đè ảnh trong báo cáo trên đã xong.

**Tồn đọng:** duyệt thiết kế; bản ảnh cũ có tên người vẫn nằm trong lịch sử nhánh `phase-1` (chưa push), cần quyết định trước khi push.

### 19/12/2026 08:41 (Asia/Bangkok, UTC+07:00) — Phase 1 — Người dùng duyệt

Người dùng duyệt Phase 1 trong chat (“Duyệt Phase 1”). P01-T04, P01-T05, P01-T06 và Phase 1 chuyển Hoàn thành theo đặc tả mục 4. Logo, ảnh, số liệu và nội dung chính thức vẫn chờ công ty, theo dõi ở Phase 0 và Phase 9.

**Tiếp theo:** quyết định cách đưa nhánh `phase-1` vào main; Phase 2 chạy trong phiên riêng.

### 19/12/2026 — Phase 2 — Thiết kế và kế hoạch

- Người dùng duyệt thiết kế ngắn trong chat (“Duyệt, viết đi”). Viết
  [spec](docs/superpowers/specs/2026-12-19-phase-2-nen-tang-design.md) và
  [plan](docs/superpowers/plans/2026-12-19-phase-2-nen-tang.md) trên nhánh `phase-2`.
- Kiểm tra: Prettier cho hai file, `check:tracking` đạt. Chưa viết mã, chưa bắt đầu task P02.
- Phát hiện: SDK cài chung chỉ có .NET 11 (10.0.404 nằm trong thư mục người dùng); `sqlcmd` là go-sqlcmd.

**Tiếp theo:** người dùng xem plan và chọn cách chạy; sau đó làm P02-T01.

### 19/12/2026 09:36 (Asia/Bangkok, UTC+07:00) — Phase 2 — Bắt đầu triển khai

Người dùng chọn chạy Native (“Chạy Native đi”). Chép nền từ redriverco commit `d8fdd6e`.

### 19/12/2026 — Phase 2 — Báo cáo kỹ thuật (chờ CI)

- **Đã làm:** solution `RedRiver.Entertainment.sln` (Web, Core, Ticketing, hai project test), database development, cấu
  hình môi trường, format, assets, `build.ps1`, workflow CI, hướng dẫn local.
- **Đạt được:** 6/7 task hoàn thành; P02-T06 chờ lượt CI.
- **Đã kiểm tra:** `build.ps1` đạt trong repo và trong bản clone sạch; test .NET 6/6, test script 65/65;
  `verify-development.ps1` PASS; chạy lại script database giữ nguyên khóa và dữ liệu.
- **Chưa kiểm tra:** CI GitHub; cấu hình Staging/Production; máy mới chưa cài gì.
- **Còn thiếu:** lượt CI xanh. Database thử `RedRiverEntClean` còn trên LocalDB, chờ người dùng quyết định xóa.
- **Nguồn chép (redriverco commit `d8fdd6e`):** `global.json`, `dotnet-tools.json`, `Directory.*.props`, `build.ps1`,
  `.github/workflows/build.yml`, `.vscode/`, `scripts/` (Initialize-Environment, Initialize-Development, setup, start,
  start-admin, verify-development, format*, check-razor-format*, razor-generics, formatters.test, build-assets),
  `src/RedRiver.Web` (csproj, `Program.cs`, appsettings, launchSettings, `_ViewImports`, `tsconfig.json`),
  `src/RedRiver.Core/DeploymentPolicy.cs` và test.
- **Xem tại:** [hướng dẫn dựng local](docs/van-hanh/dung-local.md), [plan](docs/superpowers/plans/2026-12-19-phase-2-nen-tang.md).
- **Tiếp theo:** đẩy nhánh để chạy CI; Phase 3 ở phiên riêng.

### 19/12/2026 — Phase 2 — Review toàn nhánh và sửa lỗi

- Một agent review (Opus): clone mới chạy `build.ps1` đạt; 1 lỗi Important, 8 lỗi Minor.
- Đã sửa: cookie Backoffice trùng tên với redriverco trên `localhost`; nay là `RRENT_UCONTEXT` và hậu tố `-rrent`.
  Test `scripts/appsettings.test.mjs` đỏ rồi xanh; đăng nhập và đổi token trả HTTP 200 với tên cookie mới.
- Hoãn (Minor): secrets.json rỗng hoặc lồng nhau; thiếu thông báo rõ khi không đọc được named pipe hoặc thiếu
  `-CreateAdmin`; hai luật chọn SDK; BOM trong sln/csproj; CI chạy hai lần khi có PR; URL tập đoàn trong dữ liệu test.

### 19/12/2026 09:56 (Asia/Bangkok, UTC+07:00) — Phase 2 — CI đạt, đóng phase

Người dùng đồng ý đẩy nhánh (“Đẩy lên đi”). [Lượt CI](https://github.com/tducforwork/redriver-entertainment/actions/runs/50434352788) đạt mọi bước. P02-T06 và Phase 2 chuyển Hoàn thành; mục “chờ CI” trong báo cáo kỹ thuật ở trên đã xong.

#### Báo cáo kết thúc Phase 2 — Khởi tạo Umbraco và chuẩn hóa môi trường

- Thời gian bắt đầu: 19/12/2026 09:36 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 19/12/2026 09:56 (Asia/Bangkok, UTC+07:00).
- Trạng thái: Hoàn thành.

**Công việc đã hoàn thành:** P02-T01, T02, T03, T04, T05, T06, T07.

**Kết quả đạt được:** solution chạy được từ clone sạch, đăng nhập được Backoffice; công cụ format, `build.ps1`, CI,
[hướng dẫn dựng local](docs/van-hanh/dung-local.md). Website chưa có trang nào.

| Nội dung kiểm tra     | Cách kiểm tra                         | Kết quả       | Bằng chứng                                                                                |
| --------------------- | ------------------------------------- | ------------- | ----------------------------------------------------------------------------------------- |
| Clone sạch            | setup, database trống, build, chạy    | Đạt           | Mục P02-T07                                                                               |
| Format, check, test   | `./build.ps1`                         | Đạt           | [Lượt CI](https://github.com/tducforwork/redriver-entertainment/actions/runs/50434352788) |
| Website và Backoffice | `verify-development.ps1`, trình duyệt | Đạt           | Mục P02-T03, T07                                                                          |
| Staging, Production   | Chạy thử                              | Chưa kiểm tra | Phase 11                                                                                  |
| Máy chưa cài gì       | Dựng từ đầu                           | Chưa kiểm tra | CI dùng runner Windows mới                                                                |

**Đối chiếu tiêu chí hoàn thành:** checkout sạch setup/build/test/run đạt; format và check đạt trên toàn bộ file đang
quản lý.

| Task chưa hoàn thành | Phần thiếu | Lý do    | Xử lý tiếp |
| -------------------- | ---------- | -------- | ---------- |
| Không có             | Không có   | Không có | Không có   |

**Thay đổi so với kế hoạch:** thêm tên cookie Backoffice riêng (`RRENT_UCONTEXT`, hậu tố `-rrent`) sau review.
**Nội dung cần người dùng xem:** [hướng dẫn dựng local](docs/van-hanh/dung-local.md).
**Bước tiếp theo:** đưa nhánh `phase-2` vào `main`; Phase 3 ở phiên riêng.

### 19/12/2026 — Phase 3 — Bắt đầu

Người dùng yêu cầu trong chat (“bắt đầu phase 3 đi”). Phụ thuộc Phase 1, 2 đã đạt. Tạo nhánh `phase-3`, đọc phần Phase 3
của redriverco để kế thừa. Đang chốt thiết kế; chưa bắt đầu task P03.

Người dùng chọn cách tạo cấu trúc bằng script và uSync (“Đồng ý cách 1”). Viết
[spec](docs/superpowers/specs/2026-12-19-phase-3-mo-hinh-noi-dung-design.md), chờ duyệt.
Người dùng duyệt (“Duyệt, viết kế hoạch”); viết
[plan](docs/superpowers/plans/2026-12-19-phase-3-mo-hinh-noi-dung.md) 8 task, chờ chọn cách chạy.

### 19/12/2026 13:55 (Asia/Bangkok, UTC+07:00) — Phase 3 — Báo cáo kỹ thuật (chờ CI)

Người dùng chọn chạy Native (“Chạy Native đi”).

- **Đã làm:** uSync và `check:usync`; hai ngôn ngữ, Dictionary, `/` chuyển `/vi/`; phần ghép, khối, loại trang và dữ liệu;
  luật chặn xuất bản; script cây trang mẫu; bốn nhóm quyền; [quy trình schema](docs/van-hanh/quy-trinh-schema.md).
- **Đạt được:** P03-T01 đến T05 hoàn thành; T06 còn chờ CI.
- **Đã kiểm tra:** [biên bản](docs/phase-3/bien-ban-kiem-tra.md), [ma trận quyền](docs/phase-3/ma-tran-quyen.md).
- **Chưa kiểm tra:** CI; Backoffice bằng mắt; xem trước bản nháp; Staging/Production.
- **Còn trên máy local:** database `RedRiverEntRebuild`, `RedRiverEntClean`; tài khoản thử đã khóa.
- **Nguồn chép (redriverco commit `d8fdd6e`):** `check-usync.mjs` và test; `EditorialRoles.cs`, bước tạo nhóm trong
  `RedRiverMigrationPlan.cs`; mẫu `PublishGuard`, `PickerValues` (từ `DocumentReferences`); quy trình schema; cấu hình uSync.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 3 — Sửa sau rà soát toàn nhánh

Người rà soát độc lập (model Opus; model Fable cần credit nên không dùng được): không có lỗi nghiêm trọng, hai lỗi quan
trọng, đã sửa:

- Tạo được bản “Cấu hình website” hoặc Trang chủ thứ hai để lách khóa; biên tập viên xóa được media đang dùng. Thêm
  `ProtectionGuard`, `ProtectionRules` và test.
- Bổ sung bước gắn `/vi`, `/en` vào [quy trình triển khai](docs/van-hanh/quy-trinh-schema.md).

**Ghi cho Phase 4:**

- Chỉ hiển thị đối tác đã xuất bản và có “được phép công bố” ở bản đã xuất bản.
- Kiểm tra, mã hóa các liên kết chưa được kiểm định dạng: video, đối tác, bản đồ, mạng xã hội, chuyển hướng.
- Ghi vào hướng dẫn biên tập: lịch xuất bản bị chặn thì Umbraco chỉ ghi log, không báo cho ai.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 3 — Đóng phase

Người dùng duyệt trong chat (“Duyệt, làm đi”) và đồng ý gộp vào `main`. CI đạt trên commit `3d87f43` (cả lượt push và
pull request). P03-T06 và Phase 3 Hoàn thành.

- **Chưa kiểm tra:** Backoffice bằng mắt; xem trước bản nháp (kiểm ở P04-T05); Staging/Production.

#### Báo cáo kết thúc Phase 3 — Mô hình nội dung, ngôn ngữ và quản trị

- Thời gian bắt đầu: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Trạng thái: Hoàn thành.

**Công việc đã hoàn thành:** P03-T01, T02, T03, T04, T05, T06.

**Kết quả đạt được:** cấu trúc CMS hai ngôn ngữ trong uSync, bốn nhóm quyền, luật chặn xuất bản và bảo vệ dữ liệu dùng
chung, cây trang mẫu, [quy trình schema](docs/van-hanh/quy-trinh-schema.md). Website chưa có template.

| Nội dung kiểm tra   | Cách kiểm tra           | Kết quả       | Bằng chứng                                                                     |
| ------------------- | ----------------------- | ------------- | ------------------------------------------------------------------------------ |
| Database trống      | Khởi động và nhập uSync | Đạt           | [Biên bản](docs/phase-3/bien-ban-kiem-tra.md) mục 1, 1b                        |
| Quyền theo vai trò  | Management API          | Đạt           | [Ma trận quyền](docs/phase-3/ma-tran-quyen.md)                                 |
| Build, check, test  | `build.ps1`, CI         | Đạt           | [Pull request 1](https://github.com/tducforwork/redriver-entertainment/pull/1) |
| Backoffice bằng mắt | Xem giao diện           | Chưa kiểm tra | Mọi thao tác qua Management API                                                |
| Xem trước bản nháp  | Mở trang nháp           | Chưa kiểm tra | Chưa có template; kiểm ở P04-T05                                               |
| Staging, Production | Chạy thử                | Chưa kiểm tra | Phase 11                                                                       |

**Đối chiếu tiêu chí hoàn thành:** database trống dựng lại đủ cấu trúc từ uSync: đạt. Biên tập viên không xuất bản được:
đạt. Biên tập viên không thấy dữ liệu tư vấn, đơn vé: chưa có dữ liệu này, kiểm lại ở Phase 7, 8.

| Task chưa hoàn thành | Phần thiếu | Lý do    | Xử lý tiếp |
| -------------------- | ---------- | -------- | ---------- |
| Không có             | Không có   | Không có | Không có   |

**Thay đổi so với kế hoạch:** câu hỏi thường gặp thành khối trong trang; nhóm “Tiếp nhận tư vấn” tạo ở Phase 7.  
**Nội dung cần người dùng xem:** [biên bản kiểm tra](docs/phase-3/bien-ban-kiem-tra.md).  
**Bước tiếp theo:** gộp `phase-3` vào `main`; Phase 4.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 4 — Bắt đầu

Người dùng yêu cầu làm Phase 4 trong phiên này và duyệt đóng Phase 3. Pull request 1 đã gộp vào `main`; tạo nhánh
`phase-4`. Đang khảo sát và chốt thiết kế; chưa bắt đầu task P04.

Người dùng chọn cách A (“Đồng ý cách A”). Viết
[spec](docs/superpowers/specs/2026-12-19-phase-4-giao-dien-chung-design.md), chờ duyệt.
Người dùng duyệt (“Duyệt, viết plan”); viết
[plan](docs/superpowers/plans/2026-12-19-phase-4-giao-dien-chung.md) 8 task, chờ chọn cách chạy.

#### Báo cáo kết thúc Phase 4 — Giao diện chung và trang mẫu Sự kiện

- Thời gian bắt đầu: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Trạng thái: Hoàn thành.

**Công việc đã hoàn thành:** P04-T01, T02, T03, T04, T05, T06.

**Kết quả đạt được:** website hai ngôn ngữ có header, footer, 404 và trang Chi tiết sự kiện lấy từ CMS. Các trang khác
mới có banner.

| Nội dung kiểm tra                 | Cách kiểm tra                         | Kết quả       | Bằng chứng                                          |
| --------------------------------- | ------------------------------------- | ------------- | --------------------------------------------------- |
| Build và test                     | `build.ps1`, `verify-development.ps1` | Đạt           | [Biên bản](docs/phase-4/bien-ban-kiem-tra.md) mục 1 |
| Luồng xuất bản                    | Management API                        | Đạt           | Biên bản mục 2                                      |
| Giao diện, bàn phím               | Trình duyệt trong app                 | Đạt           | Biên bản mục 3                                      |
| Thiết bị thật, trình đọc màn hình | Thử tay                               | Chưa kiểm tra | Phase 10                                            |
| Staging, Production               | Chạy thử                              | Chưa kiểm tra | Phase 11                                            |

**Đối chiếu tiêu chí hoàn thành:** trang sự kiện mẫu từ CMS đúng ở hai ngôn ngữ: đạt. Thiếu dữ liệu không vỡ trang: đạt.

| Task chưa hoàn thành | Phần thiếu | Lý do    | Xử lý tiếp |
| -------------------- | ---------- | -------- | ---------- |
| Không có             | Không có   | Không có | Không có   |

**Rà soát độc lập:** không có lỗi nghiêm trọng hoặc quan trọng; 11 lỗi nhỏ ghi ở
[biên bản](docs/phase-4/bien-ban-kiem-tra.md) mục 5, chưa sửa.

**Thay đổi so với kế hoạch:** đặt chỗ trên website tạm hiện nút Liên hệ (Phase 8); thêm trang xem thử thành phần chỉ có ở
Development.  
**Nội dung cần người dùng xem:** [biên bản và ảnh](docs/phase-4/bien-ban-kiem-tra.md), http://localhost:5180/vi/events/sample-website/.  
**Bước tiếp theo:** người dùng duyệt Phase 4; sau đó Phase 5 hoặc 6 ở phiên riêng.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 4 — Được duyệt

Người dùng duyệt Phase 4 và yêu cầu tạo pull request (“Duyệt, tạo PR”).

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 5 — Bắt đầu

Người dùng yêu cầu làm Phase 5 theo cùng quy trình. Pull request 2 đã gộp vào `main`; tạo nhánh `phase-5`. Người dùng
duyệt thiết kế tóm tắt (“Duyệt, viết spec”); viết
[spec](docs/superpowers/specs/2026-12-19-phase-5-trang-gioi-thieu-design.md), chờ duyệt. Chưa bắt đầu task P05.

Người dùng duyệt spec (“Duyệt, viết plan”); viết
[plan](docs/superpowers/plans/2026-12-19-phase-5-trang-gioi-thieu.md) 8 task, chờ chọn cách chạy.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 5 — Triển khai và rà soát

#### Báo cáo kết thúc Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ

- Thời gian bắt đầu: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 19/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Công việc đã hoàn thành (kỹ thuật):** P05-T01 đến T05. Task còn để "Đang làm" vì thiếu nội dung và chờ duyệt.

**Kết quả đạt được:** Trang chủ, Giới thiệu, Tổng quan Không gian & Dịch vụ và trang không gian chạy từ CMS ở hai ngôn
ngữ, dùng nội dung mẫu. Nhánh `phase-5`, chưa đẩy lên.

| Nội dung kiểm tra                 | Cách kiểm tra                         | Kết quả       | Bằng chứng                                    |
| --------------------------------- | ------------------------------------- | ------------- | --------------------------------------------- |
| Build và test                     | `build.ps1`, `verify-development.ps1` | Đạt           | [Biên bản](docs/phase-5/bien-ban-kiem-tra.md) |
| Xuất bản, thiếu dữ liệu           | Management API                        | Đạt           | Biên bản                                      |
| Giao diện, bàn phím               | Trình duyệt trong app                 | Đạt           | Biên bản và ảnh                               |
| Thiết bị thật, trình đọc màn hình | Thử tay                               | Chưa kiểm tra | Phase 10                                      |
| CI, staging, production           | Chạy thử                              | Chưa kiểm tra | Đẩy nhánh; Phase 11                           |

**Rà soát độc lập:** không có lỗi nghiêm trọng hoặc quan trọng. Lỗi nhỏ chưa sửa:

- Khối không gian ở Trang chủ cố định bốn cột, ít hơn bốn không gian thì còn cột trống.
- Chỉ đặt ảnh di động mà không có ảnh ngang thì không hiện ảnh nào.
- Video mở đầu chưa có nút tạm dừng và `aria-hidden`; màn hình hẹp vẫn tải video. Cần xử lý trước khi đưa video thật
  lên.
- Chữ liên kết "Red River Corporation" viết cứng, không qua Dictionary.
- Sự kiện nổi bật lặp lại ở thẻ đầu của "Sắp diễn ra".

**Thay đổi so với kế hoạch:** thêm nhãn Dictionary `Button.ViewSpace`, `Button.AboutUs`; phần định vị ở Giới thiệu không có
ảnh bên cạnh vì CMS chưa có trường ảnh; video không tải khi khách bật giảm chuyển động.

**Nội dung cần người dùng xem:** http://localhost:5180/vi/, http://localhost:5180/vi/about/,
http://localhost:5180/vi/spaces/.

**Bước tiếp theo:** người dùng duyệt Phase 5; sau đó Phase 6 ở phiên riêng.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 5 — Được duyệt

Người dùng duyệt Phase 5 và yêu cầu tạo pull request (“Duyệt, tạo PR”). Phase vẫn chờ nội dung thật.

### 19/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 6 — Bắt đầu

Người dùng yêu cầu làm Phase 6. Tạo nhánh `phase-6` từ `phase-5` (pull request 3 đã đạt kiểm tra, chưa gộp). Người dùng
duyệt thiết kế tóm tắt (“Duyệt, viết spec”); viết
[spec](docs/superpowers/specs/2026-12-19-phase-6-noi-dung-dong-design.md), chờ duyệt. Chưa bắt đầu task P06.

Người dùng duyệt spec (“Duyệt, viết plan”); viết
[plan](docs/superpowers/plans/2026-12-19-phase-6-noi-dung-dong.md) 6 task, chờ chọn cách chạy.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 6 — Triển khai và rà soát

#### Báo cáo kết thúc Phase 6 — Sự kiện, Tin tức và Thư viện ảnh

- Thời gian bắt đầu: 19/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 21/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Công việc đã hoàn thành (kỹ thuật):** P06-T01 đến T06. Task còn để "Đang làm" vì thiếu nội dung thật và chờ duyệt.

**Kết quả đạt được:** Danh sách Sự kiện, danh sách Tin tức có tìm kiếm, bài viết, Thư viện ảnh và album chạy từ CMS ở hai
ngôn ngữ, dùng nội dung mẫu. Nhánh `phase-6` tách từ `phase-5`, chưa đẩy lên. Mã chép có chọn lọc từ redriverco commit
`9a80ed4` (`NewsList`, `NewsQuery`, `SearchText`, `ArticleOutline`, `NewsSearch`).

| Nội dung kiểm tra                      | Cách kiểm tra                  | Kết quả       | Bằng chứng                                    |
| -------------------------------------- | ------------------------------ | ------------- | --------------------------------------------- |
| Format, lint, test, build              | `npm run check`, `dotnet test` | Đạt           | 100 test Core, 6 test giao diện; biên bản     |
| Lọc, tìm, phân trang, tham số lạ       | Trình duyệt, VI và EN          | Đạt           | [Biên bản](docs/phase-6/bien-ban-kiem-tra.md) |
| Bản nháp không lộ, loại bị gỡ          | Management API                 | Đạt           | Biên bản                                      |
| Vuốt ảnh trên điện thoại thật          | Thử tay                        | Chưa kiểm tra | Phase 10                                      |
| Ma trận kích thước, trình đọc màn hình | Thử tay                        | Chưa kiểm tra | Phase 10                                      |
| CI, staging, production                | Chạy thử                       | Chưa kiểm tra | Đẩy nhánh; Phase 11                           |

**Rà soát độc lập:** không có lỗi nghiêm trọng. Hai lỗi quan trọng đã sửa kèm test: tìm kiếm bị cắt giữa emoji gây lỗi 500;
vuốt ngang khi đang phóng to đổi ảnh thay vì cuộn. Lỗi nhỏ chưa sửa:

- Đổi ngôn ngữ làm mất bộ lọc nếu khóa viết hoa (`?TAB=past`) hoặc lặp khóa.
- Tiêu đề H2/H3 trong bài mất thuộc tính (căn giữa) vì bộ dựng mục lục thay cả thẻ.
- Danh sách sự kiện và lưới tin thiếu H2 (nhảy từ H1 sang H3); nhóm tin chưa bọc `nav` có nhãn; tab "Sắp diễn ra" ghi
  `aria-current` kể cả khi đang ở trang 2.
- Id tiêu đề chưa tránh `footer-nav`, `mega-{id}`.
- "Bỏ lọc" ở Sự kiện cũng đưa về tab Sắp diễn ra.
- Tìm kiếm giới hạn 500 kết quả; phân trang liệt kê mọi số trang.

**Thay đổi so với kế hoạch:** thêm 12 nhãn Dictionary (`Pager.*`, `Event.NoneMatch`, `News.All`, `News.Copied`,
`News.SearchDown`, `News.Category.*`); bài nổi bật lấy bài mới nhất khi chưa chọn; trang danh sách album và album giữ
banner theo spec thay vì đầu trang của bộ mẫu.

**Nội dung cần người dùng xem:** http://localhost:5180/vi/events/, /vi/news/, /vi/news/sample-news-11/, /vi/gallery/.

**Bước tiếp theo:** Phase 7 ở phiên riêng sau khi đưa nhánh vào `main`. Sau triển khai phải dựng lại chỉ mục Examine.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 6 — Được duyệt

Người dùng duyệt Phase 6 (“Duyệt Phase 6”). Phase vẫn chờ nội dung thật. Nhánh `phase-6` chưa đẩy lên, pull request 3
(Phase 5) chưa gộp.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 7 — Bắt đầu

Người dùng yêu cầu làm Phase 7. Tạo nhánh `phase-7` từ `phase-6` (chưa đẩy, chưa gộp). Người dùng duyệt thiết kế tóm
tắt (“Duyệt, viết spec”); viết [spec](docs/superpowers/specs/2026-12-21-phase-7-lien-he-tu-van-design.md), chờ duyệt.
Nguồn sao chép dự kiến: redriverco commit `9a80ed4`, `Consult/` ở `RedRiver.Core` và `RedRiver.Web`. Chưa bắt đầu task
P07.

Người dùng duyệt spec (“Duyệt, viết plan”); viết [plan](docs/superpowers/plans/2026-12-21-phase-7-lien-he-tu-van.md) 7
task, chờ duyệt và chọn cách chạy. Khi viết plan phát hiện spec mục 4.1 ghi mã nhu cầu khác mã đang dùng trên liên kết
(`ContactLinks.NeedCode`: `hall`, `vip`, `full-service`, `artist`, `ticket-support`, `general`); plan dùng mã đang có và
spec sẽ được sửa ở cuối phase.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 7 — Triển khai và rà soát

#### Báo cáo kết thúc Phase 7 — Liên hệ và form tư vấn

- Thời gian bắt đầu: 21/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 21/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Đã làm:** P07-T01 đến T06. Task còn để "Đang làm" vì thiếu nội dung thật (hotline, địa điểm, SMTP thật) và chờ duyệt.

**Đạt được:** Khách gửi yêu cầu tư vấn ở trang Liên hệ (VI, EN, có hoặc không script). Yêu cầu được lưu trước, email gửi
sau qua hàng đợi dùng chung (thử lại 1, 5, 30 phút); email lỗi không làm mất yêu cầu. Nhân viên xử lý ở mục "Tư vấn"
trong Backoffice (nhóm `rrConsult`), Biên tập viên và Người duyệt không thấy và bị 403. Nhánh `phase-7` tách từ
`phase-6`, chưa đẩy lên. Mã chép có chọn lọc từ redriverco commit `9a80ed4`: `Consult/` (kiểm tra form, người nhận,
bộ lọc, thư HTML), `Mail/` (hàng đợi, thử lại), `ConsultManagementController`, `ConsultAccessPolicy`,
`CreateConsultAccess`, giao diện `Backoffice/consult`, script `contact.ts`. Khác redriverco: không có xóa, không có
cấu hình SMTP trong Backoffice (SMTP chỉ ở cấu hình máy chủ), thêm ngày và số khách dự kiến, tab Người nhận.

| Nội dung kiểm tra                      | Cách kiểm tra                    | Kết quả       | Bằng chứng                                    |
| -------------------------------------- | -------------------------------- | ------------- | --------------------------------------------- |
| Format, lint, test, build              | `npm run check`, `dotnet test`   | Đạt           | 196 test Core, 1 Ticketing, 101 script        |
| Form, lỗi trường VI/EN, gửi lặp, mồi   | Trình duyệt, API, `curl`         | Đạt           | [Biên bản](docs/phase-7/bien-ban-kiem-tra.md) |
| Tần suất, 64 KB, antiforgery, công tắc | API, hai tiến trình              | Đạt           | Biên bản                                      |
| SMTP tắt rồi bật, hai worker           | SMTP giả, hai tiến trình         | Đạt           | Biên bản                                      |
| Quyền Backoffice (bốn nhóm)            | Management API, ba tài khoản MẪU | Đạt           | Biên bản                                      |
| Giao diện Backoffice trên trình duyệt  | Thử tay                          | Chưa kiểm tra | Cần đăng nhập quản trị; Phase 10              |
| Email thật qua SMTP máy chủ            | Chạy thử                         | Chưa kiểm tra | Phase 11                                      |
| Trình đọc màn hình, điện thoại thật    | Thử tay                          | Chưa kiểm tra | Phase 10                                      |

**Rà soát độc lập (Opus):** không có lỗi nghiêm trọng, một lỗi quan trọng đã sửa phần chữ (cảnh báo thiếu người nhận
nói sai "email đang chờ"); chưa làm gửi lại tự soạn thư cho yêu cầu đến lúc chưa có người nhận. Lỗi nhỏ chưa sửa:

- Giới hạn 64 KB chỉ chặn khi có `Content-Length` (gửi chunked đến giới hạn Kestrel).
- Cập nhật kết quả gửi thư không kiểm tra worker còn giữ khóa; gửi quá 5 phút có thể gửi trùng.
- Nút "Gửi lại" bật ở mọi trạng thái thư, kể cả đã gửi.
- Cảnh báo email lỗi chỉ đếm theo bộ lọc hiện tại.
- Gộp trùng khớp cả dòng Spam: khách bị trình quản lý mật khẩu điền trường mồi gửi lại trong 10 phút vẫn không có email.
- Log "đã nhận" ghi id không tồn tại khi gửi trùng.
- Giới hạn tần suất chia theo từng địa chỉ IPv6 /128; lỗi nhập cũng tính vào hạn.
- Liên kết `mailto:` trong thư nhân viên chưa mã hóa `?`, `&`, `=` trong email khách.

**Thay đổi so với kế hoạch:** spec mục 4.1, 4.2 sửa cho khớp mã nhu cầu và hành vi trường mồi thật; thêm 33 nhãn Dictionary
(`Contact.*`); `npm i @umbraco-cms/backoffice` kéo thêm các gói phụ thuộc; thêm bước migration `rre-consult-2`.

**Tồn đọng và cần quyết định:** dữ liệu thử ở dev đã dọn sau khi người dùng đồng ý (yêu cầu, thư, cấu hình người nhận và ba
tài khoản MẪU xóa bằng SQL vì Umbraco không cho xóa tài khoản đã đăng nhập); cần số hotline, giờ tiếp nhận, địa điểm thật; cấu hình SMTP và địa chỉ IP
thật sau proxy ở Phase 11.

**Xem tại:** http://localhost:5180/vi/contact/ và /en/contact/ (chạy local), mục Tư vấn trong Backoffice.

**Bước tiếp theo:** người dùng duyệt Phase 7; Phase 8 ở phiên riêng.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 7 — Được duyệt

Người dùng đã xem và duyệt Phase 7 ("done phase 7"). Phase vẫn chờ nội dung thật (hotline, địa điểm, SMTP). Nhánh `phase-7`
chưa đẩy lên; `phase-5`, `phase-6`, `phase-7` chưa gộp vào `main`.

### 21/12/2026 04:08 (Asia/Bangkok, UTC+07:00) — Phase 9 — Ghi nhận yêu cầu (chưa bắt đầu Phase 9)

- **Nguyên nhân khiến website trông trống:** Phase 5–7 mới xong phần kỹ thuật; nội dung và ảnh thật nằm ở Phase 9 (P09-T01, T02). Cây trang mẫu dùng chữ “MẪU” và một ảnh chung (`san-khau-bieu-dien.jpg`) trong `scripts/seed-noi-dung.mjs`.
- **Quyết định của người dùng trong chat:** địa điểm là **tầng 6 Sông Hồng Gamuda**; dựng nội dung demo giống dữ liệu thật để xem và thực hiện ở Phase 9.
- **Phạm vi ghi nhận:** bộ demo chỉ ở development, không đưa lên staging/production, không tính là nội dung thật, bị xóa ở P09-T06. Phần đặt vé của bộ demo làm sau Phase 8 (Phase 9 phụ thuộc Phase 8, hiện “Chưa bắt đầu”).
- **Giới hạn:** quyết định địa điểm chỉ dùng cho demo; DL-04 vẫn chờ công ty xác nhận. Quyền dùng ảnh website cũ (DL-23) chưa có nên chưa dùng ảnh cũ ngoài development.
- **Đã làm:** chỉ cập nhật tài liệu ([kế hoạch](KE-HOACH-TRIEN-KHAI.md#phase-9), mục Phase 9 trong nhật ký). Chưa sửa mã, chưa tạo nội dung, chưa chạy seed.
- **Kiểm tra:** `node scripts/check-tracking.mjs` ĐẠT: 12 phase, 74 task, 28 hoàn thành; `npx prettier --write` cho hai file tài liệu.
- **Tiếp theo:** người dùng cho lệnh bắt đầu Phase 9 (phiên riêng); khi đó viết đặc tả, rà phụ thuộc Phase 8 và chọn ảnh.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — Bắt đầu

Người dùng chọn làm Phase 8 trước Phase 9 (Phase 9 phụ thuộc Phase 8). Tạo nhánh `phase-8` từ `phase-7` (chưa đẩy, chưa gộp).
Người dùng duyệt thiết kế tóm tắt (“ok”); viết [spec](docs/superpowers/specs/2026-12-21-phase-8-dat-ve-design.md) và
[plan](docs/superpowers/plans/2026-12-21-phase-8-dat-ve.md), chờ duyệt. Chưa bắt đầu task P08; chưa sửa mã.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T01 Thử xác thực khu quản lý

Thời điểm: 21/12/2026. Task: P08-T01.

- Công việc thực hiện: thử Area MVC `/quan-ly-ve` dùng đăng nhập Backoffice Umbraco 17 với tài khoản quản trị và ba tài khoản MẪU (Biên tập viên, Xem đơn vé, Quản lý vé; tạo sau khi người dùng đồng ý, đã xóa).
- Kết quả đạt được: **chọn phương án A.** Cookie Backoffice đăng nhập được ở route ngoài `/umbraco` khi chính sách chỉ định scheme `UmbracoBackOffice`; `CurrentUser` của `IBackOfficeSecurityAccessor` là null ở route này nên chính sách tự tra người dùng và nhóm từ database. Người thiếu quyền nhận 403 (mặc định bị đưa về trang đăng nhập). Đổi nhóm, vô hiệu hóa, đăng xuất có hiệu lực ngay, kể cả phát lại cookie cũ.
- File thay đổi: [TicketAccess.cs](src/RedRiver.Entertainment.Core/Security/TicketAccess.cs), [TicketAccessTests.cs](tests/RedRiver.Entertainment.Core.Tests/TicketAccessTests.cs), [TicketAccessPolicy.cs](src/RedRiver.Entertainment.Web/Areas/QuanLyVe/TicketAccessPolicy.cs), [biên bản](docs/phase-8/thu-xac-thuc.md). Route thử đã xóa.
- Kiểm tra đã chạy: `dotnet test` bộ Core (TicketAccess 12 đạt); thử HTTP theo bảng trong biên bản.
- Kiểm tra chưa chạy: đăng nhập bằng giao diện trình duyệt rồi quay lại trang (không nhập mật khẩu vào trình duyệt); cookie hết hạn tự nhiên.
- Tồn đọng: 10 tài khoản `thu-*` đã vô hiệu hóa còn ở database dev từ các phase trước, chưa đụng tới.
- Tiếp theo: P08-T02 (mô hình dữ liệu và migration EF Core).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T02 Mô hình dữ liệu và migration

Thời điểm: 21/12/2026. Task: P08-T02.

- Công việc thực hiện: thêm EF Core vào `Ticketing`; viết năm thực thể, `TicketingDbContext` (schema `ticketing`), migration `InitialTicketing`, `TicketingComposer`, `TicketingMigrator` (chạy migration khi Umbraco ở `Run`), `TicketingOptions`, `TicketingDatabaseState`; dự án công cụ `tools/TicketingDesign` cho `dotnet-ef`; mục 5 tài liệu schema.
- Kết quả đạt được: chạy website ở dev, log `Đặt vé: cơ sở dữ liệu đã sẵn sàng`; năm bảng, `ticketing.__EFMigrationsHistory` và sáu ràng buộc CHECK có trong `RedRiverEntDev`; `dbo.rrEmailOutbox` còn nguyên (15 cột, 0 dòng), cột trùng ánh xạ.
- Quyết định kỹ thuật: (1) EF Core ghim `10.0.12` trùng bản Umbraco kéo; (2) gói `Microsoft.EntityFrameworkCore.Design` không vào `Ticketing` hay Web mà ở `tools/TicketingDesign` (ngoài solution), vì nó kéo thêm gói phụ thuộc; (3) `System.Security.Cryptography.Pkcs` ghim `10.0.13` (bản Umbraco đã kéo vào Web) vì SqlClient kéo bản `9.0.11` có cảnh báo lỗ hổng NU1902/NU1903, mà Release coi cảnh báo là lỗi; (4) tiền là `bigint`, trạng thái lưu chữ, giờ `datetime2` UTC, tên hạng và đơn giá sao chép vào `BookingItems`; (5) khóa ngoại `Restrict` để không xóa hạng đã có đơn.
- File thay đổi: [Directory.Packages.props](Directory.Packages.props), [dotnet-tools.json](dotnet-tools.json), [Ticketing/Model](src/RedRiver.Entertainment.Ticketing/Model), [Ticketing/Migrations](src/RedRiver.Entertainment.Ticketing/Migrations), [Web/Ticketing](src/RedRiver.Entertainment.Web/Ticketing), [tools/TicketingDesign](tools/TicketingDesign), [ModelTests.cs](tests/RedRiver.Entertainment.Ticketing.Tests/ModelTests.cs), `packages.lock.json` của Ticketing, Web và test.
- Kiểm tra đã chạy: `dotnet test` toàn solution Release (Core 208, Ticketing 14 đạt); build Release 0 cảnh báo; `dotnet restore --locked-mode`; `format.ps1 -Check`; `check:usync`; truy vấn `sys.tables`, `sys.check_constraints`, `sys.columns` ở dev; sinh script idempotent (192 dòng, không có `rrEmailOutbox`).
- Kiểm tra chưa chạy: hành vi khóa hàng, ràng buộc CHECK bị vi phạm, chèn vào `rrEmailOutbox` bằng EF (test tích hợp P08-T03); chạy migration trên database trống thứ hai.
- Tồn đọng: migration sinh bằng công cụ cần `dotnet format` ngay sau khi sinh (ghi trong tài liệu schema).
- Tiếp theo: P08-T03 (quy tắc và dịch vụ giữ chỗ).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T03 Dịch vụ giữ chỗ chống bán vượt

Thời điểm: 21/12/2026. Task: P08-T03.

- Công việc thực hiện: `SalesRules`, `BookingStatusRules`, `BookingCode`, `BookingForm`, `BookingTotals`; `BookingService`, `TicketCatalog`, giao diện `IBookingMailer` cho P08-T05; test đơn vị và test tích hợp trên LocalDB (`SqlFixture`, `[SqlFact]` bỏ qua có lý do khi không có LocalDB).
- Kết quả đạt được: khóa `UPDLOCK` mọi hạng của sự kiện theo thứ tự Id rồi mới đếm vé giữ nên các đơn cùng sự kiện xếp hàng, không deadlock; trùng key kiểm sau khóa và có chỉ mục duy nhất làm lớp dự phòng; trùng mã đơn thử lại tối đa 5 lần; lỗi soạn thư không làm mất đơn.
- Quyết định: form làm phẳng xuống dòng trong trường một dòng thay vì từ chối (như `ConsultForm`); trường mồi có giá trị thì không tạo bản nháp; `Ticketing` tham chiếu `Core` (không Umbraco).
- File thay đổi: [Rules](src/RedRiver.Entertainment.Ticketing/Rules), [Services](src/RedRiver.Entertainment.Ticketing/Services), [tests](tests/RedRiver.Entertainment.Ticketing.Tests).
- Kiểm tra đã chạy: 117 test Ticketing đạt; concurrency chạy ba lần liên tiếp đạt.
- Kiểm tra chưa chạy: trên bảng `rrEmailOutbox` thật của Umbraco (bảng thử tạo tay cùng cột); sẽ kiểm ở P08-T04 trên database dev.
- Tiếp theo: P08-T05 (soạn email), rồi P08-T04.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T05 Email đơn vé

Thời điểm: 21/12/2026. Task: P08-T05 (làm trước P08-T04 vì dịch vụ đặt vé cần bộ soạn thư).

- Công việc thực hiện: `BookingMail`, `BookingMailer`, `IBookingMailSettings`; `BookingMailSettings` ở Web đọc `Ticketing:Recipients:Orders`, `PublicBaseUrl`, `StaffBaseUrl` bằng `IOptionsMonitor`; đăng ký dịch vụ ở `TicketingComposer`; cấu hình mặc định `AcceptBookings=false`, bật ở `appsettings.Development.json` với địa chỉ `example.com`.
- Quyết định: thư khách có liên kết xác nhận chỉ khi có địa chỉ gốc hợp lệ http(s); nếu không chỉ có mã đơn. Soạn thư lỗi không làm mất đơn.
- File thay đổi: [Mail](src/RedRiver.Entertainment.Ticketing/Mail), [BookingMailSettings.cs](src/RedRiver.Entertainment.Web/Ticketing/BookingMailSettings.cs), [TicketingComposer.cs](src/RedRiver.Entertainment.Web/Ticketing/TicketingComposer.cs), appsettings.
- Kiểm tra đã chạy: 131 test Ticketing đạt; build không cảnh báo.
- Kiểm tra chưa chạy: gửi qua SMTP giả (P08-T07).
- Tiếp theo: P08-T04.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T04 Form đặt vé và trang xác nhận

Thời điểm: 21/12/2026. Task: P08-T04.

- Công việc thực hiện: `EventRules.WithBooking` và `BookingPhase` ở Core (hành vi Phase 5 giữ nguyên khi không có cấu hình bán); `EventResolver`, `BookingController`, `BookingConfirmationController` (trang ảo Umbraco, gắn Trang chủ để dùng layout), `BookingRateLimiter` (bộ đếm riêng); `BookingLookup` (so sánh mã truy cập thời gian hằng); khối vé `BookingPanel`, `booking.ts`, `booking.css`; 38 mục Dictionary mới cùng 4 nhóm cha (`Ticket.*`, `TicketStatus.Closed`, `BookingMsg.*`, `BookingErr.*`, `BookingConfirm.*`, `BookingStatus.*`); mở rộng `frontend-logic` và `EventRulesTests`.
- Quyết định: nhập Dictionary vào database dev bằng cấu hình tạm `uSync__Settings__ImportAtStartup=Settings` trong `.claude/launch.json` (file cục bộ, không vào Git), đúng quy trình uSync, không sửa tay database. Khối vé tra cấu hình bán chỉ khi `Ticketing:AcceptBookings` bật; lỗi cơ sở dữ liệu thì trang quay về nút liên hệ.
- Dữ liệu thử đã ghi vào `RedRiverEntDev` (đã được người dùng đồng ý, dọn ở P08-T07): một cấu hình bán cho sự kiện MẪU "Đặt chỗ trên website", hai hạng MẪU, hai đơn MẪU, bốn thư trong hàng đợi.
- File thay đổi: [Site/EventPageView.cs](src/RedRiver.Entertainment.Web/Site/EventPageView.cs), [Ticketing](src/RedRiver.Entertainment.Web/Ticketing), [Views](src/RedRiver.Entertainment.Web/Views), [Frontend](src/RedRiver.Entertainment.Web/Frontend), [Dictionary](src/RedRiver.Entertainment.Web/uSync/v17/Dictionary).
- Kiểm tra đã chạy: test và thử giao diện như bảng bằng chứng; build Release không cảnh báo; format sạch.
- Kiểm tra chưa chạy: ảnh chụp, tắt script, màn hình hẹp, bàn phím, 429, SMTP giả (P08-T07).
- Tiếp theo: P08-T06.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T06 Khu quản lý đặt vé

Thời điểm: 21/12/2026. Task: P08-T06.

- Công việc thực hiện: dịch vụ `BookingAdmin` (cấu hình, hạng vé, danh sách, chi tiết, đổi trạng thái, gửi lại thư, thống kê), `BookingFilter`, `BookingExport`, `CsvSafe` ở Ticketing; `TicketAdminController`, mô hình và view Razor, `quan-ly-ve.css` ở Area `QuanLyVe`; `TicketAccessResolver` dùng chung cho chính sách và nút ẩn/hiện; trang 403 ngắn gọn; `EventResolver` thêm `Bookable`/`Describe`.
- Quyết định: quyền ghi kiểm bằng chính sách `Manage` trên từng hành động POST, nút chỉ ẩn thêm cho giao diện; log chỉ ghi id đơn, tên tài khoản, hành động; CSV tối đa 5000 dòng, ô bắt đầu bằng `= + - @` được thêm dấu nháy đơn; tạo cấu hình bán vé chỉ cho sự kiện đang chọn "Đặt chỗ trên website".
- File thay đổi: [Ticketing](src/RedRiver.Entertainment.Ticketing), [QuanLyVe](src/RedRiver.Entertainment.Web/Areas/QuanLyVe), [BookingAdminTests.cs](tests/RedRiver.Entertainment.Ticketing.Tests/BookingAdminTests.cs), [BookingAdminPureTests.cs](tests/RedRiver.Entertainment.Ticketing.Tests/BookingAdminPureTests.cs).
- Kiểm tra đã chạy: Core 213 và Ticketing 160 test đạt; build Release 0 cảnh báo; format và check-razor-format đạt; thử 3 tài khoản MẪU (xem bằng chứng task).
- Kiểm tra chưa chạy: ảnh chụp, màn hình hẹp, bàn phím (P08-T07).
- Tiếp theo: P08-T07.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — P08-T07 Kiểm thử tích hợp và báo cáo kết thúc

Thời điểm: 21/12/2026. Task: P08-T07.

- Công việc thực hiện: rà bảng kiểm thử spec mục 9, thử trình duyệt hai ngôn ngữ (bốn trạng thái, đặt vé, mồi, tần suất, token sai, màn hình hẹp), SMTP giả cổng 2525, phân quyền ba tài khoản MẪU, rà code mức vừa, dọn dữ liệu thử, viết biên bản và báo cáo kết thúc.
- File thay đổi: [bien-ban-kiem-tra.md](docs/phase-8/bien-ban-kiem-tra.md), nhật ký.
- Kiểm tra đã chạy: Core 213, Ticketing 160 đạt; build Release 0 cảnh báo; `verify-development.ps1`, `check-tracking` đạt.
- Kiểm tra chưa chạy: ảnh lưu repo, trình đọc màn hình, email thật.
- Tiếp theo: người dùng duyệt Phase 8.

#### Báo cáo kết thúc Phase 8 — Module đặt vé bản khung

- Thời gian bắt đầu: 21/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 21/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Đã làm:** P08-T01 đến T07: thử xác thực và chọn phương án A (Area MVC dùng cookie Backoffice), schema `ticketing` và migration EF Core, dịch vụ giữ chỗ chống bán vượt, form đặt vé và trang xác nhận, email đơn vé, khu quản lý `/quan-ly-ve`, kiểm thử tích hợp.

**Đạt được:** Khách chọn hạng vé và gửi đơn ở trang sự kiện chế độ "Đặt chỗ trên website" (hai ngôn ngữ, có hoặc không script); đơn lưu cùng giao dịch với hai thư (khách, người phụ trách) rồi gửi qua hàng đợi Phase 7. Giá và tên hạng lấy từ database; 50 yêu cầu đồng thời không bán vượt; trang xác nhận chỉ mở với đúng mã và token. Nhân viên (nhóm Quản lý vé, Xem đơn vé) cấu hình bán, hạng vé, lọc và tìm đơn, đổi trạng thái có lịch sử, gửi lại thư lỗi, xuất CSV. Nhánh `phase-8` tách từ `phase-7`, chưa đẩy lên.

| Nội dung kiểm tra                     | Cách kiểm tra                    | Kết quả       | Bằng chứng                                    |
| ------------------------------------- | -------------------------------- | ------------- | --------------------------------------------- |
| Format, build Release, test           | `format.ps1`, `dotnet test`      | Đạt           | 213 Core, 160 Ticketing, 0 cảnh báo           |
| Bán vượt, đồng thời, gửi lặp          | Test tích hợp LocalDB            | Đạt           | [Biên bản](docs/phase-8/bien-ban-kiem-tra.md) |
| Bốn trạng thái khối vé, đặt vé, mồi   | Trình duyệt, API, hai ngôn ngữ   | Đạt           | Biên bản                                      |
| Tần suất, 404 sai token, màn hình hẹp | API, trình duyệt 375 px          | Đạt           | Biên bản                                      |
| SMTP giả cổng 2525                    | Tiến trình giả, 4 thư            | Đạt           | Biên bản                                      |
| Quyền khu quản lý                     | Ba tài khoản MẪU, POST trực tiếp | Đạt           | Biên bản                                      |
| Email thật, IP thật sau proxy         | Chạy thử                         | Chưa kiểm tra | Phase 11                                      |
| Trình đọc màn hình, điện thoại thật   | Thử tay                          | Chưa kiểm tra | Phase 10                                      |

**Rà code (mức vừa):** không có lỗi quan trọng. Lỗi nhỏ chưa sửa: ngày giờ sai định dạng ở cấu hình bán bị đọc thành trống;
xuất CSV cắt 5000 dòng không cảnh báo; tra quyền hai lần mỗi yêu cầu; giới hạn tần suất theo IP kết nối (cần `ForwardedHeaders` sau proxy).

**Thay đổi so với kế hoạch:** `Ticketing` tham chiếu `Core` (vẫn không tham chiếu Umbraco); thêm 38 mục Dictionary (`Ticket.*`, `BookingMsg.*`, `BookingErr.*`, `BookingConfirm.*`, `BookingStatus.*`); thêm cấu hình `Ticketing:*` (mặc định tắt bán).

**Tồn đọng và cần quyết định:** dữ liệu thử ở dev (cấu hình bán, hạng, đơn, thư, ba tài khoản MẪU) đã xóa sạch bằng SQL; cần hạng vé, giá, người nhận đơn, hướng dẫn thanh toán và chính sách hủy/đổi thật (DL-06, DL-19, DL-20); thẻ sự kiện ở trang danh sách còn nhãn Phase 5 "Sắp mở bán" cho chế độ website; form không script khi lỗi không giữ dữ liệu đã gõ; SMTP và IP thật ở Phase 11.

**Xem tại:** khu quản lý `/quan-ly-ve` (cần tài khoản nhóm Quản lý vé hoặc Xem đơn vé), trang sự kiện chế độ website; [biên bản](docs/phase-8/bien-ban-kiem-tra.md).

**Bước tiếp theo:** người dùng duyệt Phase 8; Phase 9 ở phiên riêng.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 8 — Người dùng duyệt

Người dùng duyệt Phase 8 trong chat và yêu cầu đẩy nhánh `phase-8` lên `origin`. Phase 9 chưa bắt đầu.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — Bắt đầu

Người dùng duyệt Phase 8 và ra lệnh bắt đầu Phase 9 ("ok" cho hướng thiết kế tóm tắt). Tạo nhánh `phase-9` từ `phase-8` (chưa đẩy). Rà phụ thuộc: Phase 5–8 đã xong và đã duyệt; Phase 5–7 chưa gộp vào `main`.

- **Đã làm:** viết [spec](docs/superpowers/specs/2026-12-21-phase-9-noi-dung-seo-design.md) và [plan](docs/superpowers/plans/2026-12-21-phase-9-noi-dung-seo.md). Chưa bắt đầu task P09, chưa sửa mã, chưa ghi vào database.
- **Phát hiện khi rà:** nội dung thật và quyền dùng ảnh (DL-23) vẫn chờ công ty, nên T01/T02/T03 chỉ đạt Hoàn thành kỹ thuật — chờ nội dung/duyệt; T04 (SEO), T05 (chuyển URL) làm hoàn chỉnh; T06 chỉ làm công cụ (xem trước), không xóa bộ demo trong phase này. Hiện chỉ có `robots.txt` chặn toàn bộ và `SeoHead` cơ bản; chưa có sitemap, canonical, hreflang, JSON-LD.
- **Kiểm tra:** chưa chạy mã (chỉ tài liệu); `node scripts/check-tracking.mjs` và `npx prettier --write` cho tài liệu.
- **Tiếp theo:** người dùng duyệt spec và plan; sau đó Task 0 (mốc `dotnet test`) rồi T05, T04.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T05 Chuyển URL cũ

Thời điểm: 21/12/2026. Task: P09-T05. Người dùng duyệt spec và plan Phase 9 ("Duyệt, bắt đầu").

- **Mốc ban đầu:** `dotnet test` Core 213, Ticketing 160 đều đạt (cần nạp `scripts/Initialize-Environment.ps1` để dùng SDK 10.0.404; máy chỉ có 11.0.100 ở đường dẫn mặc định).
- **Công việc:** bảng chuyển URL Phase 0 thành mã; kiểm tra bằng script trên website chạy thật.
- **File:** [LegacyRedirects.cs](src/RedRiver.Entertainment.Core/Site/LegacyRedirects.cs), [LegacyRedirectMiddleware.cs](src/RedRiver.Entertainment.Web/Site/LegacyRedirectMiddleware.cs), [Program.cs](src/RedRiver.Entertainment.Web/Program.cs), [LegacyRedirectsTests.cs](tests/RedRiver.Entertainment.Core.Tests/LegacyRedirectsTests.cs), [check-redirects.mjs](scripts/check-redirects.mjs) và test, [kết quả kiểm tra](docs/phase-9/kiem-tra-chuyen-url.md).
- **Quyết định:** gốc `/` đổi từ 302 sang 301 vì bảng Phase 0 ghi 301 (trình duyệt có thể ghi nhớ chuyển hướng); `check-redirects.mjs` đọc thẳng bảng trong tài liệu Phase 0, còn test C# giữ một bản sao độc lập, hai nơi đối chiếu nhau qua lần chạy trên website; `redirectRecord` (CMS) chưa dùng, để dành cho 301 thêm sau phát hành.
- **Kiểm tra đã chạy:** `dotnet test` Core 248, Ticketing 160 đạt; `node --test` cho script đạt; `check-redirects.mjs` trên bản Release ở môi trường Development: 0/57 lượt không đạt.
- **Kiểm tra chưa chạy:** Staging/Production (chưa có); `npm run check` đầy đủ chạy ở cuối phase.
- **Format:** `scripts/format.ps1` và prettier cho file mới/sửa.
- **Tiếp theo:** P09-T04 (SEO).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T04 Thiết lập SEO

Thời điểm: 21/12/2026. Task: P09-T04.

- **Rà trước khi làm:** `SeoHead.cshtml` chỉ có title, description và noindex; `robots.txt` chỉ ở môi trường không phải Production (Disallow tất cả); chưa có canonical, hreflang, Open Graph, sitemap, JSON-LD. `ICompSeo` đã có seoTitle, seoDescription, seoImage, seoNoIndex, seoShareTitle.
- **Công việc:** phần thuần ở Core (`SeoUrls`, `RobotsTxt`, `SitemapBuilder`, `JsonLd`); phần Web (`SeoOptions`, `SeoHeadFactory`, `SeoStructuredData`, `SeoEndpoints`, `SeoHead.cshtml`, trang sự kiện và bài viết đặt JSON-LD vào `SeoExtras`); `scripts/check-seo.mjs`.
- **Quyết định:** thêm khóa riêng `Seo:PublicBaseUrl` thay vì dùng `Ticketing:PublicBaseUrl` (khác nghĩa, tránh ràng buộc nhau); không suy canonical từ Host; canonical không kèm chuỗi truy vấn (trang phân trang canonical về trang không tham số — chấp nhận được, ghi nhận); sitemap trả 503 khi chưa cấu hình tên miền; mô tả og lấy từ SEO hoặc mô tả mặc định, thiếu thì bỏ thẻ; ảnh chia sẻ dự phòng là logo tĩnh `/assets/brand/redriver-logo-stacked.png` (chưa phải ảnh 1200×630 chuyên dụng — chờ ảnh duyệt); Staging/Production để `Seo:PublicBaseUrl` trống đến khi có tên miền (DL-09); tên quy ước `_camelCase` cho hằng và trường tĩnh riêng theo `.editorconfig`.
- **Sửa lỗi tìm thấy khi chạy:** sitemap ban đầu chỉ có 2 URL (duyệt cây cần `DescendantsOrSelf("*")` ngoài ngữ cảnh yêu cầu) và khai báo UTF-16; thẻ JSON-LD bị Razor mã hóa dấu `+` trong `type`; đã sửa và thêm test mã hóa UTF-8.
- **Kiểm tra đã chạy:** `dotnet test` Core 271, Ticketing 160; `node --test scripts/*.test.mjs` 114; `check-seo.mjs` trên bản Release (Development): 78 URL, 0 không đạt; `npm run format:check`, `lint:razor`, `check:tracking` đạt.
- **Kiểm tra chưa chạy:** nhánh Production của robots chạy thật; `offers` từ hạng vé thật (chưa có hạng vé ở database dev); kiểm tra bằng công cụ xác thực JSON-LD ngoài mạng (không gửi dữ liệu ra ngoài).
- **Tiếp theo:** P09-T06 (công cụ dọn dữ liệu và kiểm tra trước phát hành).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T06 Công cụ dọn dữ liệu và kiểm tra trước phát hành

Thời điểm: 21/12/2026. Task: P09-T06 (phần công cụ; chưa chạy xóa thật theo spec).

- **Công việc:** `scripts/demo-manifest.mjs` (danh sách dùng chung, `nodeId` xuất từ `seed-noi-dung.mjs`), `scripts/clean-dev-data.mjs`, `scripts/check-release-content.mjs`, test, [hướng dẫn](docs/van-hanh/don-du-lieu-phat-trien.md).
- **Quyết định:** node cố định (Trang chủ, Giới thiệu…) không xóa vì website thật dùng lại cấu trúc đó; xóa node chỉ chuyển vào thùng rác mặc định (khôi phục được); bảng đơn/tư vấn xóa toàn bộ dòng vì database development chỉ có dữ liệu thử, trong một giao dịch và chỉ sau `--execute`; tài khoản thử chỉ liệt kê (Umbraco không cho xóa tài khoản đã đăng nhập); ô chờ công ty dùng dạng `[chờ công ty: …]` để máy dò được.
- **Xem trước đã chạy (chỉ đọc, qua Management API và sqlcmd, không in dữ liệu khách):** 31 node MẪU còn tồn tại; các bảng `ticketing.*`, `rrConsultRequest`, `rrEmailOutbox` đều 0 dòng; 10 tài khoản thử. Không ghi gì vào database.
- **Lưu ý môi trường:** công cụ Bash của phiên không thấy LocalDB đang chạy (báo Stopped, không khởi động được); chạy các script cần LocalDB từ công cụ PowerShell hoặc terminal của người dùng.
- **Kiểm tra đã chạy:** `node --test` cho hai script mới đạt; `check-release-content` trên website dev: 78 trang, 62 còn dấu hiệu MẪU/SAMPLE (đúng kỳ vọng).
- **Chưa chạy:** `clean-dev-data.mjs --execute` (cố ý, chờ nội dung thật và đồng ý của người dùng); `check-release-content.mjs --api` (cần đăng nhập Backoffice; làm cùng P09-T01).
- **Tiếp theo:** P09-T02 (Media demo, chạy xem trước).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T02 Media demo (mã xong, chờ đồng ý ghi database)

Thời điểm: 21/12/2026. Task: P09-T02.

- **Phát hiện:** loại Media `Image` chỉ có tệp và kích thước, không có ô văn bản thay thế (alt); mọi ảnh trên trang đang render alt rỗng. Điểm lấy nét đã có sẵn trong Image Cropper; chú thích đã có ở banner và khối thư viện. Kế hoạch yêu cầu alt cho mỗi ảnh, nên đã hỏi người dùng.
- **Quyết định của người dùng (chat):** thêm hai ô `altTextVi`, `altTextEn` vào loại Image qua uSync và cho `ImageView` tự lấy alt theo ngôn ngữ trang. Không thêm loại trang, không đổi baseline 74 task.
- **Quyết định của người thực hiện:** thiếu alt ở một ngôn ngữ thì dùng alt ngôn ngữ còn lại (đọc được còn hơn rỗng); alt do nơi gọi truyền vào (ví dụ tên nghệ sĩ) vẫn ưu tiên; ngôn ngữ lấy từ `CultureInfo.CurrentUICulture` của yêu cầu (kiểm tra thực tế sau khi nhập alt); chọn 14 ảnh từ ảnh cũ mức A, bỏ ảnh có người nhận diện được (mức B) và một ảnh trùng gần như nguyên; chỉ có ảnh sân khấu, hội trường và bàn tiệc, nên các không gian Quầy bar, Phòng VIP, Thiết bị dùng ảnh gần nghĩa và alt mô tả đúng cảnh trong ảnh (không gọi sai thành quầy bar); công cụ nén dùng System.Drawing có sẵn, không thêm gói.
- **File:** [AltText.cs](src/RedRiver.Entertainment.Core/Site/AltText.cs), [ComponentViews.cs](src/RedRiver.Entertainment.Web/Site/ComponentViews.cs), [image.config](src/RedRiver.Entertainment.Web/uSync/v17/MediaTypes/image.config), [Image.generated.cs](src/RedRiver.Entertainment.Web/Models/Generated/Image.generated.cs), [demo-images.json](scripts/demo-images.json), [demo-images.mjs](scripts/demo-images.mjs), [prepare-demo-images.ps1](scripts/prepare-demo-images.ps1), [seed-demo-media.mjs](scripts/seed-demo-media.mjs); `demo-manifest`, `clean-dev-data` và `check-release-content` xử lý thêm thư mục Media `Demo`.
- **Kiểm tra đã chạy:** Core 279, Ticketing 160; `node --test` 137; `check-usync`, `lint:razor`, format đạt; xem trước tải ảnh (chỉ đọc).
- **Chưa chạy:** nhập uSync vào database dev và tải ảnh (chờ đồng ý ngay trước khi chạy); kiểm tra alt trên trang.
- **Tiếp theo:** sau khi được đồng ý: nhập uSync, tải ảnh, kiểm tra alt; rồi P09-T01.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T02 Media demo (đã ghi database dev)

Người dùng đồng ý trong chat ghi hai việc vào database development (nhập uSync cho hai ô alt, tải 14 ảnh demo).

- **Đã làm:** khởi động website một lần với `uSync__Settings__ImportAtStartup=Settings` (cấu hình chạy riêng `rrent-usync` trong `.claude/launch.json`, tệp cục bộ không vào Git): uSync báo 1 thay đổi; chạy `seed-demo-media.mjs --execute`: tạo 14 ảnh trong thư mục Media `Demo`; dừng website rồi chạy lại cấu hình thường.
- **Kiểm tra:** đọc lại ảnh `demo-stage-wide`: alt VI/EN, điểm lấy nét, kích thước, phục vụ HTTP 200; thư mục có 14 ảnh. Kiểm tra alt trên trang chưa làm được vì chưa có trang dùng ảnh demo (làm ở P09-T01).
- **Lưu ý:** database dev đã có thêm 15 mục Media (1 thư mục + 14 ảnh); xóa bằng `clean-dev-data.mjs` (thư mục `Demo` nằm trong danh sách).
- **Tiếp theo:** P09-T01 (nội dung demo).

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T01 Nội dung demo (đã ghi database dev)

Người dùng đồng ý trong chat ghi demo và chuyển node MẪU vào thùng rác (khôi phục được).

- **Đã làm:** `seed-demo.mjs` (xem trước theo mặc định) và nội dung trong `scripts/demo-content/`; chạy `--execute --replace-samples`: 22 node demo, 12 trang cố định điền chữ, hạng vé cho 3 sự kiện qua `sqlcmd`, xuất bản, 31 node MẪU vào thùng rác.
- **Lỗi gặp khi chạy và cách sửa:** loại dữ liệu (không có ô `heroTitle`) bị từ chối → chỉ thêm tiêu đề cho trang; ô `ageLimit` theo ngôn ngữ nhưng khai báo dùng chung → đổi thành cặp VI/EN; SQL khai báo `@id` nhiều lần → khai báo một lần; số liệu cố định hiện lại ở lần xem trước vì chuỗi "Demo — chưa xác nhận" bị coi là chữ mẫu → chỉ coi MẪU/SAMPLE là thay được. Lần chạy lỗi dừng giữa chừng không để lại dữ liệu hỏng (chạy lại bỏ qua phần đã có).
- **Quyết định của người thực hiện:** không tạo đối tác (không có logo thật, không đặt tên thương hiệu giả); nghệ sĩ là tên giả định không trùng người thật, không có ảnh; sự kiện chưa mở bán dùng `OpenFromUtc` tương lai để thử trạng thái "mở bán sau"; không thử đặt vé thật để khỏi ghi thêm đơn vé vào database (đã thử ở Phase 8).
- **Phát hiện (Phase 8, chưa sửa):** thẻ sự kiện ở danh sách/trang chủ/trang không gian hiện "Sắp mở bán" cho sự kiện đặt vé trên website dù trang chi tiết hiện "Đang mở đặt chỗ"; nguyên nhân: thẻ không hỏi `TicketCatalog`. Đề xuất sửa riêng (đưa trạng thái bán vào bốn nơi dựng thẻ, có test) trước khi công bố.
- **File:** [seed-demo.mjs](scripts/seed-demo.mjs), [demo-content](scripts/demo-content), [seed-demo.test.mjs](scripts/seed-demo.test.mjs), [demo-manifest.mjs](scripts/demo-manifest.mjs), [noi-dung-demo.md](docs/phase-9/noi-dung-demo.md).
- **Kiểm tra đã chạy:** `node --test` 148; `check-seo` 0 lỗi; `check-redirects` 0 lỗi; `check-release-content` 0 dấu hiệu MẪU; xem trang chủ, chi tiết sự kiện, danh sách ở màn hình hẹp.
- **Tiếp theo:** P09-T03 (chính sách bảo mật và điều khoản nháp), rồi kiểm tra tổng và báo cáo cuối phase.

### 21/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 9 — P09-T03 Chính sách nháp (đã ghi database dev)

Người dùng đồng ý trong chat nhập uSync nhãn mới và điền hai trang chính sách vào database dev.

- **Phát hiện:** `policyPage.cshtml` chỉ dựng banner; `body` và `updatedOn` chưa hiển thị ở bất kỳ trang nào (kể cả Phase 5). Đã thêm `PolicyPageView`, view hiển thị (ngày, mục lục từ 3 mục, thân bài) và nhãn `Policy.Updated` (VI/EN, uSync).
- **Đã làm:** soạn nháp theo dữ liệu hệ thống thật sự thu thập (form tư vấn Phase 7, đặt vé Phase 8, không cookie quảng cáo/phân tích); ô công ty phải điền theo dạng `[chờ công ty: …]` / `[pending company: …]`; điền vào `privacy`, `terms` qua `seed-demo.mjs` (ô `force` cho ngày cập nhật), xuất bản.
- **Quyết định của người thực hiện:** không thêm mã DL mới vì các ô đều thuộc DL-03, 20, 21, 28; chính sách hủy/đổi vé nằm trong điều khoản; căn cứ pháp lý để ô chờ pháp chế thay vì tự trích dẫn điều luật.
- **Kiểm tra đã chạy:** Core 279, Ticketing 160; `node --test` 150; `lint:razor` đạt; `check-usync` đạt; `check-seo` 56 URL 0 lỗi; `check-release-content` báo 4 trang có ô chờ (đúng kỳ vọng); xem trang VI ở màn hình thường.
- **Tiếp theo:** kiểm thử tổng và báo cáo cuối Phase 9.

<a id="bao-cao-phase-9"></a>

#### Báo cáo kết thúc Phase 9 — Nội dung, SEO và chuyển dữ liệu

- Thời gian bắt đầu: 21/12/2026 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 21/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt.

**Đã làm:** P09-T01 đến T06: chuyển URL cũ (301/410), SEO (canonical, hreflang, Open Graph, sitemap, robots, JSON-LD), công cụ dọn dữ liệu và kiểm tra trước phát hành, ảnh demo nén kèm alt VI/EN và điểm lấy nét (thêm hai ô alt vào loại Image), bộ nội dung demo hai ngôn ngữ (22 node mới, 14 trang cố định điền chữ, hạng vé cho 3 sự kiện, địa điểm tầng 6 Sông Hồng Gamuda), bản nháp chính sách bảo mật và điều khoản, phần hiển thị nội dung cho trang chính sách.

**Đạt được:** Địa chỉ cũ chuyển đúng sang trang mới; mọi trang có canonical, hreflang vi/en/x-default, thẻ chia sẻ, sitemap 56 URL và JSON-LD sự kiện/bài viết (giá lấy từ hạng vé thật); `robots.txt` chặn toàn bộ ở môi trường không phải Production. Database dev có đủ nội dung để xem toàn bộ trang ở cả hai ngôn ngữ; 31 node MẪU đã vào thùng rác. Nhánh `phase-9` tách từ `phase-8`, chưa đẩy lên.

| Nội dung kiểm tra                       | Cách kiểm tra                          | Kết quả       | Bằng chứng                                                               |
| --------------------------------------- | -------------------------------------- | ------------- | ------------------------------------------------------------------------ |
| Build Release, test C#                  | `dotnet build`, `dotnet test`          | Đạt           | 0 cảnh báo; Core 279, Ticketing 160                                      |
| Script, định dạng, theo dõi             | `npm run check`, `node --test`         | Đạt           | 150 test script; `check-tracking` 74 task                                |
| Chuyển URL cũ                           | `check-redirects.mjs` trên website dev | Đạt           | 19 dòng, 57 lượt, 0 lỗi; [kết quả](docs/phase-9/kiem-tra-chuyen-url.md)  |
| SEO                                     | `check-seo.mjs` trên website dev       | Đạt           | 56 URL 0 lỗi; [kết quả](docs/phase-9/kiem-tra-seo.md)                    |
| Alt ảnh đúng ngôn ngữ, JSON-LD `offers` | curl `/vi`, `/en`                      | Đạt           | [Nội dung demo](docs/phase-9/noi-dung-demo.md)                           |
| Trang chính sách hiển thị               | Trình duyệt, curl                      | Đạt           | [Chính sách chờ duyệt](docs/phase-9/chinh-sach-cho-duyet.md)             |
| `check-release-content`                 | Quét sitemap                           | Báo 4 trang   | Chỉ ô chờ công ty ở chính sách; chữ demo không đánh dấu nên không bị bắt |
| Production robots, `PublicBaseUrl` thật | Chạy thử                               | Chưa kiểm tra | Chỉ test đơn vị; cần tên miền (DL-09), Phase 11                          |
| Đặt vé thật với SMTP giả                | Thử tay                                | Chưa chạy     | Không ghi thêm đơn vé; đã thử ở Phase 8                                  |
| Lighthouse, trình đọc màn hình          | Công cụ                                | Chưa kiểm tra | Phase 10                                                                 |

**Rà code (tự rà, không có reviewer độc lập):** không thấy lỗi quan trọng sau khi sửa các lỗi gặp khi chạy (ghi trong nhật ký từng task). Lỗi nhỏ chưa sửa: thẻ sự kiện ở danh sách, trang chủ và trang không gian còn nhãn "Sắp mở bán" dù trang chi tiết đang mở đặt chỗ (đã ghi từ Phase 8); canonical của trang phân trang về trang không tham số; ảnh chia sẻ dự phòng là logo, chưa có ảnh 1200×630.

**Thay đổi so với kế hoạch:** thêm hai ô `altTextVi`, `altTextEn` vào loại Image (người dùng chọn); thêm view cho trang chính sách và nhãn `Policy.Updated`; `/` chuyển 301 thay vì 302; khóa `Seo:PublicBaseUrl` riêng; T06 chỉ làm công cụ, không xóa thật; T01–T03 không đánh dấu Hoàn thành vì thiếu nội dung và duyệt. Baseline 74 task không đổi.

**Tồn đọng và cần quyết định:** công ty giao nội dung thật, bản dịch Anh hiệu đính, quyền dùng ảnh (DL-23) và ảnh mới cho Phòng VIP, Quầy bar, thiết bị; điền và duyệt chính sách (DL-03, 20, 21, 28); đối tác công bố (DL-22); xác nhận bỏ 8 bài cũ (DL-25); tên miền (DL-09). Khi có nội dung thật: chạy `clean-dev-data.mjs` (xem trước rồi `--execute` sau khi được đồng ý), nhập nội dung thật, chạy `check-release-content.mjs`. Cần quyết định có sửa nhãn thẻ sự kiện trước phát hành không.

**Xem tại:** website dev `https://localhost:44397` (`/vi/`, `/en/`, `/vi/events/new-year-gala/`, `/vi/privacy/`); [nội dung demo](docs/phase-9/noi-dung-demo.md), [chính sách chờ duyệt](docs/phase-9/chinh-sach-cho-duyet.md), [kiểm tra SEO](docs/phase-9/kiem-tra-seo.md), [kiểm tra chuyển URL](docs/phase-9/kiem-tra-chuyen-url.md), [dọn dữ liệu](docs/van-hanh/don-du-lieu-phat-trien.md).

**Bước tiếp theo:** người dùng duyệt Phase 9; Phase 10 ở phiên riêng.

### 22/12/2026 01:34 (Asia/Bangkok, UTC+07:00) — Phase 10 — Bắt đầu

Người dùng hỏi về Phase 10, duyệt hướng thiết kế tóm tắt, việc thêm `lighthouse`, `@playwright/test`, `axe-core`, duyệt spec và plan, chọn cách chạy Native. Tạo nhánh `phase-10` từ `phase-9` (chưa đẩy; spec và plan đã nằm trong lịch sử).

- **Đã làm:** [spec](docs/superpowers/specs/2026-12-22-phase-10-kiem-thu-nghiem-thu-design.md), [plan](docs/superpowers/plans/2026-12-22-phase-10-kiem-thu-nghiem-thu.md); mốc ban đầu. Chưa bắt đầu task P10, chưa sửa mã, chưa ghi vào database.
- **Mốc ban đầu (Release):** `dotnet build` 0 cảnh báo; Core 279, Ticketing 160; `node --test scripts/*.test.mjs` 150; `npm run check` đạt; `check-tracking` 74 task (37 hoàn thành). Lưu ý: cần `. ./scripts/Initialize-Environment.ps1` để dùng SDK 10.0.404 (shell mặc định chỉ thấy SDK 11).
- **Phát hiện khi rà:** T06 không thể Hoàn thành khi nội dung thật chưa vào; T01–T03 đo trên bộ demo. Safari/iPhone thật và trình đọc màn hình chỉ làm tay được.
- **Tiếp theo:** Task 1 (công cụ kiểm thử), rồi T04, T05, sửa nhãn thẻ sự kiện, T01, T03, T02, T06.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — Công cụ kiểm thử

- **Đã làm:** thêm devDependency `lighthouse` 13.9, `@playwright/test` 1.66, `axe-core` 4.14 (đúng danh sách người dùng duyệt); tải chromium, firefox, webkit vào `%LOCALAPPDATA%\ms-playwright` (thư mục này hiện 1,6 GB, gồm các bản Playwright khác nếu đã có từ trước; ngoài Git); `scripts/test-target.mjs` (`assertLocalTarget` từ chối mọi địa chỉ ngoài localhost, kể cả `localhost.evil.com` và địa chỉ có user@); `tests/e2e/playwright.config.mjs` (4 dự án: chrome, msedge, firefox, webkit; kết quả ghi vào `artifacts/`); lệnh `test:e2e`, `perf:lighthouse`, `check:a11y` (hai lệnh sau chưa có script, tạo ở Task 6 và 7); `.gitignore` thêm `test-results/`, `playwright-report/`, `*.bak`; hướng dẫn [chạy kiểm thử](docs/van-hanh/chay-kiem-thu.md).
- **Quyết định của người thực hiện:** `.gitignore` không được Prettier format (không có parser), giữ nguyên; `esbuild` có cảnh báo `allowScripts` của npm đã có từ trước, không đổi.
- **Kiểm tra đã chạy:** `node --test scripts/test-target.test.mjs` 3 test đạt (đã xem thất bại khi chưa có module); `npm run check` đạt.
- **Tiếp theo:** Task 2 (P10-T04).

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T04 Chất lượng mã và migration

Người dùng đồng ý trong chat chạy thật ba kịch bản trên LocalDB (database tạm, chỉ đọc `RedRiverEntDev`).

- **Đã làm:** `scripts/check-migration.mjs` (+ test, 6): kịch bản `empty`, `data`, `script`; chỉ chấp nhận `RedRiverEntMigEmpty`, `RedRiverEntMigData`. Chạy thật cả ba: đạt. Quét bí mật, `dotnet format`, kiểm tra lỗ hổng NuGet/npm: sạch.
- **Lỗi gặp khi chạy và cách sửa:** `COMPRESSION` không có trên LocalDB Express; restore vào thư mục tạm và dấu `/` bị lỗi 5105 (đổi sang thư mục dữ liệu mặc định, dấu `\`); **một lần báo Đạt sai** vì truy vấn thiếu `SET NOCOUNT ON` nên không đọc được số dòng (so sánh rỗng) — đã sửa, thêm `requireCounts` có test và chạy lại.
- **Quyết định của người thực hiện:** kịch bản `empty` chỉ yêu cầu `/umbraco` không lỗi 5xx (spec ghi `/vi` 200, nhưng database trống chưa có nội dung nên không có trang `/vi`); áp script EF lên bản có dữ liệu nằm trong kịch bản `data`, kịch bản `script` chỉ dùng database trống.
- **Phát hiện:** chưa có tiêu đề bảo mật toàn trang (CSP, HSTS, nosniff, chống nhúng khung) → sổ tồn đọng, _Phải sửa trước công bố_.
- **File:** [check-migration.mjs](scripts/check-migration.mjs), [check-migration.test.mjs](scripts/check-migration.test.mjs), [biên bản](docs/phase-10/kiem-tra-chat-luong-ma-migration.md).
- **Tiếp theo:** Task 3 (P10-T05 sao lưu và phục hồi); chạy lại kịch bản `data` khi dev có đơn thử.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T05 Sao lưu và phục hồi

Người dùng đồng ý trong chat chạy thật diễn tập (và chạy lại kịch bản `data` của T04 sau khi tách mã dùng chung).

- **Đã làm:** `scripts/rehearse-backup.mjs` (+ test, 4), tách `localdb.mjs` (tiện ích LocalDB, chung với `check-migration.mjs`) và `dev-site.mjs` (chạy website trên database chỉ định); quy trình [sao lưu và phục hồi](docs/van-hanh/sao-luu-phuc-hoi.md); [biên bản diễn tập](docs/phase-10/dien-tap-sao-luu-phuc-hoi.md). Chạy thật: đạt, 9,6 giây tổng, không còn database/tệp tạm.
- **Lỗi gặp khi chạy và cách sửa:** website chưa nghe cổng khi điều kiện "sẵn sàng" đã đúng (bản phục hồi đã có lịch sử EF) → thêm `waitHttp`.
- **Quyết định của người thực hiện:** dùng `Compress-Archive` (có sẵn) cho Media; số đo ghi là tham chiếu ở dev; `tools/TicketingDesign/packages.lock.json` được `dotnet tool restore` cập nhật thêm tham chiếu Ticketing → Core (khai báo đã có trong dự án, lock file cũ bị lệch) và đã commit cùng T04.
- **Kiểm tra đã chạy:** `node --test` 163; `check-migration --scenario data` chạy lại đạt; `npm run format:check` đạt.
- **Tiếp theo:** Task 4 (sửa nhãn thẻ sự kiện), Task 5 (T01); chạy lại T04 `data` và T05 khi dev có đơn thử.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T01 Sửa nhãn thẻ sự kiện

Lỗi đã ghi từ Phase 8/9: thẻ sự kiện hiện "Sắp mở bán" dù trang chi tiết "Đang mở đặt chỗ".

- **Nguyên nhân:** `EventPageViewFactory.ToCard` chỉ dùng `EventRules.Evaluate` (sự kiện "Đặt chỗ trên website" luôn ra `Soon`), không hỏi `TicketCatalog`.
- **Đã làm:** thêm `ITicketCatalog.GetStatesAsync` (tra trạng thái bán của nhiều sự kiện trong một lần, dùng chung `StateOf` với `GetAsync`); `EventCardPhases` (Web) đổi sang giai đoạn đặt chỗ, trả rỗng khi tắt nhận đơn hoặc lỗi cơ sở dữ liệu (thẻ giữ nhãn Phase 5); `ToCard` nhận `phases` và áp `EventRules.WithBooking` như trang chi tiết; bốn nơi dựng thẻ (danh sách, trang chủ gồm thẻ nổi bật, trang không gian, sự kiện khác ở trang chi tiết) nhận `phases` từ view.
- **Test:** `CatalogStatesTests` (2): hỗn hợp Mở/Sắp mở/Hết vé/Chưa cấu hình/Tắt bán khớp với tra từng sự kiện; danh sách rỗng. Đã xem thất bại (chưa có phương thức) rồi đạt. Ticketing 160 → 162.
- **Quyết định của người thực hiện:** plan dự kiến thêm tham số `BookingPhase?` vào hàm dựng thẻ và test bằng dữ liệu thẻ; dự án Web không có test nên đặt đường test ở tầng Ticketing (tra theo lô) và dùng quy tắc `WithBooking` đã có test ở Core. Chấp nhận một lần tra theo lô mỗi trang (một truy vấn sự kiện, một truy vấn hạng vé, một truy vấn đã giữ cho mỗi sự kiện có cấu hình).
- **Kiểm tra đã chạy:** `dotnet build` 0 cảnh báo; Core 279, Ticketing 162; `dotnet format --verify-no-changes` ba dự án; `lint:razor` đạt. Trên website dev (Release): `/vi/`, `/vi/events/`, `/en/events/`, trang không gian `grand-hall` hiện "Đang mở đặt chỗ" cho `new-year-gala`, `acoustic-night`, `spring-concert`; `customer-gala` (mở bán sau) vẫn "Sắp mở bán" cả ở thẻ và trang chi tiết; `open-day` "Không bán vé"; không lỗi server.
- **Chưa kiểm tra:** thẻ khi database lỗi (nhánh bắt lỗi chỉ đọc mã, chưa mô phỏng).
- **Tiếp theo:** Task 5 (ma trận chức năng và e2e).

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — Thay logo chính thức (yêu cầu của người dùng giữa Task 5)

Người dùng gửi logo Red River Entertainment chuẩn (PNG 1336×346, nền trong) và yêu cầu thay vào website.

- **Đã làm:** thêm `Frontend/brand/redriver-entertainment-logo.png` (nguồn; `wwwroot/assets` là bản build, bị bỏ qua khỏi Git); `Logo.cshtml` dùng logo này (alt "Red River Entertainment"), vẫn ưu tiên logo trong Cấu hình website nếu biên tập viên đặt; bỏ chữ phụ "Entertainment" dựng bằng CSS (logo đã có chữ) và lớp `logo--ent`, `logo__sub` ở header, chân trang, menu di động; chỉnh cỡ logo (chân trang 7,5 → 12 rem, menu 5 → 9 rem, ngăn xếp 9 → 11 rem); ảnh chia sẻ dự phòng (`SeoHeadFactory`) và ảnh nền thay thế khi thiếu ảnh (`media.css`) chuyển sang logo mới.
- **Quyết định của người thực hiện:** giữ nguyên favicon (vẫn là logo stacked của tập đoàn) vì logo ngang không đọc được ở 16–32 px, chờ công ty cung cấp biểu tượng vuông; giữ các tệp `redriver-logo-*.png` (còn dùng cho favicon, trang mẫu thành phần và test đóng gói); không sửa bộ mẫu Phase 1 trong `docs/phase-1` (là tài liệu lịch sử, vẫn ghi "logo tạm"); DL-02 chuyển "Đã giao logo", quy định sử dụng/ghép với logo tập đoàn vẫn chờ công ty.
- **Kiểm tra đã chạy:** `npm run build:assets`, `dotnet build` 0 cảnh báo, `lint:razor`, `format:check`; xem trang chủ trên website dev (header trắng, chân trang nền tối): logo hiện đúng, không còn `.logo__sub`.
- **Chưa kiểm tra:** logo ở 360 px và menu di động (sẽ nằm trong T02), ảnh chia sẻ 1200×630 (logo ngang không đúng tỷ lệ — đã ghi tồn đọng cũ về ảnh chia sẻ).

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T01 Ma trận chức năng và kiểm thử e2e

Người dùng đồng ý trong chat chạy các ca ghi vào database dev (đơn đặt chỗ và yêu cầu tư vấn bằng dữ liệu giả).

- **Đã làm:** [ma trận chức năng](docs/phase-10/ma-tran-chuc-nang.md) (38 dòng, mỗi dòng gắn câu C1–C9 của mục 5.4); 6 file e2e trong `tests/e2e`: `pages` (sitemap, 404), `language`, `lists`, `booking`, `consult`, `access`; cập nhật [chay-kiem-thu.md](docs/van-hanh/chay-kiem-thu.md) (đường dẫn trình duyệt, ca ghi dữ liệu, giới hạn tốc độ); cập nhật hai biên bản T04, T05 bằng lần chạy lại có đơn vé.
- **Kết quả chạy thật:** e2e 25 ca; `check-redirects` 57 lượt 0 lỗi; `check-seo` 56 URL 0 lỗi; `check-migration --scenario data --execute` đạt có 1 đơn vé; `rehearse-backup --execute` đạt (10,1 giây). Dev tăng: +2 đơn đặt chỗ, +3 yêu cầu tư vấn hợp lệ, thêm dòng Spam do các lượt chạy thử nhiều trình duyệt; 7 thư xếp hàng, không thư nào gửi ra ngoài.
- **Lỗi gặp khi chạy và cách xử lý:** (1) Firefox/WebKit báo `spawn UNKNOWN` vì `%LOCALAPPDATA%\ms-playwright` nằm trong bản riêng của ứng dụng Claude Desktop → cài lại vào `C:\asp\playwright-browsers` và đặt `PLAYWRIGHT_BROWSERS_PATH` (ghi vào tài liệu); (2) thông báo thành công của form tư vấn là `role="alert"` chứ không phải `status` → sửa selector; (3) ca bẫy spam và ca không-JS chạy ở mọi trình duyệt làm chạm giới hạn 10 lượt/10 phút → chỉ chạy trên Chromium; (4) bản thử gửi trùng nội dung bị loại theo hash → thêm giá trị ngẫu nhiên vào nội dung thử.
- **Quyết định của người thực hiện:** ca ghi dữ liệu chỉ chạy một lần trên Chromium (ghi vào dev ít nhất có thể); đặt đồng thời kiểm bằng `ConcurrencyTests` ở Ticketing (đã có 50 yêu cầu song song, không thêm ca); phần Backoffice và `/quan-ly-ve` theo quyền để kiểm tay vì cần tài khoản và ghi nội dung (đã liệt kê trong ma trận).
- **Chưa kiểm tra:** xem 7 dòng Chưa kiểm tra và 1 dòng Không đạt trong ma trận. Dữ liệu thử trong dev chưa dọn, chờ người dùng quyết định.
- **Tiếp theo:** Task 6 (P10-T03 hiệu năng), Task 7 (P10-T02 responsive, truy cập), Task 8 (P10-T06).

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T03 Hiệu năng

- **Đã làm:** [`scripts/run-lighthouse.mjs`](scripts/run-lighthouse.mjs) (+7 test: trung vị, ngưỡng biên, danh sách trang): Lighthouse mobile mặc định, 3 lần mỗi trang lấy trung vị, báo cáo JSON ngoài Git, thoát mã khác 0 khi có trang không đạt, từ chối địa chỉ không phải localhost; `tests/e2e/inp.spec.mjs` đo INP bằng `PerformanceObserver`; [biên bản](docs/phase-10/kiem-tra-hieu-nang.md).
- **Tối ưu (đo trước/sau từng lô):** (1) nén Brotli/gzip và `Cache-Control` cho `/assets`, `srcset` cho ảnh hero/banner, logo WebP 400 px (`ResponsiveImages`, `StaticCache` ở Core, 19 test mới, Core 279 → 298); (2) `srcset` cho lưới ảnh và ảnh bìa bài; (3) chất lượng ảnh cắt 75 → 70. Kết quả: 1/12 → 12/12 trang đạt.
- **Quyết định của người thực hiện:** không nén HTML ở ứng dụng (tránh BREACH vì trang có mã chống giả mạo; để IIS lo ở Phase 11); chất lượng ảnh 70 áp cho mọi ảnh dựng qua `ImageView` (đã xem ảnh trên điện thoại, không thấy suy giảm); bỏ ca INP "chuyển ngôn ngữ" vì là liên kết thường (không có JS, chi phí là tải trang đích đã có trong Lighthouse); đổi ca INP hạng vé từ `fill()` sang bấm và gõ phím vì `fill()` không tạo sự kiện tương tác (đo ra 0 ms là vô nghĩa); `GalleryGrid` nằm trong cùng commit lô 1 nên số đo `sau1` chưa gồm nó (đã ghi trong biên bản).
- **Chưa kiểm tra:** số đo ở staging/production và với ảnh thật (Phase 11); nén HTML.
- **Tiếp theo:** Task 7 (P10-T02 responsive, trình duyệt, truy cập) — xem mục bên dưới.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T02 Responsive, trình duyệt và truy cập

- **Đã làm:** [`tests/e2e/responsive.spec.mjs`](tests/e2e/responsive.spec.mjs) (14 trang × 6 mốc + zoom 200% + reflow 320 px × 4 trình duyệt: không cuộn ngang, menu, lightbox, form tư vấn, ô số vé); [`tests/e2e/a11y.spec.mjs`](tests/e2e/a11y.spec.mjs) (axe-core trên 5 trạng thái tương tác, đo tương phản chữ trên ảnh hero bằng điểm ảnh, Tab/focus/không bị che, vùng chạm 24 px); [`scripts/check-a11y.mjs`](scripts/check-a11y.mjs) (+4 test) quét 56 URL × 2 viewport; ba tài liệu [responsive](docs/phase-10/kiem-tra-responsive-trinh-duyet.md), [truy cập](docs/phase-10/kiem-tra-truy-cap.md), [thử tay](docs/phase-10/danh-sach-thu-tay.md).
- **Sửa theo lỗi tìm thấy:** `dark.css` (liên kết "Về thư viện ảnh" 1,12:1 → dùng `--text`); `banner.css`, `hero.css` (lớp phủ tối đều ở điện thoại cho chữ nhỏ ≥ 4,5:1); `layout.cshtml` (header trắng cho Liên hệ, bài tin, xác nhận đơn, 404, vì header trong suốt che 24–60 px nội dung); `contact.css` (ô đồng ý 24 px).
- **Kết quả:** responsive 122 ca đạt, axe 0 vi phạm, ca tương tác 5/5, hero 2/2, bàn phím 2/2, vùng chạm 2/2; `pages language lists access` Chromium 16 đạt, không hồi quy.
- **Quyết định của người thực hiện:** không đổi hero tự đổi cảnh và nút hotline lắc (WCAG 2.2.2) vì kế hoạch mục 1.4 ghi "animation luôn chạy"; chuyển sang sổ tồn đọng để chủ sản phẩm quyết; zoom 200% mô phỏng bằng viewport 640 px; WebKit của Playwright thay Safari ở mức bố cục, Safari thật để thử tay; Edge chỉ chạy 2 kích thước.
- **Chưa kiểm tra:** Safari macOS/iOS, vuốt ảnh trên điện thoại thật, NVDA/VoiceOver, duyệt mắt nền tối, Backoffice và `/quan-ly-ve` ([danh sách thử tay](docs/phase-10/danh-sach-thu-tay.md)).
- **Tiếp theo:** Task 8 (P10-T06 tồn đọng, biên bản nghiệm thu, ghi chú phát hành, gói RC) — xem mục bên dưới.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — P10-T06 Tồn đọng, biên bản nghiệm thu và gói RC

- **Đã làm:** [sổ tồn đọng](docs/phase-10/ton-dong.md) (TD-01 đến TD-19 + nhóm chờ công ty, mỗi mục có nguồn, đề xuất, nơi xử lý); [biên bản nghiệm thu](docs/phase-10/bien-ban-nghiem-thu.md) đối chiếu mục 5.4 và phi chức năng, **ô duyệt để trống**; [ghi chú phát hành](docs/van-hanh/ghi-chu-phat-hanh.md) cho `rc-1` (database, khóa cấu hình chỉ tên, việc tay, quay lại bản trước); cập nhật dòng C9 trong ma trận.
- **Nguồn kế thừa:** mẫu và cách viết ghi chú phát hành theo `C:\asp\redriver-website\docs\van-hanh\ghi-chu-phat-hanh.md` (chỉ đọc, không chạy script redriverco; commit redriverco tại thời điểm đọc không ghi lại vì không có thay đổi mã bên đó).
- **Gói RC (ngoài Git, `artifacts/phase-10/rc/`, dựng từ commit `da711e0`):** `redriver-entertainment-rc.zip` 176.280.301 byte (168,1 MB), SHA-256 `3754D6FCE478988BEC973D0F7B76C690CC9049F2226F95ACCFFE303B3D50DF3E`; `ticketing-schema.sql` 7.617 byte, SHA-256 `9B4A5393F3167017913FEC7A9347F2B155899EA489240726D8184C8C44F51DEF` (idempotent, không nhắc `rrEmailOutbox`); `usync-v17-danh-sach.txt` 353 tệp; `khoa-cau-hinh.md` chỉ tên khóa. Gói bỏ `appsettings.Development.json`; quét `Password=`, `"Password"` trong json/config của gói: 0 tệp. Chạy thử bản publish ở cổng 5191 với `Development` trên database dev: `/vi/`, `/en/`, trang sự kiện, `/vi/contact/`, `sitemap.xml`, `robots.txt` đều 200; đã dừng tiến trình và xóa bản chạy thử.
- **Quét review focus:** `git grep` chuỗi kết nối, mật khẩu, địa chỉ email thật trong `docs/phase-10` và ghi chú phát hành: không có. Không dòng nào ghi Đạt cho mục chưa chạy.
- **Quyết định của người thực hiện:** biên bản kết luận "đạt ở mức kỹ thuật, chưa đủ điều kiện công bố" thay vì "đạt" chung; không tạo tag `rc-1` (cần người dùng đồng ý); `deploy.md` để Phase 11; mặc định chuyển Phase 11 là TD-01 đến TD-07, TD-11, TD-13 (người dùng điều chỉnh ở ô duyệt).
- **Chưa làm:** tag `rc-1`; không đẩy nhánh; không dọn dữ liệu thử ở dev.
- **Tiếp theo:** Task 9 (báo cáo kết thúc Phase 10, dừng chờ duyệt).

<a id="bao-cao-phase-10"></a>

#### Báo cáo kết thúc Phase 10 — Kiểm thử tổng thể và nghiệm thu

- Thời gian bắt đầu: 22/12/2026 01:34 (Asia/Bangkok, UTC+07:00).
- Thời gian kết thúc: 22/12/2026 (Asia/Bangkok, UTC+07:00), phần kỹ thuật.
- Trạng thái: Hoàn thành kỹ thuật — chờ nội dung/duyệt. Nhánh `phase-10` (16 commit từ `phase-9`, chưa đẩy).

**Đã làm:** P10-T01 đến T06. Công cụ kiểm thử (`check-migration`, `rehearse-backup`, `run-lighthouse`, `check-a11y`, bộ e2e Playwright 4 trình duyệt); ma trận chức năng 38 dòng; chạy lại migration 3 kịch bản và diễn tập sao lưu (cả khi có đơn); tối ưu hiệu năng (nén, cache, `srcset`, logo WebP); responsive 14 trang × 8 kích thước × 4 trình duyệt; WCAG 2.2 AA tự động; sửa lỗi tìm thấy; sổ tồn đọng; biên bản nghiệm thu; ghi chú phát hành; gói RC ngoài Git. Thay logo chính thức theo yêu cầu người dùng.

**Đạt được:** Bản kỹ thuật chạy được ở development với nội dung demo: luồng đặt chỗ và tư vấn, hai ngôn ngữ, chuyển URL cũ, SEO. Lighthouse mobile từ 1/12 lên **12/12** trang đạt (Perf 97–100, LCP 1,2–2,4 s, CLS ≤ 0,0012); INP ≤ 104 ms. axe-core 0 vi phạm trên 56 URL × 2 viewport (trước: 12 vi phạm `serious`). Đã sửa 5 lỗi thật: nhãn thẻ sự kiện sai trạng thái (chặn phát hành), tương phản liên kết nền tối, chữ nhỏ trên hero điện thoại, header che nội dung ở trang không banner, ô đồng ý 22 px.

| Nội dung kiểm tra                       | Cách kiểm tra                                                                 | Kết quả           | Bằng chứng                                                                                                          |
| --------------------------------------- | ----------------------------------------------------------------------------- | ----------------- | ------------------------------------------------------------------------------------------------------------------- |
| Build Release, test C#                  | `dotnet build -c Release`, `dotnet test`                                      | Đạt               | 0 cảnh báo; Core 298, Ticketing 162 đạt                                                                             |
| Script, định dạng, theo dõi             | `npm run check`, `node --test scripts/*.test.mjs`, `check-tracking`           | Đạt               | 174 test script; 12 phase, 74 task                                                                                  |
| Ma trận chức năng, e2e                  | Playwright 25 ca × Chromium, Edge, Firefox, WebKit                            | Đạt               | [Ma trận](docs/phase-10/ma-tran-chuc-nang.md): Chromium 25, ba trình duyệt còn lại 19 + 5 ca ghi bỏ qua có chủ đích |
| Responsive, zoom 200%, reflow           | `responsive.spec`: 14 trang × 6 mốc + 640 + 320 px                            | Đạt               | [Biên bản](docs/phase-10/kiem-tra-responsive-trinh-duyet.md): 122 ca đạt, 0 lỗi                                     |
| WCAG 2.2 AA tự động                     | axe-core, trạng thái tương tác, tương phản chữ trên ảnh, Tab/focus, vùng chạm | Đạt               | [Biên bản](docs/phase-10/kiem-tra-truy-cap.md): 0 vi phạm sau sửa                                                   |
| Hiệu năng                               | Lighthouse mobile 12 trang, trung vị 3 lần; INP bằng Playwright               | Đạt (development) | [Biên bản](docs/phase-10/kiem-tra-hieu-nang.md)                                                                     |
| Migration và dữ liệu                    | 3 kịch bản: trống, có dữ liệu, script EF; chạy lại khi có đơn                 | Đạt               | [Biên bản](docs/phase-10/kiem-tra-chat-luong-ma-migration.md)                                                       |
| Sao lưu và phục hồi                     | Diễn tập trên LocalDB, chạy lại khi có đơn                                    | Đạt (development) | [Diễn tập](docs/phase-10/dien-tap-sao-luu-phuc-hoi.md): 10 bảng khớp, Media 21 tệp, 10/10 SHA-256                   |
| Gói RC                                  | `dotnet publish -c Release`, chạy thử 6 địa chỉ, quét bí mật                  | Đạt               | SHA-256 zip và schema trong mục P10-T06; 6 × 200; 0 tệp chứa mật khẩu                                               |
| Nội dung thật, chính sách               | `check-release-content`                                                       | **Không đạt**     | 4 ô chờ công ty (`/vi,en/privacy/`, `/vi,en/terms/`); toàn bộ còn là demo                                           |
| Backoffice, `/quan-ly-ve` theo vai trò  | Thử tay                                                                       | Chưa kiểm tra     | Cần tài khoản và ghi database ([TD-09, TD-10](docs/phase-10/ton-dong.md))                                           |
| Email thật, HTTPS, staging              | Thử trên máy chủ thật                                                         | Chưa kiểm tra     | Chưa có hạ tầng (TD-01, TD-11)                                                                                      |
| Safari/iPhone, NVDA/VoiceOver, vuốt ảnh | Thử tay trên thiết bị                                                         | Chưa kiểm tra     | [Danh sách thử tay](docs/phase-10/danh-sach-thu-tay.md), cột kết quả để trống                                       |

**Đối chiếu tiêu chí hoàn thành (mục 5.4):** đạt ở mức kỹ thuật các tiêu chí định dạng, giao diện nhất quán, hai ngôn ngữ, trạng thái sự kiện, đặt chỗ không bán vượt, lưu đơn và tư vấn, URL cũ, liên kết, sao lưu và tài liệu vận hành. **Chưa đạt:** "Không còn nội dung mẫu" (chờ công ty). **Chưa kiểm tra:** cập nhật qua Backoffice, xử lý đơn theo vai trò, email thật, HTTPS, duyệt nền tối. Chi tiết 17 dòng ở [biên bản nghiệm thu](docs/phase-10/bien-ban-nghiem-thu.md).

| Task chưa hoàn thành                      | Phần thiếu                                                                 | Lý do                                                                | Xử lý tiếp                                                                                |
| ----------------------------------------- | -------------------------------------------------------------------------- | -------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- |
| P10-T01 đến T06 (đều Hoàn thành kỹ thuật) | Các dòng Chưa kiểm tra ở trên; nội dung thật; duyệt nghiệm thu; tag `rc-1` | Thiếu thiết bị, tài khoản, hạ tầng, nội dung và duyệt của người dùng | [Sổ tồn đọng](docs/phase-10/ton-dong.md) (19 mục + nhóm chờ công ty); Phase 11 và công ty |

**Thay đổi so với kế hoạch:** thêm `axe-core`, `lighthouse`, `@playwright/test` làm công cụ dev (người dùng đã duyệt); sửa nhãn thẻ sự kiện (lỗi thật, ngoài danh mục task); thay logo chính thức theo yêu cầu người dùng; thêm `StaticCache`, `ResponsiveImages`, nén Brotli/gzip cho tài nguyên tĩnh ở Core/Web để đạt LCP; chất lượng ảnh 70 toàn cục; Firefox/WebKit cài ở `C:\asp\playwright-browsers` vì thư mục mặc định bị ảo hóa; ca ghi dữ liệu e2e chỉ chạy Chromium; WCAG 2.2.2 (hero tự đổi cảnh, hotline lắc) giữ nguyên chờ chủ sản phẩm vì kế hoạch ghi "animation luôn chạy". Không đổi baseline 74 task.

**Nội dung cần người dùng xem:** [Biên bản nghiệm thu](docs/phase-10/bien-ban-nghiem-thu.md) (ô duyệt để trống), [sổ tồn đọng](docs/phase-10/ton-dong.md), [ma trận chức năng](docs/phase-10/ma-tran-chuc-nang.md), [danh sách thử tay](docs/phase-10/danh-sach-thu-tay.md), [ghi chú phát hành](docs/van-hanh/ghi-chu-phat-hanh.md); website dev `http://localhost:5180` (chạy bằng `preview_start rrent`).

**Quyết định của người dùng (22/12/2026, trong chat):** bỏ lượt review độc lập toàn nhánh (đã dừng reviewer, chưa có kết quả) và nghiệm thu luôn bản kỹ thuật. Vì vậy nhánh `phase-10` **chưa qua review độc lập**, chỉ có tự rà của người thực hiện. Ô duyệt trong biên bản nghiệm thu vẫn để trống cho người dùng ký; tag `rc-1` và việc chọn tồn đọng chuyển Phase 11 chưa được quyết (giữ mặc định TD-01 đến TD-07, TD-11, TD-13).

**Bước tiếp theo:** người dùng duyệt Phase 10: (1) nghiệm thu bản kỹ thuật hay chờ nội dung thật; (2) có tạo tag `rc-1` không; (3) tồn đọng nào sang Phase 11; (4) quyết định WCAG 2.2.2. Sau đó Phase 11 (triển khai production) ở phiên riêng, phụ thuộc DL-09, DL-27, DL-28 từ công ty.

### 22/12/2026 (Asia/Bangkok, UTC+07:00) — Phase 10 — Tag `rc-1` và đẩy nhánh

Theo yêu cầu của người dùng trong chat: tạo tag chú thích `rc-1` trên commit `dd0cace` và đẩy lên `origin` cùng nhánh `phase-10` (nhánh kéo theo các commit Phase 9 chưa đẩy). Đính chính: các chỗ ghi "chưa tạo tag `rc-1`, chưa đẩy" ở mục P10-T06, báo cáo Phase 10 và biên bản nghiệm thu là đúng tại thời điểm viết; từ lúc này tag đã có. Gói RC ngoài Git dựng từ `da711e0`, chỉ khác `dd0cace` ở tài liệu. Chưa tạo pull request, chưa gộp vào `main`.

### 22/12/2026 10:44 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Gọn lại banner Trang chủ

Người dùng rà bản kỹ thuật trước production và phản hồi trong chat: banner Trang chủ nhìn lộn xộn.

- **Công việc thực hiện:** chuyển khối chữ từ giữa ảnh xuống mép dưới bên trái, thẳng hàng với logo; giảm cỡ tên (tối đa 110 px → 68 px); gom sự kiện nổi bật thành một dải ngang (tên và ngày | đếm ngược | nút) từ 1024 px, xếp dọc ở màn hình nhỏ hơn; bỏ gạch đỏ của đếm ngược trong hero; lớp phủ tối dần từ dưới lên thay cho vùng tối giữa ảnh. Không đổi HTML, nội dung hay CMS.
- **File thay đổi:** [`hero.css`](src/RedRiver.Entertainment.Web/Frontend/css/components/hero.css), [`countdown.css`](src/RedRiver.Entertainment.Web/Frontend/css/components/countdown.css), [`home-entertainment.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/home-entertainment.css).
- **Kiểm tra đã chạy:** Playwright Chromium 51 ca đạt (a11y 11, responsive 32, pages và language 8; gồm tương phản chữ trên ảnh ở 390 và 1440 px); `npm run check` đạt (có format); xem ảnh chụp ở 320–1900 px, hai ngôn ngữ.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse, test .NET (chỉ đổi CSS).
- **Tồn đọng:** ảnh hero mẫu (`sample-hero.jpg`) có ba mảng mờ hình chữ nhật trên phông sân khấu, cần ảnh thật để thay. Tag `rc-1` và gói RC không có thay đổi này.
- **Tiếp theo:** người dùng xem lại banner; nếu duyệt thì commit và dựng lại gói RC.

### 22/12/2026 11:08 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Ảnh thật cho banner Trang chủ (development)

Người dùng cho phép đọc ba thư mục trong `Z:\6. TRUYỀN THÔNG GMD` và chọn ảnh show Mạnh Quỳnh (04/2026).

- **Công việc thực hiện:** lọc ảnh (chỉ đọc ổ Z:), gửi người dùng bộ đề xuất theo vị trí trên website; cắt ảnh `LJ9A7908_1.JPG` thành bản máy tính 2560×1280 và bản điện thoại 768×1346, làm tối và mềm sẵn nửa dưới cho nhẹ (đã bỏ siêu dữ liệu máy ảnh); tạo hai media mới, gắn vào `heroImage`, `heroImageMobile` của Trang chủ và xuất bản hai ngôn ngữ qua Management API. Media mẫu cũ `MẪU sample-hero` giữ nguyên. Giải quyết tồn đọng ảnh hero mẫu ở mục trước.
- **Phạm vi:** chỉ database và Media development trên máy này, không nằm trong Git; Production phải nhập lại hai ảnh.
- **Kiểm tra đã chạy:** Playwright Chromium a11y, responsive, pages, language (51 ca); xem ảnh chụp ở 390–1900 px; Lighthouse mobile 3 lần: `/vi/` 98, LCP 2329 ms, `/en/` 97, LCP 2329 ms (đạt ngưỡng 2500 ms; Phase 10 là 1804 ms với ảnh mẫu nhẹ hơn). Bản điện thoại đầu tiên cho LCP khoảng 3000 ms nên đã giảm dung lượng ảnh từ 131 KB xuống 61 KB.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit.
- **Tồn đọng:** quyền dùng ảnh có nghệ sĩ (DL-23) chưa xác nhận; chưa có ảnh Phòng VIP và Quầy bar; các vị trí khác vẫn dùng ảnh mẫu/demo.
- **Tiếp theo:** người dùng xem banner; duyệt ảnh cho các vị trí còn lại.

### 22/12/2026 11:24 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Slide 4 cảnh cho banner Trang chủ

Người dùng hỏi vì sao banner không có slide và chọn làm slide 4 cảnh theo đề xuất trong chat. Đây là thay đổi phạm vi (mục 6).

- **Nguyên nhân trước đó:** `home.ts` có mã đổi cảnh chép từ redriverco, nhưng CMS chỉ có một ô ảnh và view chỉ in một ảnh nên mã chưa từng chạy. TD-08 ghi "hero tự đổi cảnh" là sai thực tế, đã đính chính.
- **Cấu trúc CMS (đổi qua Management API, uSync tự ghi, model sinh lại):** thêm trường `heroSlides` "Ảnh slide (chạy sau Ảnh ngang)" ở Trang chủ, hai nhãn Dictionary `Home.SlidesPause`, `Home.SlidesPlay`. `Image.generated.cs` đổi theo vì model trước đó chưa sinh lại sau khi thêm mô tả ô alt.
- **Giao diện:** ảnh đầu là `heroImage`; tối đa 5 cảnh sau nằm trong `<template>`, chỉ tải khi đến lượt, tải xong mới đổi, ảnh lỗi thì bỏ qua; đổi mỗi 6 giây, dừng khi tab ẩn; nút tạm dừng/chạy tiếp. Điện thoại dùng bản cắt 768×1346 quanh điểm lấy nét. Có video thì không chạy slide.
- **Dữ liệu development (không nằm trong Git):** ba media mới 2560×1280 cắt từ ảnh ổ Z: (chỉ đọc): "Đêm nhạc 12/2025 - song ca", "Tiệc cưới 03/2026 - sân khấu", "Year End Party 2026 - tiết mục múa"; gắn vào `heroSlides` và xuất bản hai ngôn ngữ. Trường này trước đó trống.
- **File thay đổi:** [`Hero.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Home/Hero.cshtml), [`HomePageView.cs`](src/RedRiver.Entertainment.Web/Site/HomePageView.cs), [`ComponentViews.cs`](src/RedRiver.Entertainment.Web/Site/ComponentViews.cs), [`home.ts`](src/RedRiver.Entertainment.Web/Frontend/ts/home.ts), [`hero.css`](src/RedRiver.Entertainment.Web/Frontend/css/components/hero.css), `uSync/v17` (homepage, hai Dictionary), `Models/Generated`, [`slides.spec.mjs`](tests/e2e/slides.spec.mjs), [`hero-contrast.mjs`](tests/e2e/hero-contrast.mjs) (tách từ `a11y.spec.mjs`).
- **Kiểm tra đã chạy:** Playwright Chromium 57 ca đạt (a11y 11, responsive 32, pages và language 8, slides 6; gồm tương phản chữ trên cả 4 cảnh ở 390 và 1440 px); slides trên Edge và WebKit 8 ca đạt, 4 ca đo tương phản chỉ chạy ở Chromium; test .NET 460 đạt; `npm run check` đạt; Lighthouse mobile 3 lần: `/vi/` 98, LCP 2327 ms, `/en/` 97, LCP 2402 ms, CLS 0; xem ảnh chụp 4 cảnh ở 390, 1366, 1900 px.
- **Kiểm tra chưa chạy:** Firefox (bản Firefox của Playwright trên máy không khởi động được, `spawn UNKNOWN`); booking, consult, lists, access, inp (không đụng tới).
- **Tồn đọng:** quyền dùng ảnh nghệ sĩ (DL-23), ảnh tiệc cưới và tiết mục múa chưa xác nhận; Production phải nhập cấu trúc uSync (Report rồi Import) và nhập lại năm ảnh hero; tag `rc-1` không có thay đổi này.
- **Tiếp theo:** người dùng xem slide; nếu duyệt thì commit và dựng lại gói RC.

### 22/12/2026 11:35 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Bỏ nhãn trạng thái thừa trên thẻ sự kiện

Người dùng yêu cầu trong chat: bỏ nhãn trạng thái trên thẻ sự kiện hoặc đổi kiểu cho đẹp hơn. Đây là thay đổi phạm vi (mục 6).

- **Công việc thực hiện:** thẻ sự kiện không còn nhãn Đang mở đặt chỗ, Đang mở bán tại đơn vị phân phối, Không bán vé, Đã diễn ra; chỉ Sắp mở bán, Hết vé, Đã đóng đặt vé hiện thành miếng nền trắng ở góc dưới ảnh. Thu khoảng trống giữa ngày và địa điểm. Áp dụng mọi nơi dùng thẻ (Trang chủ, danh sách, không gian, sự kiện liên quan). Trang chi tiết sự kiện giữ nhãn như cũ.
- **File thay đổi:** [`EventCard.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/EventCard.cshtml), [`event-card.css`](src/RedRiver.Entertainment.Web/Frontend/css/components/event-card.css), [`_Components.cshtml`](src/RedRiver.Entertainment.Web/Views/_Components.cshtml) (thêm mẫu hết vé), [`lists.spec.mjs`](tests/e2e/lists.spec.mjs), [`design-system.md`](docs/phase-1/design-system.md).
- **Kiểm tra đã chạy:** Playwright Chromium 65 ca đạt (a11y 11, responsive 32, pages, language, slides, lists, access 22); test .NET 460 đạt; `npm run check` đạt; xem ảnh chụp Trang chủ 1440 px và trang mẫu thành phần.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit; booking, consult, inp.
- **Tiếp theo:** người dùng xem thẻ sự kiện; nếu duyệt thì commit cùng phần banner.

### 22/12/2026 11:45 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Dựng lại phần Giới thiệu trên Trang chủ

Người dùng yêu cầu trong chat: phần Giới thiệu xấu, làm đẹp hơn.

- **Công việc thực hiện:** ảnh tràn ra mép trái, chiếm nửa màn hình từ 1024 px; khối chữ nền `surface-warm` dừng ở mép phải của các lưới thẻ; các con số đứng một hàng, số lớn và đơn vị nhỏ (tách bằng `SectionRules.SplitFigure`), bỏ gạch đỏ; liên kết thành nút viền. Ảnh lấy bề rộng 1200 kèm `srcset`. Chữ và số liệu không đổi. Trang Giới thiệu không đổi.
- **File thay đổi:** [`Sections.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Home/Sections.cshtml), [`home-entertainment.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/home-entertainment.css), [`HomePageView.cs`](src/RedRiver.Entertainment.Web/Site/HomePageView.cs), [`SectionRules.cs`](src/RedRiver.Entertainment.Core/Content/SectionRules.cs), [`SectionRulesTests.cs`](tests/RedRiver.Entertainment.Core.Tests/SectionRulesTests.cs).
- **Kiểm tra đã chạy:** Playwright Chromium 62 ca đạt (a11y 11, responsive 32, pages, language, slides, lists 19); test .NET 464 đạt (thêm 4); `npm run check` đạt; Lighthouse mobile `/vi/` 3 lần: 98, LCP 2331 ms, CLS 0; xem ảnh chụp ở 320, 390, 768, 1366, 1905 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit; booking, consult, access, inp.
- **Tồn đọng:** ảnh đang dùng (`sample-about`) có ba mảng mờ, nay hiện lớn nên thấy rõ. Đã chuẩn bị ảnh thật hội trường (tiệc cưới 29/3/2026) và xem thử bằng ảnh chụp, chưa đưa vào CMS, chờ người dùng đồng ý.
- **Tiếp theo:** người dùng chọn ảnh; nếu duyệt thì commit cùng các thay đổi trên.

### 22/12/2026 13:21 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Số đếm, khung Không gian & Dịch vụ, ảnh nền Liên hệ (Trang chủ)

Người dùng yêu cầu trong chat: cho các con số chạy, đổi thiết kế phần Không gian & Dịch vụ, thêm ảnh nền cho phần Liên hệ tư vấn.

- **Công việc thực hiện:**
  - Con số ở phần Giới thiệu đếm từ 0 lên trong 1,6 giây khi cuộn tới, một lần; trình đọc màn hình luôn nhận giá trị thật; `?motion=off` hoặc không có script thì số hiện sẵn.
  - Không gian & Dịch vụ: từ 1024 px là một khung ảnh lớn tràn màn hình, mỗi không gian là một cột chữ, rê chuột hoặc focus vào cột nào thì khung hiện ảnh không gian đó (chỉ đổi opacity, không xô lệch trang); nhỏ hơn thì mỗi không gian là một thẻ ảnh có sẵn mô tả. Bỏ kiểu `mosaic--four`.
  - Khối Liên hệ cuối trang: ảnh có thêm `srcset`.
- **Dữ liệu development (không nằm trong Git):** media mới "Đêm nhạc 12/2025 - ánh sáng sân khấu" (cắt từ ảnh ổ Z:, chỉ đọc) gắn vào `ctaImage` của Trang chủ, trường này trước đó trống; đã xuất bản hai ngôn ngữ.
- **File thay đổi:** [`Sections.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Home/Sections.cshtml), [`CtaBand.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/CtaBand.cshtml), [`home-entertainment.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/home-entertainment.css), [`count-up.ts`](src/RedRiver.Entertainment.Web/Frontend/ts/count-up.ts), [`home.ts`](src/RedRiver.Entertainment.Web/Frontend/ts/home.ts), [`ContentViews.cs`](src/RedRiver.Entertainment.Web/Site/ContentViews.cs), [`HomePageView.cs`](src/RedRiver.Entertainment.Web/Site/HomePageView.cs), [`home-sections.spec.mjs`](tests/e2e/home-sections.spec.mjs), [`hero-contrast.mjs`](tests/e2e/hero-contrast.mjs), [`frontend-logic.test.mjs`](scripts/frontend-logic.test.mjs).
- **Kiểm tra đã chạy:** Playwright Chromium 67 ca đạt (a11y 11, responsive 32, pages, language, slides, lists, home-sections 24; gồm tương phản chữ trên cả 4 ảnh không gian và ảnh liên hệ ở 390 và 1440 px); Edge và WebKit 24 ca đạt (home-sections, slides, lists; 8 ca đo tương phản chỉ chạy ở Chromium); test .NET 464 đạt; `npm run check` đạt; Lighthouse mobile `/vi/` 3 lần: 97, LCP 2403 ms, CLS 0; xem ảnh chụp ở 390, 768, 1366, 1905 px.
- **Kiểm tra chưa chạy:** Firefox (bản Playwright không khởi động được); booking, consult, access, inp.
- **Tồn đọng:** ảnh bốn không gian vẫn là ảnh demo (Phòng VIP và Quầy bar chưa có ảnh thật); quyền dùng ảnh nghệ sĩ (DL-23); tiêu đề và nút của khối Liên hệ đang trùng chữ vì CMS chưa nhập tiêu đề, lời mời; Production phải nhập lại ảnh.
- **Tiếp theo:** người dùng xem Trang chủ; nếu duyệt thì commit cùng các thay đổi trên.

### 22/12/2026 13:33 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Thay ảnh Không gian & Dịch vụ bằng ảnh gốc nét

Người dùng báo ảnh phần này bị vỡ và yêu cầu chọn ảnh khác trong kho ảnh (ổ Z:, chỉ đọc).

- **Nguyên nhân:** ảnh demo vốn mềm; trang chỉ có bản rộng tối đa 1600 px nên màn hình 1905 px phải kéo giãn.
- **Công việc thực hiện:**
  - Bốn ảnh mới cắt 2560×1280 từ ảnh gốc rộng 5010–8192 px: hội trường với đèn chùm, bàn tiệc, quầy đồ uống, dàn đèn. Tránh ảnh có mặt khách, tên cô dâu chú rể hoặc nhãn hàng khác.
  - `srcset` của ảnh rộng trên 1600 px có thêm mốc 1440 và 1920; ảnh không gian xuất tới 2560 px, dạng WebP (nhẹ hơn JPEG).
  - Lớp phủ phía trên khung ảnh đậm hơn để tiêu đề và liên kết đủ tương phản trên ảnh đèn chùm.
- **Dữ liệu development (không nằm trong Git):** bốn media mới gắn vào `tileImage` của bốn không gian, đã xuất bản hai ngôn ngữ; đã chạy xem trước. Giá trị cũ lưu ở `artifacts/anh-gmd/spaces-cu.json` (gitignore). Ảnh banner của từng trang không gian (`heroImage`) giữ nguyên.
- **File thay đổi:** [`ResponsiveImages.cs`](src/RedRiver.Entertainment.Core/Site/ResponsiveImages.cs), [`ResponsiveImagesTests.cs`](tests/RedRiver.Entertainment.Core.Tests/ResponsiveImagesTests.cs), [`ComponentViews.cs`](src/RedRiver.Entertainment.Web/Site/ComponentViews.cs), [`ContentViews.cs`](src/RedRiver.Entertainment.Web/Site/ContentViews.cs), [`HomePageView.cs`](src/RedRiver.Entertainment.Web/Site/HomePageView.cs), [`home-entertainment.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/home-entertainment.css).
- **Kiểm tra đã chạy:** lần đầu không đạt hai mục (tương phản liên kết 3,37 < 4,5; LCP 2554 ms > 2500 ms), sửa bằng lớp phủ và WebP rồi chạy lại: Playwright Chromium 67 ca đạt (a11y 11, responsive 32, pages, language, slides, lists, home-sections 24); Edge và WebKit home-sections 6 ca đạt (4 ca tương phản chỉ chạy ở Chromium); test .NET 465 đạt; `npm run check` đạt; Lighthouse mobile 3 lần: `/vi/` 98, LCP 2329 ms; `/vi/spaces/` 99, LCP 1879 ms. Màn hình 1905 px nhận bản 1920 px, 1366 px nhận bản 1440 px.
- **Kiểm tra chưa chạy:** Firefox; booking, consult, access, inp.
- **Tồn đọng:** kho không có ảnh phòng VIP thật, đang dùng ảnh bàn tiệc trong hội trường; banner demo của `/vi/spaces/` có tên người và ngày sinh nhật trên màn hình sân khấu, nên thay trước khi lên production; Production phải nhập lại ảnh.
- **Tiếp theo:** người dùng xem lại phần Không gian & Dịch vụ.

### 22/12/2026 13:58 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Thêm album ảnh, tạm thay phần vé bằng form liên hệ

Người dùng yêu cầu trong chat: Thư viện ảnh cần nhiều ảnh hơn; trang sự kiện tạm không hiện giá, thay bằng form liên hệ gửi vào hệ thống như trang Liên hệ; điền đủ mô tả ảnh.

**Phân loại:** thay đổi phạm vi tạm thời theo yêu cầu người dùng: tắt đặt vé ở development. Baseline giữ 74 task; mã đặt vé (P08) giữ nguyên, bật lại bằng `Ticketing:AcceptBookings=true`.

- **Công việc thực hiện:**
  - Trang sự kiện sắp tới: khi website không nhận đặt vé, cột phải là form của trang Liên hệ, điền sẵn nhu cầu, tên sự kiện và ngày; lưu cùng bảng yêu cầu tư vấn, có ghi trang gửi. Có nút "Liên hệ tư vấn" ở đầu trang. Chạy cả khi tắt JavaScript (quay lại đúng trang sự kiện). Khi `Consult:AcceptSubmissions=false` thì chỉ còn nút sang trang Liên hệ.
  - Sự kiện chưa bán vé không còn nhãn "Sắp mở bán" (trạng thái mới `TicketBadge.Enquiry`). Nút ở banner Trang chủ đổi thành "Xem sự kiện".
  - Thư viện: thẻ album có số ảnh và đoạn mô tả; trong album mỗi ảnh có chú thích bên dưới, `alt` là phần mô tả riêng của ảnh. Ảnh album và banner trang con xuất WebP.
  - Cấu trúc CMS (qua Management API, uSync tự ghi): thêm ô `lead` "Mô tả album" ở loại Album, thêm Dictionary `Gallery.PhotoCount`, đổi chữ `Button.EventDetails`.
- **Dữ liệu development (không nằm trong Git):** 6 album mới, 66 ảnh từ ổ Z: (chỉ đọc), chú thích và mô tả vi/en; ảnh nhạc cụ cho 3 nghệ sĩ mẫu; mô tả cho 4 ảnh không gian và 3 album cũ; chương trình cho 5 sự kiện mẫu và bỏ chữ nhắc vé ở 3 sự kiện; "Hòa nhạc mùa xuân" chuyển từ liên kết bán vé ngoài (example.com) sang website. Đã chạy xem trước; giá trị cũ ở `artifacts/anh-gmd/noi-dung-cu.json` (gitignore).
- **File thay đổi:** [`eventPage.cshtml`](src/RedRiver.Entertainment.Web/Views/eventPage.cshtml), [`contactPage.cshtml`](src/RedRiver.Entertainment.Web/Views/contactPage.cshtml), [`galleryPage.cshtml`](src/RedRiver.Entertainment.Web/Views/galleryPage.cshtml), [`albumPage.cshtml`](src/RedRiver.Entertainment.Web/Views/albumPage.cshtml), [`TicketPanel.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/TicketPanel.cshtml), [`ContactForm.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/ContactForm.cshtml), [`GalleryGrid.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/GalleryGrid.cshtml), [`TicketBadge.cshtml`](src/RedRiver.Entertainment.Web/Views/Partials/Components/TicketBadge.cshtml), [`EventPageView.cs`](src/RedRiver.Entertainment.Web/Site/EventPageView.cs), [`ContactPageView.cs`](src/RedRiver.Entertainment.Web/Site/ContactPageView.cs), [`GalleryPageView.cs`](src/RedRiver.Entertainment.Web/Site/GalleryPageView.cs), [`ContentViews.cs`](src/RedRiver.Entertainment.Web/Site/ContentViews.cs), [`ComponentViews.cs`](src/RedRiver.Entertainment.Web/Site/ComponentViews.cs), [`ContactSurfaceController.cs`](src/RedRiver.Entertainment.Web/Consult/ContactSurfaceController.cs), [`event.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/event.css), [`gallery.css`](src/RedRiver.Entertainment.Web/Frontend/css/pages/gallery.css), [`lightbox.ts`](src/RedRiver.Entertainment.Web/Frontend/ts/lightbox.ts), [`appsettings.Development.json`](src/RedRiver.Entertainment.Web/appsettings.Development.json), [`albumpage.config`](src/RedRiver.Entertainment.Web/uSync/v17/ContentTypes/albumpage.config), [`gallery.photocount.config`](src/RedRiver.Entertainment.Web/uSync/v17/Dictionary/gallery.photocount.config), [`button.eventdetails.config`](src/RedRiver.Entertainment.Web/uSync/v17/Dictionary/button.eventdetails.config), [`EventRules.cs`](src/RedRiver.Entertainment.Core/Events/EventRules.cs), [`EventRulesTests.cs`](tests/RedRiver.Entertainment.Core.Tests/EventRulesTests.cs), [`event-enquiry.spec.mjs`](tests/e2e/event-enquiry.spec.mjs), [`booking-switch.mjs`](tests/e2e/booking-switch.mjs), [`nodes.mjs`](scripts/demo-content/nodes.mjs) và các file e2e booking, a11y, inp, responsive.
- **Kiểm tra đã chạy:** Playwright Chromium: event-enquiry 6, a11y 11, responsive 32, slides, home-sections và consult 16, lists, pages, language và access 16, đều đạt; Edge và WebKit event-enquiry 8 ca đạt. Bật tạm đặt vé rồi chạy 6 ca đặt vé: đạt, đã tắt lại. Test .NET 465 đạt; `npm run check` đạt. Lighthouse mobile: `/vi/gallery/` 99, LCP 1883 ms (1 lần); trang sự kiện 99, LCP 1881 ms (1 lần); hai album 99, LCP 1804 và 2032 ms (3 lần). Lần đầu không đạt hai mục, đã sửa: tương phản banner Gala 4,47 < 4,5 và LCP album 2707 ms.
- **Kiểm tra chưa chạy:** Firefox (bản Playwright không khởi động được).
- **Tồn đọng:** banner Thư viện, Sự kiện và Không gian là ảnh demo có tên người và ngày sinh nhật; quyền dùng ảnh nghệ sĩ và khách (DL-23); 3 album cũ chỉ có 3–4 ảnh demo; test ghi thêm yêu cầu tư vấn và 1 đơn giả `@example.test` vào database dev (TD-17); Production phải nhập uSync, nhập lại ảnh và bật `Consult:AcceptSubmissions` thì form ở trang sự kiện mới hiện.
- **Tiếp theo:** người dùng xem Thư viện và trang sự kiện; nếu duyệt thì commit cùng các thay đổi trên.

### 22/12/2026 14:05 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Thay banner Thư viện, Sự kiện, Không gian & Dịch vụ

Người dùng đồng ý trong chat thay ba banner demo có tên khách và ngày sinh nhật trên màn hình sân khấu.

- **Dữ liệu development (không nằm trong Git):** ba media mới cắt từ ảnh gốc ổ Z: (chỉ đọc), rộng 2560 px, có mô tả vi/en, gắn vào `heroImage` của ba trang và xuất bản hai ngôn ngữ; đổi `heroCaption` của Không gian & Dịch vụ cho khớp ảnh. Khung cắt đặt biển Red River Entertainment nằm dưới menu. Đã chạy xem trước; giá trị cũ ở `artifacts/anh-gmd/banners-cu.json` (gitignore).
- **File thay đổi:** [`a11y.spec.mjs`](tests/e2e/a11y.spec.mjs) (đo thêm tương phản ở `/vi/spaces/`).
- **Kiểm tra đã chạy:** Playwright Chromium: a11y 11, responsive 32, pages, lists và language 13, đều đạt; Lighthouse mobile 1 lần mỗi trang: 100, LCP 1578–1654 ms; `npm run check` đạt; xem ảnh chụp ở 390, 1440, 1905 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit; test .NET (không đổi mã .NET).
- **Tồn đọng:** ảnh demo có tên khách còn ở Giới thiệu, Hòa nhạc mùa xuân, Ngày hội mở cửa tham quan, Đêm nhạc mùa thu (sự kiện, album, bài tin); Production phải nhập lại ảnh.
- **Tiếp theo:** chờ người dùng quyết định thay các ảnh còn lại.

### 22/12/2026 15:31 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Làm lại trang Giới thiệu

Người dùng xem trang Giới thiệu và yêu cầu làm lại cho đủ nội dung, đẹp hơn. Nguyên nhân trang sơ sài: `eventTypes` và `featuredItems` trỏ tới mục không còn hiện được nên hai phần tự ẩn; bản tiếng Anh của `capability` chứa đoạn tiếng Việt do dữ liệu demo truyền sai tham số.

- **Công việc:** bố cục mới gồm lời giới thiệu kèm hai ảnh; tường ảnh bốn loại sự kiện; sân khấu và kỹ thuật (bốn hạng mục, ba con số) trên nền tối; bốn bước làm việc; ba album tiêu biểu; khối liên hệ có ảnh. Đủ hai ngôn ngữ.
- **Cấu trúc CMS** (qua Management API, uSync tự ghi): `aboutPage` thêm `introImages`, `occasions`, `strengths`, `steps`; Dictionary sửa `About.Who`, `About.EventTypes`, `About.Capability`, thêm `About.Process`; sinh lại model.
- **Dữ liệu development (không nằm trong Git):** nội dung và ảnh trang Giới thiệu, đã chạy xem trước. Dùng lại ảnh của các album, thêm một media banner. Bản cũ ở `artifacts/anh-gmd/about-cu.json` (gitignore). Banner cũ có tên khách không còn dùng ở trang này. Lời văn dựa trên bản biên tập redriverco `docs/noi-dung/bien-tap-van-phong-2026-12.md` và nội dung các trang không gian; phần bốn bước làm việc là bản đề xuất.
- **File chính:** `aboutPage.cshtml`, `Figures.cshtml` (khối con số dùng chung với Trang chủ), `AboutPageView.cs`, `ContentViews.cs`, `pages/about.css`, `count-up.ts`, `main.ts`, `home.ts`, `scripts/demo-content/fixed.mjs`, `tests/e2e/about.spec.mjs`, `a11y.spec.mjs`, `docs/phase-3/doi-chieu-section.md`.
- **Lỗi gặp và đã sửa:** hiệu ứng đếm số chạy trên mọi trang làm mất ruột form liên hệ (trùng thuộc tính `data-count`), test bắt được, đã giới hạn trong khối con số; LCP 2628 ms do ảnh banner nặng, cắt lại và dùng ảnh riêng cho điện thoại, còn 2402 ms.
- **Kiểm tra đã chạy** (máy chủ tạm cổng 5181/44398, bản Release build riêng): toàn bộ bộ Playwright trên Chromium đạt, các ca đặt vé bỏ qua vì đang tắt đặt vé; .NET 303 và 162 test đạt; `npm run check` đạt; Lighthouse mobile `/vi/about/` 3 lần: 97, LCP 2402 ms, CLS 0,0002; xem ảnh chụp ở 390, 1024, 1440, 1905 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit.
- **Tồn đọng:** ba con số (5+ năm, 700 khách, 40+ đêm diễn) là số demo, phải xác nhận trước Production (DL-11); công ty duyệt lời văn, bốn bước làm việc và địa điểm (DL-04); Production phải nhập uSync, nội dung và ảnh. Ảnh có tên khách còn ở Hòa nhạc mùa xuân, Ngày hội mở cửa tham quan, Đêm nhạc mùa thu. Máy chủ cổng 5180 còn chạy bản build cũ nên Trang chủ và Giới thiệu báo lỗi 500 cho đến khi build và khởi động lại.
- **Tiếp theo:** khởi động lại cổng 5180 khi người dùng đồng ý.

### 22/12/2026 15:35 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Khởi động lại máy chủ development

Người dùng đồng ý trong chat. Đã dừng máy chủ cổng 5180 (bản build cũ) và máy chủ tạm cổng 5181, build Release cả solution (0 lỗi, 0 cảnh báo), mở lại cổng 5180. Trang chủ và Giới thiệu hết lỗi 500.

- **Kiểm tra đã chạy** trên máy chủ mới: Playwright Chromium `about`, `home-sections`, `pages` (mọi URL trong sitemap) đạt.
- **Tồn đọng và tiếp theo:** như mục 15:31, trừ phần cổng 5180.

### 22/12/2026 15:38 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Bỏ phần bốn bước ở trang Giới thiệu

Người dùng yêu cầu bỏ phần “Từ lần trao đổi đầu đến giờ đón khách”.

- **Công việc:** gỡ phần này khỏi view, CSS và test; xóa trường `steps` của `aboutPage` và mục Dictionary `About.Process` (cả hai tạo cùng ngày, chưa commit), sinh lại model. Nội dung cũ ở `artifacts/anh-gmd/about-buoc-cu.json` (gitignore). Build Release và mở lại cổng 5180.
- **Kiểm tra đã chạy:** Playwright Chromium `about`, `a11y`, `pages` và `responsive` đạt; `npm run check` đạt; xem ảnh chụp ở 1440 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit; test .NET (chỉ bớt một trường ở view).
- **Tồn đọng:** như mục 15:31, trừ việc duyệt bốn bước làm việc.

### 22/12/2026 15:49 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Làm lại các trang Không gian & Dịch vụ

Người dùng yêu cầu làm lại trang tổng quan và bốn trang không gian: đẹp, đủ ý, không quá dài, dùng ảnh trong kho.

- **Trang tổng quan:** Hội trường lớn chiếm một hàng, ba không gian còn lại chia đều hàng dưới, thẻ nào cũng có thông số; ba dịch vụ đi kèm; khối liên hệ có ảnh.
- **Bốn trang không gian:** lời giới thiệu cạnh thông số; cụm 5 ảnh mở lớn được, liền ba tiện ích; sự kiện đã tổ chức (tự động); câu hỏi thường gặp; các không gian khác; khối liên hệ có ảnh. Đủ hai ngôn ngữ.
- **Cấu trúc CMS:** không thêm trường; Dictionary thêm `Space.Others` (qua Management API, uSync tự ghi).
- **Dữ liệu development (không nằm trong Git):** nội dung, ảnh của năm trang, đã chạy xem trước, người dùng cho phép trong yêu cầu. Dùng lại ảnh của các album, thêm 3 media cắt từ ảnh một buổi tiệc riêng. Bản cũ ở `artifacts/anh-gmd/sp-cu.json` (gitignore). Sửa thông số tiếng Anh còn lẫn chữ “cụm”.
- **File chính:** `spacesPage.cshtml`, `spacePage.cshtml`, `GalleryGrid.cshtml`, `SpacesPageView.cs`, `SpacePageView.cs`, `ContentViews.cs`, `ComponentViews.cs`, `pages/spaces.css`, `tests/e2e/spaces.spec.mjs` (mới), `docs/phase-3/doi-chieu-section.md`.
- **Lỗi gặp và đã sửa:** ảnh khăn trắng ở Phòng VIP làm chữ khối liên hệ chỉ đạt tương phản 4,02 (cần 4,5) và làm chìm menu, đã đổi ảnh tối hơn. Test lightbox trong `responsive.spec.mjs` thỉnh thoảng hỏng vì đo khung trước khi ảnh lớn tải xong (0×0); trang không lỗi, đã sửa test chờ ảnh tải xong và kiểm cả hai mép.
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `spaces`, `a11y`, `pages`, `home-sections`, `responsive`, `language`, `lists` đạt; .NET Core và Ticketing đạt; `npm run check` đạt; Lighthouse mobile `/vi/spaces/` 3 lần: 100, LCP 1653 ms, CLS 0; không cuộn ngang ở 390, 1024, 1440 px; xem ảnh chụp.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit; Lighthouse cho bốn trang con.
- **Tồn đọng:** kho không có ảnh chụp Phòng VIP, đang dùng ảnh bàn tiệc của sự kiện khác; ảnh Quầy bar là quầy tiệc nhẹ. Thông số (700 khách, 900 m², 12 m × 8 m, 12–20 khách, 4 phòng, 3 cụm LED, 120 đèn) vẫn là số demo; lời văn và câu trả lời thường gặp chờ công ty duyệt. Production phải nhập uSync, nội dung và ảnh.
- **Tiếp theo:** nhận ảnh Phòng VIP và số liệu thật.

### 22/12/2026 16:01 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Làm lại phần lọc của trang Sự kiện

Người dùng yêu cầu làm lại phần mở đầu trang Sự kiện (lời dẫn, tab, loại sự kiện).

- **Công việc:** hai tab thành tiêu đề lớn kèm số sự kiện, lời dẫn nằm bên phải; loại sự kiện thành hàng chữ có gạch đỏ ở mục đang chọn, kèm số lượng; giảm khoảng trống dưới banner. Lời dẫn nói về sự kiện sắp tới nên không hiện ở tab Đã tổ chức. Loại không có sự kiện ở tab đang xem thì ẩn; chỉ còn một loại thì ẩn cả hàng lọc.
- **File:** `eventListPage.cshtml`, `EventListPageView.cs`, `components/event-tabs.css`, `pages/events-list.css`, `tests/e2e/lists.spec.mjs` (thêm ca đối chiếu số trên bộ lọc với số thẻ). Không đổi cấu trúc CMS hay nội dung.
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `lists`, `a11y`, `pages`, `language`, `responsive` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 1024, 1440, 1905 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit.
- **Tồn đọng và tiếp theo:** như mục trước.

### 22/12/2026 16:07 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Thanh lọc trang Sự kiện, bản thứ hai

Người dùng xem bản tab chữ lớn kèm số lượng ở mục trước và không chấp nhận. Bản này thay thế.

- **Công việc:** thanh nền tối gắn liền dưới banner, tab đang xem là khối đỏ, loại sự kiện nằm bên phải; bỏ mọi con số; lời dẫn chuyển lên banner dưới tiêu đề (chỉ ở tab Sắp diễn ra). Điện thoại: hai tab chia đôi bề ngang, loại sự kiện xuống hàng. Giữ quy tắc ẩn loại không có sự kiện.
- **File:** `eventListPage.cshtml`, `EventListPageView.cs`, `PageBanner.cshtml` và `BannerView` (thêm `Lead` tùy chọn, trang khác không đổi), `components/event-tabs.css`, `components/banner.css`, `pages/events-list.css`, `tests/e2e/lists.spec.mjs` (ca mới: các loại cộng lại đủ danh sách, không loại nào mở ra trang trống).
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `lists`, `language`, `pages`, `a11y` (có tương phản chữ trên banner), `responsive`, `spaces`, `about` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 1024, 1440, 1905 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit.
- **Tồn đọng và tiếp theo:** như mục trước.

### 22/12/2026 16:13 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Làm lại trang Tin tức

Người dùng yêu cầu làm lại giao diện trang Tin tức cho đẹp hơn.

- **Công việc:** lời dẫn chuyển lên banner; nhóm tin và ô tìm kiếm thành thanh nền tối gắn liền dưới banner, cùng kiểu trang Sự kiện; bài nổi bật là ảnh lớn có chữ trên ảnh, bên cạnh là hai hoặc ba bài mới nhất, các bài còn lại xếp lưới ba cột; mỗi thẻ có tên nhóm tin. Nhóm chưa có bài thì ẩn. Lọc còn một bài thì thẻ nằm ngang.
- **File:** `newsListPage.cshtml`, `NewsCard.cshtml`, `NewsMeta.cshtml` (mới), `NewsListPageView.cs`, `ComponentViews.cs` (`NewsCardView.Category`), `pages/news.css`, `motion.ts`, `tests/e2e/lists.spec.mjs` (ca mới: bài nổi bật không lặp, mọi thẻ có nhóm tin, chữ không tràn thẻ). Không đổi cấu trúc CMS hay nội dung.
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `lists`, `language`, `pages`, `home-sections`, `a11y`, `responsive` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 1024 (tiếng Anh), 1440 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse cho trang này.
- **Tồn đọng và tiếp theo:** như mục trước.

### 22/12/2026 16:21 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Làm lại trang đọc bài viết

Người dùng yêu cầu làm lại giao diện trang đọc bài, sau trang danh sách Tin tức.

- **Công việc:** ảnh bìa thành banner có tiêu đề, tóm tắt, nhóm tin và ngày đăng (menu trong suốt như các trang có banner); thân bài hai cột, chữ tối đa 46rem, cột bên có sự kiện hoặc không gian liên quan kèm ảnh và ba tin mới nhất; ảnh kèm bài trải hết cột chữ thay cho ảnh nhỏ; mục lục, trích dẫn, danh sách và ảnh trong bài có kiểu mới; cuối bài có nút sao chép liên kết và liên kết về danh sách tin; bài liên quan một hoặc hai bài thì thẻ nằm ngang, không hở ô.
- **File:** `articlePage.cshtml`, `layout.cshtml`, `ArticlePageView.cs`, `pages/news.css`, `tests/e2e/lists.spec.mjs` (ca mới: mục lục trỏ đúng tiêu đề, bài gợi ý không lặp), `tests/e2e/a11y.spec.mjs` (đo thêm tương phản chữ trên banner của hai bài có ảnh sáng). Không đổi cấu trúc CMS hay nội dung.
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `lists`, `language`, `pages`, `home-sections`, `a11y`, `responsive` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 1024 (tiếng Anh), 1440 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse cho trang này. Kiểu trích dẫn, danh sách và ảnh chèn trong bài chưa xem trên bài thật vì bài mẫu chưa có.
- **Tồn đọng và tiếp theo:** thân của sáu bài mẫu vẫn là câu giữ chỗ, cần nội dung thật trước khi công bố; còn lại như mục trước.

### 22/12/2026 16:25 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Nội dung mẫu cho sáu bài viết

Người dùng đồng ý trong chat cho viết nội dung và ghi đè phần thân bài trong database development.

- **Công việc:** viết thân sáu bài bằng tiếng Việt và tiếng Anh (mỗi bài ba mục, một ảnh có chú thích, danh sách, câu trích), thay câu giữ chỗ. Chỉ đổi trường `body`, dùng ảnh đã có trong Media. Chạy xem trước, sao lưu rồi mới ghi.
- **File:** `pages/news.css` (khoảng cách gạch đầu dòng trong bài). Script nhập `artifacts/anh-gmd/bai-content.mjs` và bản sao lưu `artifacts/anh-gmd/bai-cu.json` nằm ngoài Git. Bộ nội dung demo trong `scripts/demo-content` chưa đổi nên dựng lại database từ đầu vẫn ra câu giữ chỗ.
- **Kiểm tra đã chạy** (Chromium, cổng 5180): cả 12 trang bài viết không còn câu giữ chỗ; `lists`, `language`, `pages`, `home-sections`, `a11y`, `responsive` đạt; `npm run check` đạt; xem ảnh chụp bốn bài ở 390, 1024 (tiếng Anh), 1440 px. Kiểu trích dẫn, danh sách và ảnh chèn trong bài, trước đây chưa xem được, nay đã xem.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse.
- **Tồn đọng và tiếp theo:** lời văn là bài mẫu, công ty cần duyệt trước khi công bố, nhất là các món trong thực đơn mùa lạnh, phần mô tả dàn đèn và diễn biến đêm nhạc mùa thu. Production phải nhập nội dung riêng. Còn lại như mục trước.

### 22/12/2026 16:36 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Mục lục bài viết và trang Thư viện ảnh

Người dùng yêu cầu làm lại khung mục lục trong bài viết và trang Thư viện ảnh.

- **Mục lục:** bỏ khung nền; tên khối bên trái, các mục xếp dòng có đường kẻ, cả dòng bấm được, mũi tên đỏ chỉ xuống.
- **Thư viện ảnh:** danh sách album thành tường ảnh ô to ô nhỏ xếp khít, tên, ngày và số ảnh nằm trên ảnh; lời dẫn lên banner. Trang album dùng cùng kiểu tường ảnh, chú thích nằm trên ảnh, thêm thanh thông tin dưới banner và ba album khác ở cuối trang. Bố cục tự lấp kín hàng với mọi số ảnh.
- **Sửa kèm:** test tương phản phát hiện đường dẫn trên banner Thư viện chỉ đạt 3,62 (cần 4,5) sau khi có lời dẫn; đã phủ tối thêm cho mọi banner có lời dẫn (Sự kiện, Tin tức, Thư viện, album).
- **File:** `galleryPage.cshtml`, `albumPage.cshtml`, `AlbumTile.cshtml` (mới), `GalleryGrid.cshtml`, `GalleryPageView.cs`, `pages/gallery.css`, `pages/news.css`, `components/banner.css`, `lists.spec.mjs` (ca mới: tường ảnh kín hàng ở 390, 800, 1440 px), `a11y.spec.mjs` (ca mới: tương phản chữ trên ảnh). Không đổi cấu trúc CMS hay nội dung.
- **Kiểm tra đã chạy** (Chromium, cổng 5180, build Release 0 lỗi): `lists`, `language`, `pages`, `spaces`, `about`, `home-sections`, `a11y`, `responsive` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 1024, 1440 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse cho các trang này.
- **Tồn đọng và tiếp theo:** như mục trước.

### 22/12/2026 16:44 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Trang Liên hệ

Người dùng yêu cầu làm lại giao diện trang Liên hệ.

- **Bố cục:** chia đôi màn hình. Nửa trái là ảnh của trang (trường ảnh đầu trang có sẵn trong CMS) mang tiêu đề, lời mời và thông tin liên hệ, đứng yên khi cuộn form; nửa phải là form, hiện ngay màn hình đầu. Điện thoại xếp dọc, ảnh ở trên. Trường, luật kiểm tra và đường gửi form không đổi.
- **Mục Địa điểm:** chỉ hiện địa điểm có bản đồ hoặc có địa chỉ khác địa chỉ chung; hiện tại chỉ có một địa điểm trùng địa chỉ nên mục này ẩn.
- **File:** `contactPage.cshtml`, `ContactPageView.cs`, `pages/contact.css`, `a11y.spec.mjs` (đo thêm tương phản chữ trên ảnh trang Liên hệ, cả với ảnh trắng). Không đổi CMS hay nội dung.
- **Kiểm tra đã chạy** (Chromium, build Release 0 lỗi): `lists`, `language`, `pages`, `spaces`, `home-sections`, `about`, `consult`, `event-enquiry`, `a11y`, `responsive` đạt; .NET 303 và 162 test đạt; `npm run check` đạt; xem ảnh chụp ở 390, 800, 1024, 1440 px. `consult` và `event-enquiry` ghi thêm yêu cầu giả (miền `example.test`) vào database development.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse cho trang này.
- **Tồn đọng:** ảnh đầu trang hiện tại có tên khách trên màn hình sân khấu. Trang đã canh ảnh về bên phải để tránh, nhưng ảnh chia sẻ mạng xã hội vẫn lộ; đề xuất thay bằng `khong-gian-ban-tiec.jpg`, chờ người dùng đồng ý vì là ghi đè nội dung.

### 22/12/2026 16:58 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Chuyển động khi cuộn trên mọi trang

Người dùng báo hầu hết các trang chưa có hiệu ứng khi cuộn tới từng mục và yêu cầu làm cho tất cả.

- **Nguyên nhân:** `motion.ts` chép từ redriverco có đánh dấu khối nhưng phần CSS (`showcase.css` bên redriverco, xem ở commit `9a80ed4`) chưa được mang sang, danh sách khối cũng là của redriverco. Trước lần này chỉ dải mời liên hệ và các con số có chuyển động.
- **Đã làm:** chữ và thẻ trồi lên, hiện dần lần lượt (0,8 giây); ảnh mở từ dưới lên như kéo màn sân khấu (1 giây); ảnh banner lùi nhẹ khi mở trang (2 giây). Thời lượng dài hơn mức 200–400 ms trong kế hoạch website vì đây là hiệu ứng vào khung, gần với bản redriverco đang chạy (0,9 giây). Vẫn chạy khi máy bật giảm chuyển động, đúng yêu cầu kế hoạch.
- **Giữ khả năng dùng:** tắt script, in trang hoặc `?motion=off` thì mọi thứ hiện sẵn; đi bằng phím Tab thì hiện sẵn mọi khối; trang đã vẽ xong mới tới script thì không giấu phần đang nhìn. Bỏ phần "vạch nhiên liệu" và mặt số cột bơm của redriverco vì website này không dùng.
- **Lỗi gặp khi làm, đã sửa:** bấm nút Gửi lúc nút đang trượt bị mất cú bấm; focus bàn phím rơi vào khối còn mờ. Cả hai có test riêng.
- **File:** `motion.ts`, `components/motion.css`, `tests/e2e/motion.spec.mjs` (mới, báo khi có mục bị bỏ sót chuyển động), `scripts/check-a11y.mjs` (tắt chuyển động trước khi quét để đo cả phần chưa cuộn tới).
- **Kiểm tra đã chạy** (Chromium, cổng 5180): `motion`, `lists`, `language`, `pages`, `spaces`, `about`, `home-sections`, `slides`, `consult`, `event-enquiry`, `a11y`, `responsive`, `access`, `inp` đạt; `npm run check` đạt; xem chuỗi khung hình ở 1440 px. Không đổi mã .NET nên không chạy lại test .NET.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse. Các ca `booking` cần mở đặt vé nên bị bỏ qua.

### 23/12/2026 08:30 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Rà soát toàn bộ câu chữ theo giọng trang trọng

Người dùng yêu cầu rà lại mọi nội dung cho trang trọng, lịch sự vì khách phần lớn là khách cao cấp, cán bộ và người lớn tuổi; bỏ lối tả “tông đỏ đen”. Người dùng xem bảng đối chiếu và đồng ý ghi đè trong chat trước khi chạy.

- **Quy ước giọng văn từ nay:** xưng “Quý khách” và “chúng tôi”, không dùng “bạn”; câu mời dùng “Kính mời”, “Quý khách vui lòng”; không tả màu khăn, nơ, đèn khi không cần; không dùng câu khẩu ngữ. Tên album tiếng Việt không để tiếng Anh.
- **Đã làm (database development):** 408 câu tiếng Việt, 164 câu tiếng Anh ở 38 trang/mục, mô tả ảnh và 84 khóa từ điển (nút, biểu mẫu, thông báo). Album “Hội trường tông đỏ đen” thành “Hội trường tiệc bàn tròn”, đường dẫn cũ tự chuyển 301 sang `/gallery/hoi-truong-tiec-ban-tron/`; “Year End Party 2026” thành “Tiệc tất niên 2026”; “Mini show Chờ Đông” thành “Đêm nhạc Chờ Đông”; “Đêm acoustic tháng Giêng” thành “Đêm nhạc acoustic tháng Giêng”.
- **Trong mã:** thư xác nhận giữ chỗ gửi khách (`BookingMail.cs`), tiêu đề thư phản hồi tư vấn (`ConsultMailHtml.cs`), bộ dựng nội dung mẫu (`scripts/demo-content`), test `event-enquiry` theo tên sự kiện mới, từ điển uSync.
- **Giữ nguyên:** số liệu, ngày giờ, chương trình và các ô `[chờ công ty: …]`. Hai trang pháp lý đổi xưng hô và lời văn, vẫn là bản nháp chờ pháp chế.
- **Sao lưu nội dung cũ:** `artifacts/cau-chu/sao-luu.json` (ngoài Git).
- **Kiểm tra đã chạy** (Chromium, cổng 5180): quét 68 trang hai ngôn ngữ không còn “bạn”, “đỏ đen”; xem ảnh chụp ở 390 và 1440 px, không tràn chữ; `motion`, `lists`, `language`, `consult`, `event-enquiry`, `slides`, `home-sections`, `a11y`, `responsive`, `pages`, `spaces`, `about`, `access` đạt; .NET 303 + 162 đạt; `npm run check` đạt.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse, `inp` (không đổi script giao diện). Các ca `booking` cần mở đặt vé.
- **Tồn đọng:** lời văn cần công ty duyệt; bản Production phải nhập lại nội dung và từ điển.

### 23/12/2026 09:10 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Số điện thoại và Facebook ở trang Liên hệ, thanh trên cùng

Người dùng yêu cầu thêm số liên hệ và trang Facebook `facebook.com/trungtamsukiensonghong` vào trang Liên hệ và thanh trên cùng.

- **Đã làm:** điền hai ô còn trống Hotline và Facebook ở Cấu hình website (database development); số lấy từ phần thông tin công khai của chính trang Facebook đó. Thanh trên cùng có số điện thoại và Facebook; trang Liên hệ có thêm dòng Facebook; menu điện thoại, chân trang và dữ liệu có cấu trúc (`sameAs`) cũng nhận.
- **Nút gọi nổi:** tự hiện khi có số. Thu về biểu tượng tròn và bỏ hiệu ứng lắc vì bản cũ che ô “Thiết bị & nhạc cụ” ở Trang chủ và che form trên điện thoại. Phần còn lại của TD-08 vì vậy đã xong.
- **Lỗi chuyển động phát hiện khi test, đã sửa:** vuốt nhanh nhảy qua một khối thì khối đó vẫn bị giấu ở phía trên; nay khối bị nhảy qua hiện sẵn (`motion.ts`, có test hồi quy trong `motion.spec.mjs`). Test tương phản ảnh trong `a11y.spec.mjs` bỏ nút gọi nổi ra trước khi đo.
- **File:** `Header.cshtml`, `MobileMenu.cshtml`, `HotlineButton.cshtml`, `ContactInfo.cshtml`, `ContactPageView.cs`, `entertainment-brand.css`, `hotline.css`.
- **Kiểm tra đã chạy** (Chromium, cổng 5180): `a11y`, `responsive`, `pages`, `access`, `consult`, `event-enquiry`, `language`, `motion`, `home-sections`, `lists`, `slides`, `spaces`, `about` đạt; .NET 303 + 162 đạt; `npm run check` đạt; xem ảnh chụp 390, 1440 px.
- **Kiểm tra chưa chạy:** Edge, Firefox, WebKit, Lighthouse.
- **Tồn đọng:** DL-05 chờ công ty xác nhận dùng số này hay hotline tập đoàn mà website cũ đang ghi.
- **Bổ sung cùng ngày:** người dùng yêu cầu thay email mẫu ở Cấu hình website bằng email công khai trên trang Facebook của trung tâm. Địa chỉ giữ nguyên. Người nhận yêu cầu tư vấn là cấu hình riêng, không đổi.

### 23/12/2026 09:15 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Cấu hình máy chủ gửi thư trong Backoffice

Người dùng yêu cầu có chỗ cấu hình email (người nhận, SMTP) trong trang quản trị. Thay đổi so với mục 6 đặc tả Phase 7, vốn
để SMTP ở cấu hình máy chủ.

- **Đã làm:** mục Tư vấn có thêm tab “Gửi thư (SMTP)”, chỉ quản trị viên: máy chủ, cổng, mã hóa, tài khoản, mật khẩu, địa chỉ
  và tên người gửi, nút gửi thư thử. Tab “Người nhận” giữ nguyên. Thư tư vấn, đặt chỗ và thư hệ thống Umbraco dùng chung cấu
  hình này; chưa lưu thì vẫn dùng cấu hình máy chủ.
- **Bảo mật:** mật khẩu mã hóa trong bảng `rrMailSettings`, API không trả ra; đổi máy chủ hoặc tài khoản thì phải nhập lại
  mật khẩu; tối đa 5 thư thử mỗi phút.
- **Lỗi có sẵn, đã sửa:** tab “Người nhận” không liệt kê được địa chỉ sai, vì giao diện Umbraco che phản hồi 400 thiếu
  `type`, `title`, `status` (`InputRejected.cs`).
- **Nguồn:** redriverco commit 9a80ed4: `RedRiver.Core/Consult/MailSettings.cs`; `RedRiver.Web/Consult/MailSettingsService.cs`,
  `MailSettingsController.cs`, `MailSettingsRow.cs`, `RedRiverEmailSender.cs`; `Backoffice/consult/mail-settings.element.ts`.
- **File:** `Core/Mail/SmtpSettings.cs`; `Web/Consult/` (`MailSettings*.cs`, `MailSecrets.cs`, `MailSmtp.cs`,
  `BackofficeEmailSender.cs`, `SmtpMailSender.cs`, `InputRejected.cs`, `ConsultComposer.cs`); bước migration `rre-mail-1`;
  `Backoffice/consult/`; `SmtpSettingsTests.cs`; `build-assets.mjs`.
- **Kiểm tra đã chạy:** .NET 321 + 162 đạt. Với máy chủ thư giả trên máy: lưu sai báo lỗi từng ô, sai mật khẩu báo đúng lỗi, lưu
  và gửi thử được, thư tư vấn trong hàng đợi gửi được, khởi động lại vẫn đọc được mật khẩu, chưa đăng nhập nhận 401, nhóm Tiếp
  nhận tư vấn nhận 403. Xem tab bằng Chromium. E2E Chromium 66 ca đạt (mọi spec trừ `a11y`, `responsive`, `booking`, `inp`); `npm run check` đạt.
- **Kiểm tra chưa chạy:** gửi qua SMTP thật; Edge, Firefox, WebKit.
- **Tồn đọng:** người nhận đơn đặt chỗ vẫn là khóa cấu hình. Database development còn một tài khoản thử `@example.test` đã
  khóa, vì Umbraco không cho xóa tài khoản từng đăng nhập.

### 23/12/2026 09:35 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Bộ script đóng gói, cài đặt, cập nhật máy chủ

Người dùng yêu cầu bộ script như dự án redriverco để đưa lên máy chủ chạy thử. Chuẩn bị cho Phase 11, **chưa** đụng máy chủ
nào; Phase 11 chưa bắt đầu. Người dùng giữ và tự trỏ tên miền (DL-09).

- **Đã làm:** `scripts/xuat-ban-giao.ps1` (đóng gói code, database, ảnh), `scripts/cai-ban-giao.ps1` (cài, sao lưu, khôi phục),
  `scripts/cap-nhat.ps1` (chỉ cập nhật code từ GitHub Release), bước đặt gói vào Release `ban-moi-nhat` trong
  `.github/workflows/build.yml` (chỉ chạy trên `main`), hướng dẫn `docs/van-hanh/deploy.md`. `build.ps1` dọn thư mục publish cũ.
- **Nguồn:** redriverco commit 9a80ed4, các file cùng tên, `.github/workflows/build.yml`, `docs/van-hanh/deploy.md`.
- **Khác bản gốc:** gói bỏ đơn vé, yêu cầu tư vấn, hàng đợi thư, cấu hình SMTP, phiên đăng nhập, khóa tài khoản thử; tự tạo
  `web.config` lần đầu, mặc định `Staging` (không lập chỉ mục); từ chối thư mục hoặc database của website khác.
- **Lỗi của script gốc, đã sửa ở đây:** khôi phục luôn lỗi vì SqlPackage Import không nhận `AllowIncompatiblePlatform`; cài đè
  xóa mất nội dung `umbraco/Data` (có khóa mật khẩu SMTP) và `umbraco/Logs`. redriverco nhiều khả năng còn hai lỗi này, chưa
  sửa bên đó.
- **Kiểm tra đã chạy:** .NET 321 + 162 đạt, build 0 lỗi 0 cảnh báo, `npm run check` đạt. Tạo gói thật; diễn tập trên LocalDB với
  thư mục và database riêng: chạy thử, cài lần đầu, cài đè, khôi phục, chặn nhầm thư mục và database; bản cài mở được 15 địa
  chỉ, ảnh tải được, đăng nhập Backoffice được, 0 yêu cầu tư vấn, chỉ còn một tài khoản mở. Đã xóa bản diễn tập.
- **Kiểm tra chưa chạy:** cài trên IIS và SQL Server thật; SQL login có mật khẩu; tải gói từ GitHub Release (chưa có Release);
  `xuat-ban-giao.ps1` không kèm `-SkipBuild` (các bước build, test, publish đã chạy riêng).
- **Bằng chứng:** gói ở `artifacts/ban-giao/RedRiverEnt-20261223-0923` (ngoài Git, có `TAI-KHOAN.txt`). Gói tạo từ mã chưa commit.
- **Tiếp theo:** cần cổng, thư mục, database trống trên máy chủ, rồi làm theo `deploy.md` mục 2.

### 23/12/2026 09:45 (Asia/Bangkok, UTC+07:00) — Sau Phase 10 — Cấu hình mã phân tích, đóng gói lại

Người dùng yêu cầu một chỗ cấu hình GA4, Google Tag Manager và mã phân tích khác. Thêm ngoài phạm vi Phase 10.

- **Đã làm:** Cấu hình website có tab “Mã phân tích” với ba ô: mã GA4, mã Google Tag Manager, đoạn mã khác đặt trong head. Chỉ
  quản trị viên sửa được (`ProtectionGuard` có sẵn). Mã sai dạng bị chặn khi xuất bản và không bao giờ in ra trang. Không gửi
  ở máy phát triển, trang xem trước và trang xác nhận đơn.
- **Nguồn:** redriverco commit 9a80ed4, `Views/Partials/Layout/Analytics.cshtml`; ở đây nhập trong Backoffice thay cho file cấu hình.
- **File:** `Core/Site/AnalyticsCodes.cs`, `AnalyticsCodesTests.cs`, `Views/Partials/Layout/AnalyticsHead.cshtml`,
  `Views/layout.cshtml`, uSync `sitesettings.config`, `SiteSettings.generated.cs`, `ghi-chu-phat-hanh.md`, `deploy.md`.
- **Kiểm tra đã chạy:** `xuat-ban-giao.ps1` chạy trọn (đủ bước `build.ps1`, .NET 333 + 162 đạt). Cài gói mới vào database tạm, môi
  trường Staging: mã sai bị từ chối; mã đúng có trên trang tiếng Việt, tiếng Anh, không có ở trang xác nhận đơn; Chromium gọi đúng
  hai địa chỉ của Google (đã chặn, không gửi thật), không lỗi JavaScript; xóa mã thì hết. Đã xóa bản cài thử. E2E Chromium 66 ca đạt.
- **Kiểm tra chưa chạy:** mã thật trên GA4 và Google Tag Manager; trang xem trước; e2e `a11y`, `responsive`, `booking`, `inp`.
- **Bằng chứng:** gói `artifacts/ban-giao/RedRiverEnt-20261223-0937`, thay cho gói 0923. Gói tạo từ mã chưa commit.
- **Tồn đọng:** Chính sách bảo mật đang ghi không dùng công cụ phân tích của bên thứ ba: phải sửa trước khi nhập mã. Khi làm tiêu
  đề bảo mật (TD-05), CSP phải cho phép địa chỉ của công cụ phân tích.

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

| Thời điểm                                     | Thay đổi                                                                                             | Ảnh hưởng baseline              | Lý do/nguồn                                  |
| --------------------------------------------- | ---------------------------------------------------------------------------------------------------- | ------------------------------- | -------------------------------------------- |
| 18/12/2026 (Asia/Bangkok, UTC+07:00)          | Khởi tạo theo dõi                                                                                    | 74 task, 12 phase; 0 hoàn thành | Người dùng yêu cầu làm theo khuôn redriverco |
| 18/12/2026 11:48:12 (Asia/Bangkok, UTC+07:00) | Thêm tiếng Anh từ bản đầu (CR-001): URL `/vi`, `/en`, nội dung và email hai ngôn ngữ                 | Không đổi baseline 74 task      | Yêu cầu người dùng trong chat 18/12/2026     |
| 19/12/2026 (Asia/Bangkok, UTC+07:00)          | Câu hỏi thường gặp thành khối trong trang; nhóm “Tiếp nhận tư vấn” tạo ở Phase 7                     | Không đổi baseline 74 task      | Người dùng duyệt thiết kế Phase 3            |
| 21/12/2026 04:08 (Asia/Bangkok, UTC+07:00)    | Phase 9 có bước chuẩn bị: nội dung demo giống thật ở development (P09-T01/T02), xóa ở P09-T06        | Không đổi baseline 74 task      | Yêu cầu người dùng trong chat 21/12/2026     |
| 22/12/2026 11:24 (Asia/Bangkok, UTC+07:00)    | Hero Trang chủ có slide: trường CMS `heroSlides`, nút tạm dừng                                       | Không đổi baseline 74 task      | Yêu cầu người dùng trong chat 22/12/2026     |
| 22/12/2026 11:35 (Asia/Bangkok, UTC+07:00)    | Thẻ sự kiện chỉ hiện nhãn Sắp mở bán, Hết vé, Đã đóng đặt vé (kế hoạch website 2.5 ghi luôn có nhãn) | Không đổi baseline 74 task      | Yêu cầu người dùng trong chat 22/12/2026     |
