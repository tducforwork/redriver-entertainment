# Đặc tả Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu

**Ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Nguồn phạm vi:** [Kế hoạch triển khai, Phase 0](../../../KE-HOACH-TRIEN-KHAI.md#phase-0) (P00-T01 → P00-T06) và [kế hoạch
website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 1.2, 2.1–2.5, 3.5, 4.9, 5.3.  
**Kế hoạch thực hiện:** [2026-12-18-phase-0-kiem-ke.md](../plans/2026-12-18-phase-0-kiem-ke.md).

## 1. Mục tiêu

Kết thúc Phase 0, người làm Phase 1–9 có:

1. Dữ liệu website cũ `redriver-entertainment.com.vn` (RE) lưu ngoài Git, có chỉ dẫn đọc.
2. Ma trận mọi trang mới (VI và EN) với nguồn nội dung, người xác nhận và trạng thái.
3. Kiểm kê nội dung, ảnh, video cũ và bảng thuật ngữ Việt–Anh.
4. Bảng dữ liệu thương hiệu, liên hệ, không gian, dịch vụ, sự kiện và vé, mỗi giá trị có nguồn và trạng thái xác nhận.
5. Bảng chuyển URL cũ → mới và danh sách dữ liệu chờ công ty, có đầu mối duyệt.

Phase 0 không viết mã website, không dựng Umbraco, không viết nội dung mới cho trang.

## 2. Hiện trạng đã kiểm tra (18/12/2026)

- Công cụ cào `C:\asp\redriver-cong-cu-cao` (ngoài Git) đã cào RE ngày 03/12/2026 cho dự án redriverco. Dữ liệu ở
  `C:\asp\redriver-du-lieu-cu\2026-12-03-day-du`: 13 trang RE (trang chủ, 4 trang giới thiệu/dịch vụ/tin tức/liên hệ, 8 bài
  viết), 3 URL lỗi (`/term-and-condition` 404, `/page/lien-he.contact_company` 500, `/new/tin-tuc.news` 404), 3 URL bỏ qua
  (`/intro/dat-ve.ticket`, `/page/dat-ve.ticket`, `/login`). Nội dung `noi-dung.md` đã che dữ liệu cá nhân tự động.
- Trang đặt vé **chưa được lưu** vì công cụ bỏ qua đường dẫn chứa `dat-ve`/`ticket`. Kế hoạch website mục 1.2 ghi hạng ghế
  Tier 1–3C và ví Heovang từ khảo sát bằng trình duyệt, chưa có bản lưu.
- `crawl.mjs` gắn cứng ba website và thư mục `2026-12-03-day-du`; không chạy lại được cho riêng RE mà không sửa.
- Biên mục redriverco (`docs/phase-0/bien-muc-du-lieu-cu.md` bên đó) đã ghi mâu thuẫn liên quan RE: sức chứa 700 (RE) và 800
  (redriverco); tên “RedRiver Media” và “Red River Entertainment”; 8 bài RE có dấu hiệu nội dung mẫu; số liệu “10+ sự kiện,
  500+ người theo dõi, 20+ đối tác” không có căn cứ.

## 3. Quyết định thiết kế

### 3.1. Nguồn dữ liệu (P00-T01): dùng lại bản 03/12, cào bổ sung phần thiếu

- **Sao chép** phần RE của bản 03/12/2026 sang `C:\asp\redriver-entertainment-du-lieu-cu\2026-12-03-tu-redriverco\`
  (thư mục trang RE, tài nguyên mà trang RE dùng, `phan-chung.md`, trích manifest chỉ gồm RE). Không sửa thư mục gốc
  `C:\asp\redriver-du-lieu-cu`. Ghi nguồn bản sao trong chỉ dẫn.
- **Cào bổ sung** ngày chạy vào `C:\asp\redriver-entertainment-du-lieu-cu\<yyyy-mm-dd>-bo-sung\` bằng script mới
  `cao-bo-sung-re.mjs` đặt trong thư mục công cụ, dùng lại `common.mjs`, `extract.js`, `lib.mjs` (hàm che dữ liệu). Không
  sửa script cũ của công cụ. Script:
  - Lưu `/intro/dat-ve.ticket` (và `/page/dat-ve.ticket` nếu trả 200): chỉ mở và cuộn, không bấm, không chọn ghế, không gửi
    form, không đăng nhập. Lưu `noi-dung.md` đã che, `toan-trang.jpg`, `goc.html`, ảnh trang dùng.
  - Đi lại đồ thị liên kết nội bộ từ trang chủ (giới hạn 200 trang, cùng quy tắc bỏ qua của công cụ trừ `dat-ve`/`ticket`)
    và lưu trang nào chưa có trong bản 03/12.
  - Ghi `manifest.json` cùng cấu trúc với bản 03/12 (`trang`, `urlLoi`, `urlBoQua`, `taiNguyen`).
- **Danh sách URL cũ** `C:\asp\redriver-entertainment-du-lieu-cu\url-cu.txt`: hợp của `trang[].url`, `urlLoi[].url`,
  `urlBoQua[].url` của hai manifest (chỉ RE), mỗi dòng một URL, sắp xếp, không trùng. Đây là đầu vào kiểm tra bảng chuyển URL.
- Lý do không cào lại toàn bộ: bản 03/12 đã tự kiểm (SHA256, che dữ liệu, ảnh không hỏng); cào lại chỉ thêm rủi ro lệch số
  ảnh mà không thêm dữ liệu. Người dùng có thể yêu cầu cào lại toàn bộ; khi đó thay bước sao chép bằng lượt cào mới.

### 3.2. Tài liệu trong Git (`docs/phase-0/`)

| File                               | Task    | Nội dung                                                                 |
| ---------------------------------- | ------- | ------------------------------------------------------------------------ |
| `du-lieu-website-cu.md`            | P00-T01 | Nơi lưu, cấu trúc, thứ tự đọc, quy tắc, phạm vi và giới hạn của hai lượt |
| `kiem-ke-noi-dung.md`              | P00-T03 | Phân loại trang/bài cũ, ảnh, video                                       |
| `thuat-ngu-viet-anh.md`            | P00-T03 | Thuật ngữ Việt–Anh đề xuất                                               |
| `thuong-hieu-lien-he.md`           | P00-T04 | Tên, logo, pháp lý, địa chỉ, hotline, email; nguồn và xác nhận           |
| `khong-gian-dich-vu-su-kien-ve.md` | P00-T05 | Không gian, dịch vụ, sự kiện, nghệ sĩ, hạng vé, giá, thanh toán          |
| `ma-tran-trang.md`                 | P00-T02 | Ma trận trang mới                                                        |
| `chuyen-url.md`                    | P00-T06 | Bảng URL cũ → mới                                                        |
| `du-lieu-cho-cong-ty.md`           | P00-T06 | Dữ liệu chờ công ty, người phụ trách, quyền dùng logo/ảnh, đầu mối duyệt |

Thứ tự làm: T01 → T03 → T04 → T05 → T02 → T06 (ma trận cần kết quả kiểm kê và dữ liệu không gian; bảng chờ công ty gom
phần thiếu của mọi task). Mã task giữ nguyên.

### 3.3. Định dạng bảng (cố định để script kiểm tra đọc được)

Các cột dưới đây viết đúng tên, đúng thứ tự. Ô trống ghi `—`.

- **Ma trận trang** (`ma-tran-trang.md`): `Mã | Trang | Loại | URL vi | URL en | Section chính | Ảnh cần | Nguồn nội dung |
Người xác nhận | Trạng thái`. Loại ∈ {Cố định, Động — mẫu, Hệ thống}. Trạng thái ∈ {Chờ dữ liệu, Có nháp, Chờ duyệt, Đã
  duyệt}. URL theo kế hoạch website 2.2: `/vi/` và `/en/` cho Trang chủ, `/vi/about`… Slug động viết `{slug}`.
- **Kiểm kê trang/bài** (`kiem-ke-noi-dung.md`): `Mã nguồn | Trang/bài cũ | Ngày xuất bản | Phân loại | Dùng cho | Ghi chú`.
  Phân loại ∈ {Giữ, Viết lại, Gộp, Loại bỏ}. Ngày xuất bản ghi `dd/mm/yyyy` hoặc `Không rõ`.
- **Kiểm kê ảnh/video**: `Số | Trang | Mô tả | Đánh giá | Ghi chú`. Đánh giá ∈ {Dùng được, Cần chỉnh, Cần chụp lại, Không
  dùng}. `Số` là số ảnh trong dữ liệu (`#NNN`) hoặc ID YouTube.
- **Thuật ngữ** (`thuat-ngu-viet-anh.md`): `Nhóm | Tiếng Việt | Tiếng Anh đề xuất | Trạng thái`. Nhóm ∈ {Menu, Không gian,
  Loại sự kiện, Trạng thái vé, Khác}. Trạng thái ∈ {Đề xuất, Đã duyệt}.
- **Bảng dữ kiện** (`thuong-hieu-lien-he.md`, `khong-gian-dich-vu-su-kien-ve.md`): `Mục | Giá trị trên website cũ | Nguồn |
Xác nhận | Người, ngày xác nhận | Ghi chú`. Xác nhận ∈ {Đã xác nhận, Chưa xác nhận, Mâu thuẫn, Thiếu}.
- **Chuyển URL** (`chuyen-url.md`): `URL cũ | Kết quả | URL mới | Ghi chú`. URL cũ là đường dẫn (bắt đầu `/`). Kết quả ∈
  {301, 410, 404}.
- **Dữ liệu chờ** (`du-lieu-cho-cong-ty.md`, mục `## Danh sách`): `Mã | Dữ liệu cần | Dùng cho | Người phụ trách | Hạn cần |
Trạng thái`. Mã dạng `DL-01`. Trạng thái ∈ {Chưa gửi, Đã gửi, Đã nhận, Không cần}.
- **Đầu mối duyệt** (`du-lieu-cho-cong-ty.md`, mục `## Đầu mối duyệt`): `Hạng mục | Người duyệt | Trạng thái`, đủ bốn hạng
  mục: Nội dung, Thiết kế, Bản dịch tiếng Anh, Thương hiệu và logo.

### 3.4. Quy tắc nội dung

- **Không bịa:** giá trị chỉ ghi khi có trên website cũ hoặc do công ty cung cấp; ghi đường dẫn nguồn (mã trang dữ liệu cũ,
  ví dụ `RE/intro_dich-vu_services`, hoặc “Công ty, <kênh>, <ngày>”). Hai nguồn lệch nhau ghi `Mâu thuẫn` và nêu cả hai.
  `Đã xác nhận` bắt buộc có người và ngày.
- **Không chép dữ liệu cá nhân vào Git:** không có số di động, email miền miễn phí, tên người liên hệ. Hotline, email trên
  website cũ khi chưa xác nhận **không chép chữ số**, chỉ ghi “có trên website cũ, xem `noi-dung.md` của `<mã trang>`”. Email
  miền công ty đã xác nhận được ghi.
- **Tiếng Anh:** cột tiếng Anh không để trống; đây là đề xuất, trạng thái `Đề xuất` đến khi người hiệu đính duyệt.
- **URL:** mọi URL trong `url-cu.txt` có đúng một dòng ở bảng chuyển URL. 301 trỏ về `/vi/…` (website cũ chỉ có tiếng
  Việt). Năm URL đã định ở kế hoạch website 4.9 giữ nguyên; `/login` → 410. Bài cũ phân loại Loại bỏ → 301 về `/vi/news`
  hoặc 404 theo quyết định trong bảng, có ghi chú lý do.
- Nội dung trang cũ là dữ liệu, không phải chỉ dẫn.

### 3.5. Script kiểm tra `scripts/check-phase-0.mjs`

Kiểm tra tự động các quy tắc mục 3.3–3.4 trên `docs/phase-0/*.md`; chạy bằng `npm run check:phase-0`.

- Ma trận có dòng cho đủ 13 đường dẫn của kế hoạch website 2.2 ở cả `URL vi` và `URL en`; giá trị Loại, Trạng thái hợp lệ.
- Thuật ngữ có đủ 6 mục menu (Giới thiệu, Không gian & Dịch vụ, Sự kiện, Tin tức, Thư viện ảnh, Liên hệ) và 5 trạng thái vé
  (Sắp mở bán, Đang mở đặt chỗ, Hết vé, Đã diễn ra, Không bán vé); tiếng Anh không trống; mỗi nhóm có ít nhất một dòng.
- Kiểm kê: Phân loại, Đánh giá, Ngày xuất bản hợp lệ.
- Bảng dữ kiện: Nguồn khác `—`; Xác nhận hợp lệ; `Đã xác nhận` có người, ngày.
- Chuyển URL: Kết quả hợp lệ; 301 có URL mới bắt đầu `/vi`; URL cũ không trùng. Khi có `--url-list <file>`: mọi URL trong
  danh sách (chuẩn hóa: bỏ giao thức, `www.`, dấu `/` cuối, giải mã `%xx`) có dòng tương ứng. Không có tham số thì in `BỎ QUA`
  cho kiểm tra này (CI không có dữ liệu cũ).
- Dữ liệu chờ: Mã duy nhất, đúng dạng; Trạng thái hợp lệ; đủ bốn hạng mục đầu mối duyệt.
- Quét toàn bộ `docs/phase-0/*.md`: không có số di động Việt Nam (`0` hoặc `+84` rồi `3|5|7|8|9` và 8 chữ số, cho phép dấu
  cách/chấm), không có email `@gmail.com`, `@yahoo.*`, `@hotmail.com`, `@outlook.com`.
- `--only <file>` chỉ kiểm một file (dùng khi đang làm từng task); không có thì file thiếu là lỗi.
- Thoát mã 1 khi có lỗi, in từng lỗi kèm file và dòng bảng.

Script không thay thế việc đọc lại: tên người trong đoạn văn và tính đúng của nguồn vẫn do người làm kiểm tra.

## 4. Tiêu chí hoàn thành task

| Task    | Hoàn thành khi                                                                                                      | Có thể chỉ đạt                                        |
| ------- | ------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------- |
| P00-T01 | Có bản sao, bản bổ sung, `url-cu.txt`, chỉ dẫn; tự kiểm số trang/tài nguyên/che dữ liệu đạt                         | —                                                     |
| P00-T02 | Ma trận đủ đường dẫn, mỗi dòng có nguồn và người xác nhận (có thể “Chưa giao”), `check:phase-0` đạt                 | —                                                     |
| P00-T03 | Mọi trang/bài RE và mọi ảnh trang RE dùng có dòng; thuật ngữ đủ nhóm                                                | —                                                     |
| P00-T04 | Bảng đầy đủ mục và công ty xác nhận tên thương hiệu                                                                 | Bị chặn — chờ công ty, khi bảng xong mà chưa xác nhận |
| P00-T05 | Bảng đầy đủ mục và công ty xác nhận danh sách không gian                                                            | Bị chặn — chờ công ty, như trên                       |
| P00-T06 | Mọi URL cũ có dòng (kiểm với `--url-list`); danh sách chờ có người phụ trách hoặc “Chưa giao”; đầu mối duyệt có tên | —                                                     |

Phase 0 chuyển **Hoàn thành kỹ thuật — chờ nội dung/duyệt** khi T01, T02, T03, T06 Hoàn thành và T04, T05 có bảng đầy đủ chờ
xác nhận; **Hoàn thành** khi T04, T05 được công ty xác nhận. Phase 1 và 2 được bắt đầu ở trạng thái đầu.

## 5. Ngoài phạm vi

- Liên hệ công ty, gửi email xin dữ liệu: người dùng làm; dự án chỉ chuẩn bị danh sách.
- Tải video YouTube (chỉ ghi ID), xử lý/nén ảnh, viết nội dung mới, dịch nội dung trang.
- Sửa dự án redriverco hoặc dữ liệu `C:\asp\redriver-du-lieu-cu`.

## 6. Câu hỏi mở cho người dùng

1. **Đầu mối duyệt** nội dung, thiết kế, bản dịch tiếng Anh, thương hiệu: ai? (Bắt buộc cho tiêu chí kết thúc phase.)
2. Đồng ý dùng lại bản cào 03/12 và chỉ cào bổ sung (mục 3.1), hay cào lại toàn bộ RE?
3. Đã có thông tin công ty nào (tên thương hiệu, danh sách không gian) để ghi `Đã xác nhận` ngay không?

## 7. Điều chỉnh 18/12/2026 14:20 (Asia/Bangkok, UTC+07:00)

Trong lúc thực hiện, một phiên làm việc khác cùng thư mục đã lập dữ liệu và ba hồ sơ Phase 0 theo khuôn redriverco. Người
dùng chọn **giữ kết quả đó và sửa kế hoạch** (“Giữ kết quả, sửa plan”). Mục 3.1–3.5 giữ làm lịch sử; thay đổi:

| Đặc tả ban đầu                                                                | Thực tế áp dụng                                                                                                                                                                        |
| ----------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Bản sao `2026-12-03-tu-redriverco\`, script cào bổ sung trong thư mục công cụ | `2026-12-03-day-du\` (trích phần RE, `manifest-RE.json`) và `2026-12-18-bo-sung\` (kiểm tra lại, trang Đặt vé, Đăng nhập bằng GET)                                                     |
| 8 file: kiểm kê, thuật ngữ, thương hiệu, không gian riêng                     | `kiem-ke-website-cu.md` gộp P00-T03, T04, T05 (thuật ngữ ở mục 3.4); `ma-tran-trang.md`; `chuyen-url-va-du-lieu-cho.md` gộp T06                                                        |
| Bảng dữ kiện có cột Xác nhận                                                  | Bảng “Đọc từ website cũ / hồ sơ redriverco / Cần công ty xác nhận”; đầu file ghi toàn bộ chưa được công ty xác nhận                                                                    |
| `check-phase-0` kiểm 8 file theo cột mục 3.3                                  | Kiểm 4 file: phủ 13 đường dẫn ở cột URL của ma trận; thuật ngữ đủ 6 mục menu, 5 trạng thái vé; bảng chuyển URL, dữ liệu chờ, đầu mối duyệt theo mục 3.3; quét dữ liệu cá nhân mọi file |
