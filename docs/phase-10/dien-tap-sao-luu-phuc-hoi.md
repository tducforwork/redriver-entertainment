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

- **Đơn vé:** database dev không có đơn (`Bookings` 0), nên chưa kiểm việc đơn được phục hồi nguyên vẹn. Chạy lại sau khi bộ
  e2e ở T01 tạo đơn thử (đối chiếu số đơn và tổng kiểm tra không in dữ liệu khách).
- Dữ liệu nhỏ (23 MB, 21 tệp Media): thời gian không ngoại suy được cho dữ liệu thật; không có CDN, không mạng.
- Chưa diễn tập trên SQL Server và máy chủ thật, chưa có nơi lưu bản sao lưu ngoài máy, chưa thử phục hồi từ máy khác (Phase 11).
- Rollback bản mã chưa diễn tập (chưa có triển khai); chỉ ghi quy trình.
