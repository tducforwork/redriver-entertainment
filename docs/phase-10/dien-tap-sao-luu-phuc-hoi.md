# Diễn tập sao lưu và phục hồi (P10-T05)

**Ngày:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** máy phát triển, LocalDB (SQL Server 2025 Express), ổ SSD
cục bộ. **Công cụ:** [rehearse-backup.mjs](../../scripts/rehearse-backup.mjs); người dùng đồng ý chạy thật trong chat
22/12/2026. Quy trình: [sao-luu-phuc-hoi.md](../van-hanh/sao-luu-phuc-hoi.md).

## Kết quả

| Việc kiểm                                                                  | Kết quả |
| -------------------------------------------------------------------------- | ------- |
| `BACKUP ... COPY_ONLY, CHECKSUM` database `RedRiverEntDev`                 | Đạt     |
| `RESTORE VERIFYONLY ... WITH CHECKSUM`                                     | Đạt     |
| `RESTORE` thành `RedRiverEntDev_Restore` (không ghi đè database đang dùng) | Đạt     |
| Số dòng 10 bảng chính của bản phục hồi bằng bản nguồn                      | Đạt     |
| Website khởi động trên bản phục hồi, `/vi/` HTTP 200                       | Đạt     |
| Nén rồi giải nén Media: 21 tệp, 21 tệp                                     | Đạt     |
| Tổng kiểm tra SHA-256 của 10 tệp mẫu Media khớp                            | Đạt     |
| Dọn: bản phục hồi, tệp `.bak`, thư mục tạm, cổng 5193                      | Đạt     |

## Thời gian (tham chiếu ở development, không phải thời gian phục hồi production)

| Bước                                   | Giây | Ghi chú  |
| -------------------------------------- | ---: | -------- |
| BACKUP (COPY_ONLY, CHECKSUM)           |  0,3 | 23,3 MB  |
| RESTORE VERIFYONLY                     |  0,1 |          |
| RESTORE thành `RedRiverEntDev_Restore` |  0,7 |          |
| Website khởi động trên bản phục hồi    |  7,1 | HTTP 200 |
| Nén Media                              |  1,0 | 5,2 MB   |
| Giải nén Media                         |  0,5 |          |
| **Tổng**                               |  9,6 |          |

## Lỗi gặp khi chạy và cách xử lý

- Lần chạy đầu thất bại ở bước website: trên bản phục hồi, `ticketing.__EFMigrationsHistory` đã có dòng nên điều kiện sẵn sàng
  đúng ngay, trong khi website chưa nghe cổng (ECONNREFUSED). Đã thêm `waitHttp` chờ cổng trả lời; lần chạy lại đạt. Lần
  thất bại vẫn dọn đúng (không còn database hay tệp tạm).
- `COMPRESSION` và đường dẫn khôi phục: xem [biên bản T04](kiem-tra-chat-luong-ma-migration.md) mục 3.
- Sau khi tách `localdb.mjs` và `dev-site.mjs` dùng chung, đã chạy lại `check-migration --scenario data`: đạt, số dòng không rỗng.

## Chưa kiểm tra / giới hạn

- **Đơn vé:** lần chạy đầu dev chưa có đơn nên chưa kiểm được đơn. **Đã chạy lại 22/12/2026** sau khi e2e (T01) tạo đơn thử
  (người dùng đồng ý trong chat): bản nguồn có 1 đơn vé, 2 yêu cầu tư vấn, 3 thư trong hàng đợi; bản phục hồi khớp số dòng cả 10 bảng,
  `/vi/` HTTP 200, Media 21 tệp và 10/10 mẫu khớp SHA-256. Kết quả: **Đạt**; tổng 10,1 giây (sao lưu 0,3 / kiểm 0,1 / phục hồi 0,7 /
  website 7,4 / nén Media 1,1 / giải nén 0,6; bản lưu 23,5 MB). Chỉ đối chiếu số lượng, không đọc dữ liệu khách.
- Dữ liệu nhỏ (23 MB, 21 tệp Media): thời gian không ngoại suy được cho dữ liệu thật; không có CDN, không mạng.
- Chưa diễn tập trên SQL Server và máy chủ thật, chưa có nơi lưu bản sao lưu ngoài máy, chưa thử phục hồi từ máy khác (Phase 11).
- Rollback bản mã chưa diễn tập (chưa có triển khai); chỉ ghi quy trình.
