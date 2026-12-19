# Thiết kế Phase 6 — Sự kiện, Tin tức và Thư viện ảnh

**Ngày:** 19/12/2026. **Trạng thái:** chờ người dùng duyệt spec (thiết kế tóm tắt đã duyệt 19/12/2026). **Task:**
P06-T01 đến P06-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 2.2, 3.4, 3.6, 3.7 và 4.9,
[kế hoạch Phase 6](../../../KE-HOACH-TRIEN-KHAI.md#phase-6),
[thiết kế Phase 5](2026-12-19-phase-5-trang-gioi-thieu-design.md).

## 1. Mục đích

Khách tìm được sự kiện sắp diễn và đã tổ chức, đọc và tìm tin, xem ảnh theo album, ở cả hai ngôn ngữ. Nhân viên chỉ cần
xuất bản nội dung trong Backoffice; sự kiện tự đổi tab khi qua giờ kết thúc.

**Không làm:** đặt chỗ và hạng vé (Phase 8); form Liên hệ (Phase 7); nội dung thật, SEO đầy đủ, dữ liệu có cấu trúc và
chuyển URL cũ (Phase 9); tìm kiếm toàn website.

**Phải tránh:** bản nháp lộ qua danh sách, tìm kiếm hoặc bài liên quan; section rỗng còn tiêu đề; lỗi trang khi tham số
URL lạ; bộ lọc chỉ chạy khi có script.

## 2. Cách làm đã xét

| Cách                                                                     | Được                                    | Mất                                     |
| ------------------------------------------------------------------------ | --------------------------------------- | --------------------------------------- |
| A. Sao chép lọc, phân trang, mục lục, tìm không dấu từ redriverco và sửa | Đã chạy thật, có sẵn test, cùng Examine | Phải bỏ phần lĩnh vực, đổi namespace    |
| B. Viết mới                                                              | Vừa khít dự án                          | Tốn công, dễ lặp lại lỗi bên kia đã sửa |

**Đã chọn cách A** (người dùng duyệt 19/12/2026). Nguồn: redriverco commit `9a80ed4`, các file
`RedRiver.Core/Site/{NewsList,NewsQuery,SearchText,ArticleOutline}.cs` và
`RedRiver.Web/Site/{NewsSearch,NewsSearchComposer,NewsListPageView}.cs`. Ghi nguồn trong nhật ký.

## 3. Quy tắc chung

- Như Phase 5: mỗi trang một view và một lớp dựng dữ liệu ở `Web/Site`; quy tắc lọc, sắp, phân trang ở `Core`, có unit
  test, nhận thời điểm hiện tại làm tham số.
- Chỉ lấy trang truy cập được ở ngôn ngữ đang xem (`SiteContextFactory.IsRoutable`).
- Trạng thái lọc nằm trên URL, lọc và phân trang chạy ở máy chủ: tab, nhóm là liên kết; ô tìm là form GET. Không cần
  script.
- Tham số lạ bị bỏ; số trang vượt giới hạn đưa về trang gần nhất; ô tìm tối đa 100 ký tự.
- Đổi ngôn ngữ giữ nguyên tham số lọc, nên mã trong URL giống nhau ở hai ngôn ngữ.
- Thành phần phân trang dùng chung cho Sự kiện và Tin tức, có Trước, Sau và số trang.
- Chữ giao diện lấy từ Dictionary; thiếu thì thêm vào uSync.
- Không thêm loại trang hoặc trường CMS mới. Nếu thiếu trường, ghi thành thay đổi và hỏi.

## 4. Danh sách Sự kiện (P06-T01)

URL: `/events?tab=past&type=<mã>&page=<n>`.

- Banner, H1, đoạn dẫn (`lead`) nếu có.
- Hai tab: Sắp diễn ra (mặc định, giờ bắt đầu tăng dần) và Đã tổ chức (`tab=past`, giảm dần). Sự kiện đang diễn ra thuộc
  "Sắp diễn ra" cho tới giờ kết thúc; không có giờ kết thúc thì tính theo giờ bắt đầu. Sự kiện thiếu giờ bắt đầu không
  hiện.
- Lọc theo loại chỉ hiện khi các sự kiện truy cập được có từ hai loại trở lên. Mã loại lấy từ tên mục Loại sự kiện,
  bỏ dấu, nối gạch ngang; chữ hiển thị lấy `displayName` theo ngôn ngữ. Đổi tab hoặc loại thì về trang 1.
- Lưới thẻ `EventCard` có sẵn, 9 thẻ mỗi trang.
- Tab "Sắp diễn ra" trống: hiện `emptyMessage` (trống thì nhãn Dictionary), nút xem sự kiện đã tổ chức và nút liên hệ.
  Tab khác hoặc bộ lọc không có kết quả: thông báo và nút bỏ lọc.

## 5. Tin tức (P06-T02, T03, T04)

### 5.1. Danh sách

URL: `/news?category=<mã>&q=<chữ>&page=<n>`.

- Ba nhóm, mã URL: `activities` (Hoạt động), `events` (Sự kiện đã tổ chức), `knowledge` (Kiến thức tổ chức sự kiện). Tên
  hai ngôn ngữ lấy từ Dictionary. Luôn hiện cùng mục "Tất cả".
- Bài nổi bật: bài chọn ở `featuredArticle`; chưa chọn hoặc không truy cập được thì lấy bài mới nhất. Chỉ hiện ở trang 1
  khi không lọc; khi không lọc thì bài này không lặp trong lưới.
- Lưới 9 bài mỗi trang, ngày mới nhất trước (`publishedOn`), cùng ngày thì theo tên.
- Không có kết quả: thông báo và nút bỏ lọc. Chưa có bài nào: chỉ còn banner và thông báo.

### 5.2. Bài viết

- Breadcrumb, nhóm, H1, mô tả, ngày, ảnh đại diện.
- Nội dung `body`; sau đó lưới ảnh `images` có chú thích, dùng `GalleryGrid`.
- Mục lục khi `body` có từ ba tiêu đề H2 hoặc H3.
- Nút sao chép liên kết (script `copy.ts` có sẵn; không có clipboard thì ẩn).
- Liên kết tới sự kiện và không gian được gắn, chỉ khi trang đó truy cập được.
- Tối đa ba bài liên quan: ưu tiên cùng sự kiện hoặc cùng không gian, rồi cùng nhóm, mới nhất trước. Không đủ thì hiện
  ít hơn, không lấy bài khác nhóm để lấp.

### 5.3. Tìm kiếm

- Examine trên chỉ mục công khai (External), thêm mỗi ngôn ngữ một trường chữ đã bỏ dấu gồm tên bài và mô tả.
- Gõ có dấu hay không dấu đều ra; mọi từ phải khớp, khớp đầu từ. Chuỗi không có chữ hoặc số thì không có kết quả.
- Chỉ mục lỗi thì trang vẫn mở, hiện thông báo tạm thời không tìm được, và ghi log.
- Sau khi triển khai cần dựng lại chỉ mục một lần; ghi vào biên bản.

## 6. Thư viện ảnh (P06-T05)

- Danh sách: nền tối, lưới ô album gồm ảnh bìa, tên, ngày, tên sự kiện liên quan (nếu truy cập được). Ngày mới nhất
  trước, không phân trang. Chưa có album: nhãn `Gallery.NoAlbums`.
- Album: banner, ngày, liên kết sự kiện, lưới `GalleryGrid`, nút về Thư viện. Album rỗng: nhãn `Gallery.EmptyAlbum`.
- Mở ảnh lớn: khung xem có sẵn đã có chú thích và phím mũi tên; thêm vuốt ngang trên màn hình cảm ứng.
- Gắn với sự kiện: trang sự kiện đã diễn ra đã hiện album được chọn ở sự kiện (Phase 4). Album dùng `relatedEvent` để
  hiện liên kết ngược. Hai trường độc lập, không tự đồng bộ.

## 7. Kiểm tra (P06-T06)

- Unit test ở `Core`: chia tab quanh giờ kết thúc, đọc và ghi tham số URL, phân trang, bài liên quan, bỏ dấu, mục lục.
- Trên máy phát triển (`RedRiverEntDev`), thêm nội dung mẫu nhãn MẪU/SAMPLE đủ để thử phân trang, hai loại sự kiện, ba
  nhóm tin, một album rỗng. Không ghi đè nội dung sẵn có.
- Trên trình duyệt: lọc, tìm, phân trang, nút quay lại, đổi ngôn ngữ, gỡ xuất bản không lộ, màn hình hẹp, bàn phím, tắt
  script; lưu ảnh và biên bản ở `docs/phase-6/`.
- Sự kiện qua ngày: chứng minh bằng unit test và một sự kiện mẫu có giờ kết thúc sát thời điểm thử.

## 8. Việc người thực hiện tự quyết

Tên lớp, chia file CSS, cách dựng HTML trong phạm vi bộ mẫu Phase 1, số lượng nội dung mẫu.
