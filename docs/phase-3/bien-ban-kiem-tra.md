# Biên bản nghiệm thu Phase 3

**Ngày:** 19/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** máy local, LocalDB; database `RedRiverEntDev` và database
trống `RedRiverEntRebuild`. **Căn cứ:** [thiết kế](../superpowers/specs/2026-12-19-phase-3-mo-hinh-noi-dung-design.md)
mục 7.

| #   | Tình huống                                                                  | Kết quả       | Ghi chú                                                                                                             |
| --- | --------------------------------------------------------------------------- | ------------- | ------------------------------------------------------------------------------------------------------------------- |
| 1   | Database trống: đủ ngôn ngữ, Data Type, loại, Dictionary, nhóm              | Đạt           | Lần khởi động đầu: 188 thay đổi; 64 Data Type, 30 loại, 129 mục Dictionary, 2 ngôn ngữ, 4 nhóm, không thiếu mục nào |
| 1b  | Nhập lại lần hai                                                            | Đạt           | `processed 233 items, 0 changes`; `git status` sạch                                                                 |
| 2a  | Xuất bản lần đầu thiếu tiếng Anh                                            | Đạt           | HTTP 400                                                                                                            |
| 2b  | Sửa nháp không đổi bản đã xuất bản                                          | Đạt           |                                                                                                                     |
| 3   | Bốn lỗi sự kiện, đối tác                                                    | Đạt           | HTTP 400 kèm thông báo tiếng Việt; lưu nháp vẫn được; sự kiện hợp lệ xuất bản được                                  |
| 4   | Quyền theo vai trò                                                          | Đạt           | [Ma trận quyền](ma-tran-quyen.md)                                                                                   |
| 5   | URL node dữ liệu trả 404; không tạo được sai loại con                       | Đạt           | Sự kiện dưới Tin tức: HTTP 400                                                                                      |
| 6   | Người duyệt nhận email khi biên tập viên lưu                                | Đạt           | Email ghi ra thư mục thử, chưa qua SMTP                                                                             |
| 7   | `build.ps1` đạt                                                             | Đạt           | Kết quả cuối ghi ở nhật ký                                                                                          |
| 7b  | CI trên GitHub                                                              | Đạt           | Lượt push và pull request 1 đạt trên commit `3d87f43`, 19/12/2026                                                   |
| 8   | Sau rà soát: một Trang chủ, một Cấu hình; biên tập viên không bỏ được media | Đạt           | [Ma trận quyền](ma-tran-quyen.md) mục 2b                                                                            |
| 9   | Sắp xếp và xuất bản kèm trang con không đưa bản nháp sai ra ngoài           | Đạt           | Bản đã xuất bản giữ nguyên giờ kết thúc                                                                             |

**Chưa kiểm tra:** giao diện Backoffice bằng mắt (mọi thao tác qua Management API); xem trước bản nháp (chưa có
template); Staging/Production.

**Còn lại trên máy local:** database `RedRiverEntRebuild`, `RedRiverEntClean`; mười tài khoản thử `THU …` đã khóa trong
`RedRiverEntDev`; trang chủ, danh sách sự kiện, một số node dữ liệu mẫu đã xuất bản khi thử.
