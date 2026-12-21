# Kiểm tra chuyển URL cũ (P09-T05)

**Ngày:** 21/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** development, `http://localhost:5180`, bản Release.
**Lệnh:** `node scripts/check-redirects.mjs http://localhost:5180 --url-list <url-cu.txt>`.
**Kết quả:** 19 dòng bảng × 3 cách thử = 57 lượt, 0 không đạt. Đích của mọi dòng 301 trả 200. `/login` trả 410 kèm
`X-Robots-Tag: noindex`. Đích `/vi/spaces/bar` và `/vi/spaces/vip-rooms` hiện là trang MẪU; nội dung thật hoặc demo thay ở
P09-T01, slug giữ nguyên.

Ba cách thử: nguyên văn; hoa/thường kèm dấu `/` cuối; kèm chuỗi truy vấn (`?utm_source=cu`, bị bỏ khi chuyển).
Gốc `/` đổi từ 302 sang 301 theo bảng Phase 0.

| URL cũ                                                                           | Cách thử               | Mong đợi                   | Kết quả |
| -------------------------------------------------------------------------------- | ---------------------- | -------------------------- | ------- |
| `/`                                                                              | nguyên văn             | 301 → /vi/                 | Đạt     |
| `/`                                                                              | hoa/thường, dấu / cuối | 301 → /vi/                 | Đạt     |
| `/`                                                                              | kèm chuỗi truy vấn     | 301 → /vi/                 | Đạt     |
| `/intro/gioi-thieu.introduce`                                                    | nguyên văn             | 301 → /vi/about            | Đạt     |
| `/intro/gioi-thieu.introduce`                                                    | hoa/thường, dấu / cuối | 301 → /vi/about            | Đạt     |
| `/intro/gioi-thieu.introduce`                                                    | kèm chuỗi truy vấn     | 301 → /vi/about            | Đạt     |
| `/intro/dich-vu.services`                                                        | nguyên văn             | 301 → /vi/spaces           | Đạt     |
| `/intro/dich-vu.services`                                                        | hoa/thường, dấu / cuối | 301 → /vi/spaces           | Đạt     |
| `/intro/dich-vu.services`                                                        | kèm chuỗi truy vấn     | 301 → /vi/spaces           | Đạt     |
| `/intro/tin-tuc.news`                                                            | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/intro/tin-tuc.news`                                                            | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/intro/tin-tuc.news`                                                            | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/intro/dat-ve.ticket`                                                           | nguyên văn             | 301 → /vi/events           | Đạt     |
| `/intro/dat-ve.ticket`                                                           | hoa/thường, dấu / cuối | 301 → /vi/events           | Đạt     |
| `/intro/dat-ve.ticket`                                                           | kèm chuỗi truy vấn     | 301 → /vi/events           | Đạt     |
| `/intro/lien-he.contact_company`                                                 | nguyên văn             | 301 → /vi/contact          | Đạt     |
| `/intro/lien-he.contact_company`                                                 | hoa/thường, dấu / cuối | 301 → /vi/contact          | Đạt     |
| `/intro/lien-he.contact_company`                                                 | kèm chuỗi truy vấn     | 301 → /vi/contact          | Đạt     |
| `/login`                                                                         | nguyên văn             | 410                        | Đạt     |
| `/login`                                                                         | hoa/thường, dấu / cuối | 410                        | Đạt     |
| `/login`                                                                         | kèm chuỗi truy vấn     | 410                        | Đạt     |
| `/page/lien-he.contact_company`                                                  | nguyên văn             | 301 → /vi/contact          | Đạt     |
| `/page/lien-he.contact_company`                                                  | hoa/thường, dấu / cuối | 301 → /vi/contact          | Đạt     |
| `/page/lien-he.contact_company`                                                  | kèm chuỗi truy vấn     | 301 → /vi/contact          | Đạt     |
| `/page/dat-ve.ticket`                                                            | nguyên văn             | 301 → /vi/events           | Đạt     |
| `/page/dat-ve.ticket`                                                            | hoa/thường, dấu / cuối | 301 → /vi/events           | Đạt     |
| `/page/dat-ve.ticket`                                                            | kèm chuỗi truy vấn     | 301 → /vi/events           | Đạt     |
| `/term-and-condition`                                                            | nguyên văn             | 301 → /vi/terms            | Đạt     |
| `/term-and-condition`                                                            | hoa/thường, dấu / cuối | 301 → /vi/terms            | Đạt     |
| `/term-and-condition`                                                            | kèm chuỗi truy vấn     | 301 → /vi/terms            | Đạt     |
| `/new/tin-tuc.news`                                                              | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/new/tin-tuc.news`                                                              | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/new/tin-tuc.news`                                                              | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien`                | nguyên văn             | 301 → /vi/spaces/bar       | Đạt     |
| `/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien`                | hoa/thường, dấu / cuối | 301 → /vi/spaces/bar       | Đạt     |
| `/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien`                | kèm chuỗi truy vấn     | 301 → /vi/spaces/bar       | Đạt     |
| `/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-`            | nguyên văn             | 301 → /vi/spaces/vip-rooms | Đạt     |
| `/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-`            | hoa/thường, dấu / cuối | 301 → /vi/spaces/vip-rooms | Đạt     |
| `/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-`            | kèm chuỗi truy vấn     | 301 → /vi/spaces/vip-rooms | Đạt     |
| `/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung`           | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung`           | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung`           | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho`            | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho`            | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho`            | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho`                | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho`                | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho`                | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien`                         | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien`                         | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien`                         | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao` | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao` | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao` | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
| `/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-`            | nguyên văn             | 301 → /vi/news             | Đạt     |
| `/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-`            | hoa/thường, dấu / cuối | 301 → /vi/news             | Đạt     |
| `/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-`            | kèm chuỗi truy vấn     | 301 → /vi/news             | Đạt     |
