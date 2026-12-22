# Kiểm tra hiệu năng — Phase 10 (P10-T03)

**Ngày đo:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Công cụ:** `scripts/run-lighthouse.mjs` (Lighthouse 13, cấu hình **mobile mặc định**, mô phỏng
mạng 4G chậm và CPU chậm 4 lần), 3 lần mỗi trang, lấy **trung vị**. **Máy:** Intel Core i5-10600 (12 luồng), 16 GB RAM, Windows 11
(10.0.26200). **Trình duyệt:** HeadlessChrome 159.0.0.0. **Website:** bản Release, Development, `http://localhost:5180`, LocalDB, bộ demo.
Báo cáo JSON gốc ở `artifacts/phase-10/lighthouse/{truoc,sau1,sau2,sau3}` (ngoài Git). Cách chạy lại: [chay-kiem-thu.md](../van-hanh/chay-kiem-thu.md).

## Ngưỡng và phương pháp

| Chỉ số      | Ngưỡng       | Cách đo                                                                                                                     |
| ----------- | ------------ | --------------------------------------------------------------------------------------------------------------------------- |
| Performance | ≥ 90         | Lighthouse, trung vị 3 lần                                                                                                  |
| LCP         | ≤ 2500 ms    | Lighthouse, trung vị 3 lần                                                                                                  |
| CLS         | ≤ 0,1        | Lighthouse, trung vị 3 lần                                                                                                  |
| TBT         | Chỉ ghi nhận | Đại diện cho INP khi chạy Lighthouse (Lighthouse không đo INP trực tiếp)                                                    |
| INP         | ≤ 200 ms     | Playwright `PerformanceObserver` kiểu `event` trên các tương tác chính, viewport 390×844 cảm ứng (`tests/e2e/inp.spec.mjs`) |

Trang đo (12): Trang chủ `/vi/` và `/en/`, danh sách sự kiện, chi tiết sự kiện `new-year-gala` (cũng là bước đặt chỗ) ở `/vi` và `/en`, tin tức
(danh sách và bài), thư viện ảnh (danh sách và album), Không gian & Dịch vụ (danh sách và chi tiết), Liên hệ. Công cụ từ chối chạy với
địa chỉ không phải localhost (`assertLocalTarget`).

## Kết quả trước và sau

Mỗi ô là Performance / LCP (ms); cột cuối thêm CLS và TBT (ms).

| Trang                            | Trước (Perf / LCP ms) | Lô 1       | Lô 2       | Cuối (Perf / LCP ms / CLS / TBT ms) | Kết quả |
| -------------------------------- | --------------------- | ---------- | ---------- | ----------------------------------- | ------- |
| `/vi/`                           | 88 / 3677             | 99 / 1954  | 99 / 1953  | 99 / 1804 / 0 / 112                 | Đạt     |
| `/en/`                           | 89 / 3677             | 99 / 1953  | 99 / 1953  | 99 / 1803 / 0 / 80                  | Đạt     |
| `/vi/events/`                    | 84 / 4577             | 98 / 2403  | 97 / 2477  | 98 / 2253 / 0.0003 / 23             | Đạt     |
| `/vi/events/new-year-gala/`      | 86 / 4127             | 97 / 2402  | 97 / 2402  | 98 / 2102 / 0 / 102                 | Đạt     |
| `/vi/news/`                      | 86 / 4202             | 99 / 1953  | 99 / 1954  | 100 / 1803 / 0 / 28                 | Đạt     |
| `/vi/news/autumn-concert-recap/` | 94 / 3002             | 97 / 2552  | 100 / 1803 | 100 / 1727 / 0.0012 / 37            | Đạt     |
| `/vi/gallery/`                   | 89 / 3752             | 100 / 1878 | 99 / 1952  | 99 / 1802 / 0.0001 / 25             | Đạt     |
| `/vi/gallery/autumn-concert/`    | 85 / 4203             | 99 / 2028  | 99 / 2027  | 99 / 1803 / 0 / 10                  | Đạt     |
| `/vi/spaces/`                    | 85 / 4277             | 99 / 1953  | 99 / 2029  | 99 / 1877 / 0 / 25                  | Đạt     |
| `/vi/spaces/grand-hall/`         | 79 / 5552             | 95 / 2853  | 96 / 2627  | 97 / 2402 / 0.0001 / 66             | Đạt     |
| `/vi/contact/`                   | 99 / 1651             | 100 / 1170 | 100 / 1169 | 100 / 1201 / 0.0003 / 32            | Đạt     |
| `/en/events/new-year-gala/`      | 86 / 4127             | 97 / 2402  | 97 / 2477  | 99 / 2102 / 0 / 76                  | Đạt     |

**Trước:** 1/12 trang đạt (chỉ `/vi/contact/`, trang không có ảnh lớn). **Cuối:** **12/12 trang đạt**, Performance 97–100, LCP 1,2–2,4 giây,
CLS ≤ 0,0012, TBT ≤ 112 ms.

### INP (Playwright, viewport điện thoại)

| Tương tác                                          | INP (ms) | Ngưỡng | Kết quả |
| -------------------------------------------------- | -------: | -----: | ------- |
| Mở menu di động                                    |  32 – 40 |    200 | Đạt     |
| Mở ảnh trong lightbox                              |       24 |    200 | Đạt     |
| Chọn số lượng hạng vé (bấm ô, hai lần mũi tên lên) | 96 – 104 |    200 | Đạt     |

Không đo INP của nút chuyển ngôn ngữ: đó là liên kết thường, bấm là trình duyệt chuyển sang trang khác (không có JavaScript xử lý nên
không còn trang cũ để đọc số đo). Chi phí thực của nó là tải trang đích, đã nằm trong số đo Lighthouse (`/en/`, `/en/events/new-year-gala/`).

## Nguyên nhân và các thay đổi (đo trước/sau từng lô)

Trang không có ảnh lớn đạt 99 điểm ngay từ đầu, nên nguyên nhân nằm ở lượng byte tải về trên đường tới LCP chứ không phải ở mã script
(TBT chỉ 10–112 ms). Số liệu từ báo cáo: CSS chặn hiển thị 90 KB không nén (chậm 600–900 ms), font TTF 172 KB + 94 KB không nén, ảnh hero
1600 px (113–291 KB) gửi cho màn hình 412 px, logo PNG 1336 px chỉ hiển thị ở 185 px, không có Cache-Control.

| Lô  | Thay đổi                                                                                                                                                                                                                                      | Số đo sau (xem bảng, cột)                      | Test                                                               |
| --- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------- | ------------------------------------------------------------------ |
| 1   | Nén Brotli/gzip cho CSS, JS, font TTF, SVG; `Cache-Control` cho `/assets` (1 năm cho URL có `?v=`, 30 ngày font, 1 ngày còn lại); `srcset` 480/768/1200/1600 cho ảnh hero trang chủ và banner trang con; logo WebP 400 px (9,8 KB thay 18 KB) | Lô 1: 10/12 đạt; LCP trang chủ 3677 → 1954 ms  | `ResponsiveImagesTests` (6 ca), `StaticCacheTests` (13 ca)         |
| 2   | `srcset` cho hình thu nhỏ của lưới ảnh (lightbox vẫn mở ảnh 1600 px) và ảnh bìa bài tin                                                                                                                                                       | Lô 2: 11/12 đạt; bài tin 2552 → 1803 ms        | Dùng lại `ResponsiveImages`                                        |
| 3   | Chất lượng JPEG khi cắt ảnh 75 (mặc định ImageSharp) → 70 (`ImageView.Quality`): ảnh hero Hội trường lớn 768 px từ 89 KB xuống 70 KB, 1600 px từ 291 KB xuống 228 KB                                                                          | Lô 3: 12/12 đạt; Hội trường lớn 2627 → 2402 ms | Đo kích thước tải về; xem ảnh trên điện thoại, không thấy suy giảm |

Đã kiểm tra: header nén (`Content-Encoding: br`) và `Cache-Control` bằng `curl`; `srcset` giữ nguyên vùng cắt (`rxy`) và chữ ký URL; ảnh hero và logo hiển thị đúng ở 375 px.

## Khác biệt giữa development và production (không suy ra số production từ bảng này)

- Lighthouse mô phỏng mạng 4G chậm và CPU chậm trên máy phát triển, một lần tải lạnh; không CDN, HTTP/1.1 qua Kestrel, LocalDB, **ảnh demo** (ảnh thật của công ty có thể nặng hơn).
- HTML không nén ở ứng dụng (cố ý, tránh BREACH khi trang có mã chống giả mạo); production nên bật nén động ở IIS.
- `Cache-Control` chỉ có ở `/assets`; ảnh trong `/media` do ImageSharp quản lý (URL đã ký, có `?v=`).
- Số đo ở staging/production (HTTPS, HTTP/2, CDN nếu có) **chuyển sang Phase 11** (đo lại sau khi có máy chủ thật và ảnh thật).

## Tồn đọng

| Mức                    | Việc                                                                                                                                           |
| ---------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| Chờ công ty            | Đo lại với ảnh thật (dung lượng, tỉ lệ cắt, ảnh LCP); nếu ảnh thật nặng, xem lại bước `srcset` và chất lượng 70                                |
| Phải sửa trước công bố | Bật nén động và cache ở IIS khi triển khai (Phase 11); đo lại trên staging                                                                     |
| Nên sửa                | Font TTF (85 KB sau nén Brotli) nên đổi sang WOFF2 (có thể nhỏ hơn, chưa đo); CSS 25 KB vẫn chặn hiển thị (tách CSS tới hạn nếu cần giảm thêm) |
