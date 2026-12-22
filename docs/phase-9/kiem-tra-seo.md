# Kiểm tra SEO (P09-T04)

**Ngày:** 21/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** development (Release), `http://localhost:5180`;
`Seo:PublicBaseUrl` = `https://localhost:44397` (appsettings.Development.json).
**Lệnh:** `node scripts/check-seo.mjs http://localhost:5180 --public-base https://localhost:44397`.
**Kết quả:** sitemap 78 URL (39 trang × 2 ngôn ngữ), 0 không đạt. Mỗi trang có title, canonical trỏ về chính nó, hreflang
vi/en/x-default đối xứng với sitemap, `og:title`, `og:image` trả 200, JSON-LD phân tích được và đúng loại (trang chủ
Organization; trang con BreadcrumbList; sự kiện thêm Event; bài viết thêm Article). Trang 404 `noindex`, không canonical.

**Môi trường Development đúng chính sách:** `robots.txt` = `Disallow: /`, mọi phản hồi có `X-Robots-Tag: noindex, nofollow`
(`DeploymentPolicy` không đổi).

**Chưa kiểm tra được trên chạy thật:**

- Nhánh Production của `robots.txt` (cho phép, chặn `/umbraco`, `/quan-ly-ve`, trang xác nhận đơn, dòng `Sitemap:`) chỉ có
  unit test (`RobotsTxt`), vì chưa có môi trường Production.
- `offers` của JSON-LD Event: hàm dựng có test (giá 0, hết vé, có `validFrom`); phần ánh xạ từ hạng vé
  (`SeoStructuredData.Offers`) chưa kiểm tra vì database dev chưa có hạng vé; kiểm tra khi có bộ demo ở P09-T01.
- `Seo:PublicBaseUrl` ở Staging/Production để trống: phải đặt khi triển khai (DL-09). Trống thì không có canonical/hreflang và
  `/sitemap.xml` trả 503.

## Kết quả từng trang

| Trang                                                    | Loại JSON-LD            | Kết quả |
| -------------------------------------------------------- | ----------------------- | ------- |
| `https://localhost:44397/vi/`                            | Organization            | Đạt     |
| `https://localhost:44397/en/`                            | Organization            | Đạt     |
| `https://localhost:44397/vi/about/`                      | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/about/`                      | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/spaces/`                     | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/spaces/`                     | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/spaces/grand-hall/`          | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/spaces/grand-hall/`          | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/spaces/vip-rooms/`           | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/spaces/vip-rooms/`           | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/spaces/bar/`                 | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/spaces/bar/`                 | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/spaces/equipment/`           | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/spaces/equipment/`           | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/events/`                     | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/events/`                     | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/events/sample-concert/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-concert/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-website/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-website/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-external/`     | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-external/`     | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-past/`         | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-past/`         | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-bare/`         | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-bare/`         | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-1/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-1/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-2/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-2/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-3/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-3/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-4/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-4/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-5/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-5/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-event-6/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-event-6/`      | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/events/sample-today/`        | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/en/events/sample-today/`        | BreadcrumbList, Event   | Đạt     |
| `https://localhost:44397/vi/news/`                       | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/news/`                       | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/news/sample-article/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-article/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-1/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-1/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-2/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-2/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-3/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-3/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-4/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-4/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-5/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-5/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-6/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-6/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-7/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-7/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-8/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-8/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-9/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-9/`         | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-10/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-10/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/news/sample-news-11/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/en/news/sample-news-11/`        | BreadcrumbList, Article | Đạt     |
| `https://localhost:44397/vi/gallery/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/gallery/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/gallery/sample-album/`       | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/gallery/sample-album/`       | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/gallery/sample-album-empty/` | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/gallery/sample-album-empty/` | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/contact/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/contact/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/privacy/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/privacy/`                    | BreadcrumbList          | Đạt     |
| `https://localhost:44397/vi/terms/`                      | BreadcrumbList          | Đạt     |
| `https://localhost:44397/en/terms/`                      | BreadcrumbList          | Đạt     |
