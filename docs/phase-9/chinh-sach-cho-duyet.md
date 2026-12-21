# Chính sách bảo mật và Điều khoản: bản nháp chờ duyệt (P09-T03)

Hai trang `/vi/privacy/`, `/vi/terms/` (và `/en/…`) đang hiển thị **bản nháp** do đội kỹ thuật soạn, viết theo đúng dữ liệu hệ
thống thực sự thu thập. Chưa được công ty hoặc pháp chế duyệt; không đưa lên production khi còn ô `[chờ công ty: …]`.
Nguồn văn bản: `scripts/demo-content/policies.mjs`. `check-release-content.mjs` báo các ô này cho tới khi điền hết.

## Hệ thống thực sự thu thập gì (căn cứ để duyệt tính đúng)

| Nguồn                     | Dữ liệu                                                                                                                | Ghi chú                                                                         |
| ------------------------- | ---------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------- |
| Biểu mẫu tư vấn (Phase 7) | họ tên, tổ chức, email, số điện thoại, nhu cầu, lời nhắn, trang gửi                                                    | lưu ở bảng `rrConsultRequest`, gửi email tới người nhận tư vấn                  |
| Đặt chỗ vé (Phase 8)      | họ tên, số điện thoại, email, ghi chú, hạng vé và số lượng, tổng tiền, ngôn ngữ; mã đặt chỗ và đường dẫn tra cứu riêng | nhân viên có thể thêm trạng thái và hình thức thanh toán                        |
| Cookie, phân tích         | không có cookie quảng cáo, không có công cụ phân tích                                                                  | chỉ cookie kỹ thuật của Backoffice cho nhân viên; xác nhận lại nếu thêm công cụ |
| Liên kết ngoài            | YouTube, Facebook, đối tác bán vé                                                                                      | chỉ là liên kết, không nhúng                                                    |

## Công ty phải điền hoặc duyệt

| Ô trong văn bản                                                                                     | Mã chờ | Ai quyết          |
| --------------------------------------------------------------------------------------------------- | ------ | ----------------- |
| Tên pháp nhân, địa chỉ, mã số thuế (bảo mật mục 1, điều khoản mục 1)                                | DL-03  | công ty           |
| Email/địa chỉ nhận yêu cầu về dữ liệu cá nhân, thời hạn phản hồi (bảo mật mục 1, 6)                 | DL-21  | công ty           |
| Thời hạn lưu yêu cầu tư vấn và đơn vé (bảo mật mục 5)                                               | DL-21  | công ty, kế toán  |
| Nhà cung cấp dịch vụ gửi thư; nơi đặt máy chủ và đơn vị vận hành (bảo mật mục 4)                    | DL-28  | công ty, vận hành |
| Căn cứ pháp lý về bảo vệ dữ liệu cá nhân (bảo mật mục 6) và giới hạn trách nhiệm (điều khoản mục 8) | DL-21  | pháp chế          |
| Hạn giữ chỗ và cách thanh toán (điều khoản mục 4)                                                   | DL-20  | công ty           |
| Hạn hủy/đổi vé, phí, thời hạn hoàn tiền (điều khoản mục 5)                                          | DL-20  | công ty           |
| Tòa án/cơ quan giải quyết tranh chấp, email và số điện thoại hỗ trợ (điều khoản mục 9)              | DL-21  | công ty           |

Không thêm mã DL mới: các ô trên đều thuộc DL-03, DL-20, DL-21, DL-28 đã có. Bản tiếng Anh là bản nháp chưa hiệu đính
(DL-26). Ngày "Cập nhật lần cuối" đang là 21/12/2026 (ngày soạn nháp), đổi khi bản duyệt được đưa lên.

## Đã thay đổi kỹ thuật kèm theo

Trang chính sách trước đây chỉ có banner, chưa hiển thị nội dung. Đã thêm `PolicyPageView`, `policyPage.cshtml` (ngày cập
nhật, mục lục khi từ ba mục, thân bài) và nhãn từ điển `Policy.Updated`.
