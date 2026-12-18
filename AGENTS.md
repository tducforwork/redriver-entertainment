# Hướng dẫn làm việc trong dự án Red River Entertainment

## Đọc trước khi triển khai

1. [KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md](KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) — yêu cầu sản phẩm, stack và
   quy chuẩn.
2. [KE-HOACH-TRIEN-KHAI.md](KE-HOACH-TRIEN-KHAI.md) — 12 phase, mã task và tiêu chí.
3. [NHAT-KY-TRIEN-KHAI.md](NHAT-KY-TRIEN-KHAI.md) — trạng thái thực tế và bước tiếp theo.

Kiểm tra mã nguồn hiện tại trước khi tiếp tục; không chỉ dựa vào lịch sử chat.

## Dự án anh em redriverco

Website tập đoàn ở `C:\asp\redriver-website` là nguồn kế thừa header, layout, hệ thống thiết kế, form tư vấn, script, CI
và quy trình. Khi cần một phần đã có bên đó: đọc code và tài liệu bên đó, sao chép có chọn lọc, đổi namespace, ghi nguồn
(file và commit redriverco) trong nhật ký. Không sửa dự án redriverco từ dự án này. Không dùng chung database, Media hay
site IIS.

## Dữ liệu website cũ

Dữ liệu website cũ nằm ngoài Git ở `C:\asp\redriver-entertainment-du-lieu-cu`, chỉ dẫn đọc ở
`docs/phase-0/du-lieu-website-cu.md` (tạo ở P00-T01). Chỉ đọc đúng phần cần. Không đưa dữ liệu gốc hoặc dữ liệu cá nhân
vào dự án.

## Cập nhật bắt buộc

- Giữ mã task ổn định. Trước phase, rà phụ thuộc và checklist, ghi bắt đầu/trạng thái.
- Sau nhóm việc có kết quả và trước cuối phiên, cập nhật checklist, bảng tổng hợp, nhật ký và bước tiếp theo.
- Ghi công việc, kết quả, file thay đổi, kiểm tra đã/chưa chạy, format, bằng chứng và tồn đọng. Dùng giờ Việt Nam
  (Asia/Bangkok, UTC+07:00).
- Chỉ đánh dấu hoàn thành khi đạt yêu cầu và có bằng chứng; không coi kế hoạch hoặc placeholder là sản phẩm hoàn thành.
- Code xong nhưng thiếu nội dung/duyệt: ghi Hoàn thành kỹ thuật — chờ nội dung/duyệt.
- Không xóa task hoãn/bỏ; ghi lý do và thay đổi baseline. Không xóa lịch sử; đính chính bằng mục mới.
- Kết thúc phase phải có báo cáo theo mẫu trong nhật ký và tóm tắt trong chat: Đã làm, Đạt được, Đã kiểm tra, Còn thiếu,
  Xem tại, Tiếp theo.
- Không tự yêu cầu xác nhận ở mọi phase; tiếp tục phần được ủy quyền và chỉ rõ mốc cần duyệt thực sự.
- Không ghi bí mật, dữ liệu khách hoặc đơn vé thật trong log/bằng chứng.

## Đặt vé

- Module đặt vé ở project `RedRiver.Entertainment.Ticketing`, không tham chiếu Umbraco; liên kết nội dung bằng `Key` của
  node sự kiện.
- Giai đoạn này chỉ làm bản khung theo mục 4.7 kế hoạch website. Yêu cầu đặt vé mới (sơ đồ ghế, thanh toán, vé QR…) ghi
  thành thay đổi phạm vi trước khi làm.

## Chất lượng

- Format tất cả file mã nguồn, cấu hình, script và tài liệu tạo/sửa theo mục 4.11 của kế hoạch website.
- Kiểm tra phù hợp thay đổi; không tuyên bố test/build đã chạy khi chưa chạy.
- Chạy `node scripts/check-tracking.mjs` sau khi cập nhật bộ theo dõi; sửa sai lệch mã task, bộ đếm hoặc trạng thái.
- Cơ chế theo dõi không phải một phase website hoàn thành. Chỉ thực hiện phạm vi người dùng đã yêu cầu.
