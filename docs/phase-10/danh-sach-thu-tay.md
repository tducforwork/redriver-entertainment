# Danh sách thử tay — Phase 10 (P10-T02)

Những việc máy tự động không làm được trong phiên này (thiếu thiết bị, phần mềm, tài khoản hoặc cần ghi dữ liệu). Mỗi dòng là một kiểm tra để
người dùng hoặc công ty chạy; **cột "Kết quả" để trống** cho đến khi có người điền (Đạt / Không đạt + ghi chú + ngày + người thử). Trong khi cột
còn trống, mục tương ứng là **Chưa kiểm tra**, không tính là đạt.

## A. Trình duyệt và thiết bị thật

| #   | Việc cần thử                                                                                                              | Cách làm                                                                    | Kết quả |
| --- | ------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- | ------- |
| A1  | Safari macOS: duyệt 14 trang chính (danh sách ở [kiem-tra-responsive-trinh-duyet.md](kiem-tra-responsive-trinh-duyet.md)) | Mở từng trang ở cửa sổ rộng và hẹp; xem bố cục, font, menu, lightbox, form. |         |
| A2  | Safari iPhone: đặt chỗ từ chọn vé đến trang xác nhận                                                                      | Dùng email thử; kiểm bàn phím ảo không che nút gửi, ô số vé dùng được.      |         |
| A3  | Vuốt ảnh trong lightbox trên điện thoại thật (iPhone, Android)                                                            | Mở album, vuốt trái/phải; Escape/nút đóng; xoay ngang màn hình.             |         |
| A4  | Chrome Android: menu, form tư vấn, cuộn trang chủ có hero                                                                 | Xem hero không giật, đếm ngược cập nhật, nút hotline bấm gọi được.          |         |
| A5  | Zoom 200% bằng thao tác trình duyệt thật (Ctrl +) ở 1280 px                                                               | Duyệt Trang chủ, sự kiện, Liên hệ: không mất chức năng, không cuộn ngang.   |         |
| A6  | Duyệt bằng mắt nền tối (trang album) ở máy tính và điện thoại                                                             | Chữ đọc được, focus nhìn thấy, ảnh không bị mờ.                             |         |

## B. Trình đọc màn hình và bàn phím

| #   | Việc cần thử                                                                    | Cách làm                                                                                                    | Kết quả |
| --- | ------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- | ------- |
| B1  | NVDA + Firefox/Chrome (Windows): Trang chủ, danh sách sự kiện, chi tiết sự kiện | Đọc theo thứ tự; tiêu đề, landmark, tên liên kết; đếm ngược không đọc liên tục gây phiền.                   |         |
| B2  | NVDA: form tư vấn và ô đặt chỗ                                                  | Gửi thiếu thông tin; thông báo lỗi (`role="alert"`) được đọc; nhãn ô nhập đúng.                             |         |
| B3  | NVDA: lightbox                                                                  | Mở/đóng; focus vào hộp thoại và trả về ảnh đã bấm; nút Trước/Sau có tên.                                    |         |
| B4  | VoiceOver (macOS Safari, iOS Safari): menu, form, lightbox                      | Như B1–B3.                                                                                                  |         |
| B5  | Chỉ dùng bàn phím từ đầu đến cuối luồng đặt chỗ và gửi tư vấn                   | Tab, Shift+Tab, Enter, Space, Escape; không bị kẹt; thứ tự hợp lý.                                          |         |
| B6  | Bật "giảm chuyển động" của hệ điều hành rồi xem Trang chủ                       | Ghi lại chuyển động nào vẫn chạy (hero tự đổi cảnh, hotline lắc) để chủ sản phẩm quyết định theo mục 2.2.2. |         |

## C. Cần ghi dữ liệu, tài khoản hoặc môi trường thật (không làm được trong dev)

| #   | Việc cần thử                                                                  | Điều kiện                                       | Kết quả |
| --- | ----------------------------------------------------------------------------- | ----------------------------------------------- | ------- |
| C1  | Backoffice: tạo, sửa, xuất bản sự kiện, tin, album, không gian; mục Tư vấn    | Tài khoản Backoffice; chịu ghi vào database dev |         |
| C2  | `/quan-ly-ve`: phân quyền người dùng (không đăng nhập, thiếu quyền, đủ quyền) | Tài khoản các vai trò                           |         |
| C3  | Email thật: xác nhận đặt chỗ, thông báo nội bộ, thư tư vấn                    | SMTP thật ở staging                             |         |
| C4  | HTTPS, tiêu đề bảo mật, nén động và cache ở IIS                               | Máy chủ staging                                 |         |
| C5  | Trang Chính sách và Điều khoản bằng nội dung thật                             | Công ty cung cấp                                |         |
| C6  | Đo lại Lighthouse/INP với ảnh thật trên staging                               | Staging, ảnh thật                               |         |
