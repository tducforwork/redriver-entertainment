# Thiết kế Phase 9 — Nội dung thật, SEO và chuyển dữ liệu

**Ngày:** 21/12/2026. **Trạng thái:** người dùng duyệt hướng thiết kế tóm tắt 21/12/2026 ("ok"); spec chờ duyệt. **Task:**
P09-T01 đến P09-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 2.2, 3.9, 4.9 và 4.11,
[kế hoạch Phase 9](../../../KE-HOACH-TRIEN-KHAI.md#phase-9),
[bảng chuyển URL và dữ liệu chờ](../../phase-0/chuyen-url-va-du-lieu-cho.md),
[phân loại ảnh cũ](../../phase-0/du-lieu-website-cu.md), [thiết kế Phase 8](2026-12-21-phase-8-dat-ve-design.md).

## 1. Mục đích

Website xem được như thật để người dùng duyệt giao diện, SEO và chuyển hướng trong lúc công ty chưa giao nội dung và dữ
liệu thật; khi công ty giao, thay nội dung mà không phải sửa mã. Phase này **không** làm website đủ điều kiện công bố: nội
dung thật, chính sách đã duyệt và quyền dùng ảnh vẫn chờ công ty (DL-03 đến DL-14, DL-19 đến DL-23).

Vì vậy phase chia hai phần:

| Phần                    | Task                    | Kết quả được                                                               |
| ----------------------- | ----------------------- | -------------------------------------------------------------------------- |
| Hạ tầng, làm hoàn chỉnh | T04, T05, T06 (công cụ) | SEO, chuyển hướng, công cụ dọn dữ liệu và công cụ kiểm tra trước phát hành |
| Nội dung, chờ công ty   | T01, T02, T03           | Bộ demo ở development; bản nháp chính sách; quy trình nhập nội dung thật   |

Trạng thái cuối phase dự kiến: **Hoàn thành kỹ thuật — chờ nội dung/duyệt** (đúng AGENTS.md); T01, T02, T03 không được
ghi "Hoàn thành".

**Không làm:** nội dung thật, bản dịch tiếng Anh đã hiệu đính, văn bản pháp lý đã duyệt, công bố ảnh cũ ngoài development,
thay đổi baseline 74 task, thêm loại trang CMS, thanh toán/QR/sơ đồ ghế (ngoài phạm vi mục 4.7).

**Phải tránh:** bộ demo lọt lên staging/production; chữ demo đọc như sự thật đã xác nhận; xóa nhầm nội dung thật; công
cụ xóa chạy mà người dùng chưa đồng ý; lộ dữ liệu khách hoặc bí mật vào log, repo, bằng chứng; làm website staging bị
lập chỉ mục.

## 2. Cách làm đã xét

| Cách                                                                                                                       | Được                                                                   | Mất                                                           |
| -------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------- | ------------------------------------------------------------- |
| A. Bộ demo là script Management API (như `seed-noi-dung.mjs`), khóa node cố định; SEO và chuyển hướng là mã trong Web/Core | Lặp lại được, xóa đúng phần, đã quen; test bằng `node --test` và xUnit | Nội dung demo nằm trong script, không phải trong Git của CMS  |
| B. Nhập demo tay trong Backoffice                                                                                          | Giống cách biên tập viên làm thật                                      | Không lặp lại, không xóa chính xác ở T06, không có bằng chứng |
| C. Xuất uSync cho nội dung demo                                                                                            | Lặp lại được                                                           | Nội dung vào Git, dễ lọt lên môi trường khác — trái ràng buộc |

**Chọn A** (đề xuất; người dùng duyệt hướng 21/12/2026). Mọi node demo có khóa xác định
(`nodeId("demo:<khóa>")`), nằm trong một danh sách (manifest) mà script xóa ở T06 và công cụ kiểm tra trước phát hành cùng
đọc.

## 3. Bộ demo (P09-T01, P09-T02)

Quy ước **do người thực hiện chọn, người dùng có thể đổi:**

- **Nhận diện demo mà không in "MẪU" lên trang.** Người dùng muốn xem giống thật nên chữ hiển thị không mang nhãn MẪU.
  Nhận diện bằng khóa node xác định, thư mục Media tên `Demo` (mọi ảnh demo nằm trong đó) và, với khối số liệu, nguồn
  ghi `Demo — chưa xác nhận`. Số liệu cụ thể (sức chứa, diện tích, giá) là **giả định để xem bố cục**, không phải sự thật.
- **Địa điểm:** tầng 6 Sông Hồng Gamuda (người dùng chốt 21/12/2026, chỉ cho demo; DL-04 vẫn chờ công ty). Không ghi số
  nhà hay địa chỉ hành chính chưa được xác nhận; dùng tên tòa nhà và tầng.
- **Phạm vi nội dung:** cây trang cố định (Trang chủ, Giới thiệu, Không gian & Dịch vụ + 4 không gian, Sự kiện, Tin tức,
  Thư viện ảnh, Liên hệ, 2 trang chính sách); khoảng 6 sự kiện phủ đủ chế độ vé (đặt trên website, liên kết ngoài, không
  bán vé, đã qua); 5–6 bài tin trong ba nhóm; 2–3 album; đối tác, nghệ sĩ, loại sự kiện đủ để lọc. Tiếng Việt trước, tiếng
  Anh cùng lúc nhưng **là bản dịch nháp chưa hiệu đính**.
- **Ảnh:** từ 59 ảnh cũ đã phân loại (`phan-loai-anh-RE-2026-12-03.csv`, mức tin cậy A). Nguồn nằm ngoài Git; script đọc
  từ `C:\asp\redriver-entertainment-du-lieu-cu`, **không sao chép vào repo**. Ảnh dùng được chỉ ở development (DL-23 chưa
  có). Mỗi ảnh có chú thích, văn bản thay thế VI/EN, điểm lấy nét (P09-T02) và được nén trước khi tải lên
  (cạnh dài tối đa 2400 px, JPEG chất lượng khoảng 82; xóa EXIF GPS nếu có). Công cụ nén: ưu tiên không thêm gói
  (PowerShell/.NET sẵn có); nếu cần thêm gói thì hỏi người dùng.
- **Đặt vé demo (làm sau Phase 8, nay đã đủ):** hạng vé và giá cho các sự kiện chế độ "Đặt chỗ trên website", ở cơ sở dữ
  liệu development. Cách tạo (script SQL idempotent hay dịch vụ Ticketing) do người thực hiện chọn; khóa theo `ContentKey`
  của sự kiện demo để T06 xóa đúng.
- **Ghi vào database development** (tạo, sửa, xóa node, tải ảnh) cần người dùng đồng ý trong chat **ngay trước khi chạy
  thật**; chạy xem trước (`--preview`) trước và báo kết quả. Bộ demo thay thế cây "MẪU" của Phase 3–8 bằng cờ
  `--replace-samples` (xem trước, rồi mới chạy thật khi được đồng ý).

## 4. Chính sách (P09-T03)

Soạn bản nháp VI/EN cho hai trang đã có trong sitemap, **chưa duyệt, không gắn nhãn đã duyệt**:

- **Chính sách bảo mật:** dữ liệu thu thập (form tư vấn; đặt vé: họ tên, điện thoại, email, ghi chú, nội dung đơn), mục
  đích, ai nhận (người phụ trách đơn của công ty), thời hạn lưu (**ô trống chờ công ty**), quyền của người dùng, liên hệ,
  cookie (website không dùng cookie theo dõi; ghi đúng theo mã thực tế sau khi rà).
- **Điều khoản sử dụng,** gồm mục **hủy/đổi vé** (kế hoạch Phase 9 yêu cầu chính sách hủy/đổi vé; sitemap mục 2.1 chỉ có hai
  trang chính sách nên mục này nằm trong Điều khoản, **không thêm loại trang** — lựa chọn của người thực hiện). Nội dung
  nhấn mạnh bản khung: giữ chỗ chưa thanh toán trực tuyến, nhân viên liên hệ xác nhận.
- Mọi chỗ cần dữ kiện của công ty (pháp nhân DL-03, thời hạn lưu, hạn hủy/đổi, phí) để dạng **trường chờ điền** và được
  liệt kê trong danh sách dữ liệu chờ; không bịa số. Hiển thị demo dùng chữ trung tính, không giả làm văn bản đã duyệt.
- Trạng thái: "Hoàn thành kỹ thuật — chờ công ty duyệt". Không tuyên bố đây là tư vấn pháp lý.

## 5. SEO (P09-T04)

Bắt đầu bằng rà `SeoHead.cshtml`, `SiteContext` và `ICompSeo` (đã có `seoTitle`, `seoDescription`, `seoImage`,
`seoNoIndex`, `seoShareTitle`), rồi hoàn thiện:

- **Metadata:** tiêu đề, mô tả, `canonical` tuyệt đối theo ngôn ngữ, `hreflang` vi/en/`x-default` trên mọi trang có hai
  bản, Open Graph và Twitter Card với ảnh chia sẻ (`seoImage` → ảnh trang → ảnh mặc định ở Site Settings → ảnh tĩnh dự
  phòng), `og:locale`.
- **Tên miền gốc:** lấy từ cấu hình (đã có khóa `PublicBaseUrl` ở phần đặt vé; dùng đúng cấu hình đó nếu ngữ nghĩa khớp,
  nếu không thêm khóa riêng `Seo:PublicBaseUrl`). Không suy ra từ `Host` của yêu cầu (tránh canonical sai sau proxy).
  Production dùng `https://redriver-entertainment.com.vn` (DL-09 chưa xác nhận → để cấu hình, không cứng trong mã).
- **`sitemap.xml`:** liệt kê trang công khai của cả hai ngôn ngữ kèm `xhtml:link` thay thế và `lastmod`; loại trang
  `seoNoIndex`, 404, `/quan-ly-ve`, trang xác nhận đơn, kết quả tìm kiếm và các trang tham số. Sinh từ cây nội dung đã xuất
  bản (không cần tệp tĩnh).
- **`robots.txt`:** Production cho phép, loại `/quan-ly-ve`, `/umbraco`, trang xác nhận đơn và có dòng `Sitemap:`. Môi trường
  khác giữ nguyên chặn hoàn toàn (`DeploymentPolicy.PreventIndexing` và `X-Robots-Tag` đã có, **không đổi**).
- **JSON-LD** (một khối `application/ld+json` mỗi loại, escape đúng, sinh từ mã không nối chuỗi tay):
  `Organization` (trang chủ), `BreadcrumbList` (mọi trang con), `Article` (bài tin: ngày xuất bản/cập nhật, ảnh, tác giả
  là tổ chức), `Event` (trang sự kiện: `startDate`/`endDate` kèm múi giờ +07:00, `eventStatus`, `location`, `image`,
  `offers` **chỉ khi** sự kiện đang bán vé với giá thật: có `price`, `priceCurrency` VND, `availability`, `url`, `validFrom`).
  Không phát JSON-LD cho dữ liệu chưa xác nhận (ví dụ địa chỉ chờ DL-04 chỉ có tên tòa nhà và tầng).
- **Kiểm tra:** unit test cho hàm dựng (Core hoặc Web) và test tích hợp trên trang chạy thật bằng script; xác thực cú
  pháp JSON-LD bằng bộ phân tích JSON và đối chiếu tay các trường bắt buộc (không dùng công cụ ngoài mạng với dữ liệu
  khách).

## 6. Chuyển URL cũ (P09-T05)

- Bảng nằm ở [chuyen-url-va-du-lieu-cho.md](../../phase-0/chuyen-url-va-du-lieu-cho.md) (18 dòng 301 + `/login` 410).
  Triển khai thành **hàm thuần** `LegacyRedirects.Resolve(path)` ở `Core` (không đọc đồng hồ, không Umbraco; bảng dữ liệu là
  hằng trong mã, sinh/ đối chiếu từ tài liệu bằng test) và một middleware ở `Web` chạy trước Umbraco.
- Quy tắc so khớp: không phân biệt hoa/thường; bỏ dấu `/` cuối; bỏ chuỗi truy vấn khi chuyển (đã ghi ở tài liệu Phase 0);
  chỉ khớp đường dẫn cũ, không đụng `/vi`, `/en`, `/umbraco`, `/quan-ly-ve`, `/media`. 301 giữ nguyên phương thức GET/HEAD;
  `/login` trả 410 với trang ngắn có liên kết về Trang chủ (HTML đơn giản, `noindex`).
- Slug không gian (`/vi/spaces/bar`, `/vi/spaces/vip-rooms`) phải **tồn tại và xuất bản** ở bộ demo; nếu danh sách không gian
  chốt khác (DL-10) thì sửa bảng và test cùng lúc. Nếu đích của 301 là 404 thì test thất bại.
- Phần "bảng do biên tập viên quản lý" (`redirectRecord`, thư mục Chuyển hướng) **không dùng ở Phase này** (người thực hiện
  chọn): chỉ ghi nhận là có sẵn kiểu nội dung; dùng khi cần thêm 301 sau phát hành. Ghi quyết định vào nhật ký.
- **Kiểm tra từng URL:** script `scripts/check-redirects.mjs` đọc `url-cu.txt` + bảng, gọi website đang chạy, so sánh mã và
  `Location`, in bảng đạt/không đạt; chạy được cả với tham số truy vấn và hoa/thường.

## 7. Dọn dữ liệu phát triển (P09-T06) và kiểm tra trước phát hành

Chỉ làm **công cụ**, không chạy thật trong phase này (chạy thật khi công ty giao nội dung thật và người dùng đồng ý):

- `scripts/clean-dev-data.mjs`, mặc định `--preview`: liệt kê (số lượng và khóa, không in dữ liệu khách) những gì sẽ xóa:
  node theo manifest demo và cây "MẪU"/"SAMPLE", thư mục Media `Demo`, đơn và hạng vé thử, tư vấn thử, tài khoản
  Backoffice thử đã ghi nhận ở Phase 7 và 8. `--execute` chỉ chạy khi người dùng đồng ý trong chat ngay trước; ghi bản sao
  lưu hoặc cách khôi phục trước khi xóa; xóa theo khóa xác định, không theo mẫu tên mơ hồ; không bao giờ chạy trên
  Staging/Production (chặn theo `EnvironmentName` và địa chỉ).
- `scripts/check-release-content.mjs`: với website (hoặc database) đích, **thất bại** nếu còn bất kỳ node/ảnh thuộc manifest
  demo, chữ "MẪU"/"SAMPLE"/"Demo — chưa xác nhận", trường dữ liệu chờ chưa điền, hoặc ảnh chưa có văn bản thay thế; in danh
  sách. Đây là bằng chứng cho tiêu chí "không còn nội dung mẫu hoặc dữ liệu chưa xác nhận" (hiện **dự kiến không đạt** ở
  development vì còn demo; đạt khi nội dung thật vào).
- Cả hai công cụ có test (`node --test`) trên dữ liệu giả, không cần database thật.

## 8. Ràng buộc chung

- Nhánh `phase-9`, tách từ `phase-8`. Không sửa redriverco, không dùng chung database. Thay đổi mã đi kèm test; kiểm tra
  tương ứng trước mỗi commit (`dotnet test`, `npm run check`, `node --test scripts/...`).
- Không in/ghi bí mật, dữ liệu khách, token, SMTP vào repo, log, nhật ký, bằng chứng.
- Ghi vào database dev, tải ảnh, xóa dữ liệu: xem trước, báo kết quả, người dùng đồng ý ngay trước khi chạy thật.
- Format theo mục 4.11; `node scripts/check-tracking.mjs` sau mỗi lần cập nhật theo dõi.
- Ảnh cũ chỉ ở development; không đưa vào Git; không dùng làm ảnh chia sẻ mặc định ở môi trường khác.

## 9. Tiêu chí xong Phase 9 (đối chiếu kế hoạch)

| Tiêu chí kế hoạch                                    | Dự kiến                                                                                             |
| ---------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| Mọi URL cũ có kết quả đúng bảng                      | **Đạt** — `check-redirects.mjs` và test đơn vị                                                      |
| SEO: metadata, sitemap, robots, ảnh chia sẻ, JSON-LD | **Đạt kỹ thuật** — kiểm tra trên trang chạy thật                                                    |
| Không còn nội dung mẫu hoặc dữ liệu chưa xác nhận    | **Chưa đạt** — còn bộ demo và dữ liệu chờ công ty; có công cụ kiểm tra và dọn, ghi rõ trong báo cáo |
| Nội dung, Media, chính sách                          | Hoàn thành kỹ thuật — chờ nội dung/duyệt                                                            |

## 10. Để người thực hiện quyết (đã ghi là lựa chọn)

Công cụ nén ảnh; cách tạo hạng vé demo; số lượng chính xác mỗi loại nội dung; văn phong nháp chính sách; cấu trúc manifest;
tên khóa cấu hình tên miền gốc. Mọi chọn lựa ghi vào nhật ký.
