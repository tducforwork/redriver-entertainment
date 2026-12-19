# Đối chiếu section với trường nội dung

**Task:** P03-T01. **Căn cứ:** [kế hoạch website](../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 3;
[thiết kế Phase 3](../superpowers/specs/2026-12-19-phase-3-mo-hinh-noi-dung-design.md).

“Tự động” = sinh từ dữ liệu khác, biên tập viên không nhập. “Phase sau” = chức năng chưa thuộc Phase 3.

| Trang, section                             | Nguồn                                                                                                                                             |
| ------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| Trang chủ 1 — Mở đầu                       | `brandTitle`, `brandSubtitle`, `heroImage`, `heroImageMobile`, `heroVideo`; sự kiện nổi bật tự động                                               |
| Trang chủ 2 — Sự kiện sắp diễn ra          | Tự động                                                                                                                                           |
| Trang chủ 3 — Giới thiệu ngắn              | `aboutText`, `aboutImage`, `stats`                                                                                                                |
| Trang chủ 4 — Không gian & Dịch vụ         | Tự động từ `spacePage` (`tileImage`, `summary`)                                                                                                   |
| Trang chủ 5 — Sự kiện đã tổ chức           | `pastItems`                                                                                                                                       |
| Trang chủ 6 — Đối tác                      | `partners`                                                                                                                                        |
| Trang chủ 7 — Tin tức mới                  | `newsItems`, trống thì tự động                                                                                                                    |
| Trang chủ 8 — Liên hệ                      | `compCta`                                                                                                                                         |
| Giới thiệu 1 — Banner                      | `compHero`                                                                                                                                        |
| Giới thiệu 2 — Định vị                     | `positioning`                                                                                                                                     |
| Giới thiệu 3 — Loại sự kiện phục vụ        | `eventTypes`                                                                                                                                      |
| Giới thiệu 4 — Năng lực                    | `capability`, `stats`                                                                                                                             |
| Giới thiệu 5 — Sự kiện tiêu biểu           | `featuredItems`                                                                                                                                   |
| Giới thiệu 6 — Đối tác                     | `partners`                                                                                                                                        |
| Giới thiệu 7 — Liên hệ cuối trang          | `compCta`                                                                                                                                         |
| Tổng quan không gian                       | `compHero`, `lead`, lưới tự động, `services`, `compCta`                                                                                           |
| Trang không gian 1–4                       | `compHero`, `description`, `eventTypes`, `specs`, `amenities`                                                                                     |
| Trang không gian 5–8                       | `gallery`, sự kiện tại đây tự động, `faq`, `compCta`                                                                                              |
| Danh sách sự kiện                          | `compHero`, `lead`, `emptyMessage`; tab, lọc, lưới tự động                                                                                        |
| Chi tiết sự kiện 1 — Banner                | `compHero`, `posterImage`, `bannerImage`, `startAt`, `venue`, `showCountdown`                                                                     |
| Chi tiết sự kiện 2 — Thông tin nhanh       | `doorsAt`, `startAt`, `venue`, `ageLimit`                                                                                                         |
| Chi tiết sự kiện 3 — Chương trình, nghệ sĩ | `program`, `artists`                                                                                                                              |
| Chi tiết sự kiện 4 — Vé                    | `ticketMode`, `externalTicketUrl`, `noTicketDisplay`; hạng vé: Phase 8                                                                            |
| Chi tiết sự kiện 5 — Lưu ý, hỏi đáp        | `rules`, `faq`                                                                                                                                    |
| Chi tiết sự kiện 6 — Album sau sự kiện     | `album`                                                                                                                                           |
| Chi tiết sự kiện 7 — Sự kiện khác          | Tự động                                                                                                                                           |
| Tin tức — danh sách                        | `compHero`, `lead`, `featuredArticle`; lọc, tìm, phân trang: Phase 6                                                                              |
| Tin tức — bài viết                         | `heroTitle`, `category`, `summary`, `publishedOn`, `coverImage`, `body`, `images`, `relatedEvent`, `relatedSpace`; mục lục, bài liên quan tự động |
| Thư viện ảnh — danh sách                   | `compHero`, `lead`; danh sách tự động                                                                                                             |
| Album                                      | `coverImage`, `albumDate`, `relatedEvent`, `gallery`                                                                                              |
| Liên hệ                                    | `compHero`, `invitation`, `locations`, thông tin từ `siteSettings`; form và bản đồ: Phase 7                                                       |
| Chính sách bảo mật, Điều khoản             | `compHero`, `body`, `updatedOn`                                                                                                                   |
| Trang 404 và trang hệ thống                | Dictionary; Phase 4                                                                                                                               |
