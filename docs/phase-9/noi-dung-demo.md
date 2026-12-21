# Nội dung demo (P09-T01)

Bộ nội dung demo cho database development, để xem bố cục và quy trình thật trước khi công ty cung cấp nội dung. Đây không
phải nội dung phát hành: số liệu là giả định, bản tiếng Anh là bản nháp chưa hiệu đính, ảnh chỉ dùng ở development (DL-23).

## Gồm những gì

- **22 node tạo mới** (khóa trong `scripts/demo-manifest.mjs`, nội dung trong `scripts/demo-content/nodes.mjs`): 3 loại sự
  kiện, 1 địa điểm (tầng 6 Sông Hồng Gamuda), 3 nghệ sĩ giả định, 6 sự kiện, 6 tin ở cả ba nhóm, 3 album.
- **12 trang cố định được điền chữ** (`scripts/demo-content/fixed.mjs`): Cấu hình website, Trang chủ, Giới thiệu, Không
  gian & Dịch vụ, 4 trang không gian, Sự kiện, Tin tức, Thư viện ảnh, Liên hệ. Chỉ thay ô trống hoặc còn chữ MẪU/SAMPLE,
  không ghi đè chữ biên tập viên đã nhập.
- **Hạng vé demo cho 3 sự kiện** (bảng `ticketing.*`): Gala đón năm mới (3 hạng, có hạng miễn phí), Đêm acoustic (1 hạng),
  Tiệc tri ân khách hàng (chưa mở bán, `OpenFromUtc` 01/02/2027 giờ Việt Nam).
- **Sáu sự kiện thử đủ trạng thái:** đặt chỗ trên website, mở bán sau, vé ở đơn vị khác, vào cửa tự do, đã qua có album.
- Không có đối tác (không có logo thật và không đặt tên thương hiệu giả); khối Đối tác tự ẩn.
- Chính sách bảo mật và Điều khoản chưa nằm trong bộ này: làm ở P09-T03.

## Dùng

```powershell
. ./scripts/Initialize-Environment.ps1
node --use-system-ca scripts/seed-demo.mjs                 # xem trước, không ghi
node --use-system-ca scripts/seed-demo.mjs --execute       # tạo, điền, xuất bản, thêm hạng vé (cần người dùng đồng ý)
node --use-system-ca scripts/seed-demo.mjs --execute --replace-samples   # thêm: chuyển node MẪU vào thùng rác
```

Chạy từ công cụ PowerShell vì cần LocalDB (ghi hạng vé bằng `sqlcmd`). Chạy lại an toàn: node có sẵn không tạo lại, ô đã
có chữ thật không bị đè, cấu hình vé theo `ContentKey` nên không nhân đôi.

## Xóa khi công ty có nội dung thật

`node --use-system-ca scripts/clean-dev-data.mjs` (xem trước) rồi `--execute` sau khi được đồng ý: xóa node demo, node
MẪU, thư mục Media `Demo`, đơn vé và hạng vé. Trang cố định chỉ còn chữ demo; biên tập viên viết đè. Kiểm tra bằng
`scripts/check-release-content.mjs` (kỳ vọng báo còn dấu hiệu cho đến khi thay hết).

## Điều đã kiểm tra trên máy dev (21/12/2026)

- 56 URL trong sitemap, tất cả trả 200; `check-seo.mjs` 0 lỗi; `check-redirects.mjs` 57 lượt 0 lỗi.
- Không ảnh nào thiếu `alt`; ở `/vi/` alt tiếng Việt, ở `/en/` alt tiếng Anh.
- JSON-LD sự kiện có `offers` lấy từ hạng vé thật (Gala: 3 mức giá; Tiệc tri ân: `PreOrder` kèm `validFrom`).
- Trang cố định hiển thị đúng ở hai ngôn ngữ; màn hình hẹp (375 px) danh sách sự kiện và tin tức xếp một cột.

## Phát hiện: nhãn trạng thái ở thẻ sự kiện

Trang chi tiết sự kiện đặt vé trên website hiển thị "Đang mở đặt chỗ" (Phase 8), nhưng thẻ sự kiện ở danh sách, trang chủ
và trang không gian vẫn hiển thị "Sắp mở bán", vì thẻ chỉ dùng `EventRules.Evaluate` mà không hỏi `TicketCatalog`. Không
sai dữ liệu nhưng gây nhầm. Chưa sửa trong phase này (cần đưa trạng thái bán vé vào bốn nơi dựng thẻ); xem nhật ký.
