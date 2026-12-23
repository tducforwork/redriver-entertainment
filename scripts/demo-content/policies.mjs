// Bản NHÁP chính sách bảo mật và điều khoản (P09-T03). Viết đúng theo dữ liệu hệ thống thật sự thu thập (form tư vấn
// Phase 7, đặt vé Phase 8). Chưa được pháp chế hoặc công ty duyệt; mọi chỗ công ty phải điền là ô `[chờ công ty: …]`.
// Bản tiếng Anh là bản nháp chưa hiệu đính.
import { rich } from "./helpers.mjs";

const list = (...items) => `<ul>${items.map((item) => `<li>${item}</li>`).join("")}</ul>`;
const p = (...texts) => texts.map((text) => `<p>${text}</p>`).join("");

const privacyVi = [
  `<h2>1. Đơn vị chịu trách nhiệm về dữ liệu</h2>`,
  p(
    "Website này do [chờ công ty: tên pháp nhân vận hành Red River Entertainment, địa chỉ, mã số thuế] (sau đây gọi là “chúng tôi”) quản lý. Mọi yêu cầu liên quan đến dữ liệu cá nhân xin gửi tới [chờ công ty: email hoặc địa chỉ tiếp nhận yêu cầu về dữ liệu cá nhân].",
  ),
  `<h2>2. Thông tin được thu thập</h2>`,
  p("Chúng tôi chỉ thu thập thông tin do Quý khách cung cấp qua hai biểu mẫu trên website:"),
  list(
    "<strong>Biểu mẫu tư vấn:</strong> họ tên, tổ chức (nếu có), email, số điện thoại, nhu cầu, nội dung lời nhắn và trang Quý khách đang xem khi gửi.",
    "<strong>Đặt chỗ vé:</strong> họ tên, số điện thoại, email, ghi chú (nếu có), sự kiện, hạng vé và số lượng, tổng tiền, ngôn ngữ trang khi đặt. Hệ thống tạo mã đặt chỗ và một đường dẫn tra cứu riêng cho Quý khách. Nhân viên có thể bổ sung trạng thái thanh toán và hình thức thanh toán trong quá trình xử lý.",
  ),
  p(
    "Website không yêu cầu số thẻ ngân hàng hay mật khẩu. Chúng tôi không đặt cookie quảng cáo và không dùng công cụ phân tích hành vi bên thứ ba [chờ công ty: xác nhận lại nếu về sau bổ sung công cụ phân tích hoặc quảng cáo].",
  ),
  `<h2>3. Mục đích sử dụng</h2>`,
  list(
    "Phản hồi yêu cầu tư vấn của Quý khách.",
    "Giữ chỗ, xác nhận và hỗ trợ đơn đặt vé; gửi email xác nhận và các thông báo liên quan đến đơn.",
    "Đối soát thanh toán và giải quyết khiếu nại.",
    "Bảo vệ website khỏi gửi biểu mẫu lặp hoặc lạm dụng (giới hạn số lần gửi theo địa chỉ mạng).",
  ),
  p("Chúng tôi không bán dữ liệu của Quý khách và không sử dụng dữ liệu này cho quảng cáo của bên thứ ba."),
  `<h2>4. Phạm vi tiếp cận dữ liệu</h2>`,
  p(
    "Chỉ nhân viên được phân quyền của chúng tôi (người nhận tư vấn, bộ phận bán vé) xem được yêu cầu và đơn đặt vé. Email được gửi qua dịch vụ thư [chờ công ty: tên nhà cung cấp dịch vụ gửi thư]. Dữ liệu được lưu trên máy chủ [chờ công ty: nơi đặt máy chủ và đơn vị vận hành]. Chúng tôi chỉ chuyển dữ liệu cho cơ quan nhà nước khi pháp luật yêu cầu.",
  ),
  `<h2>5. Thời hạn lưu trữ</h2>`,
  p(
    "Yêu cầu tư vấn được lưu [chờ công ty: thời hạn lưu yêu cầu tư vấn]. Đơn đặt vé được lưu [chờ công ty: thời hạn lưu đơn đặt vé, theo yêu cầu kế toán và hoàn tiền]. Sau thời hạn này dữ liệu được xóa hoặc ẩn danh.",
  ),
  `<h2>6. Quyền của Quý khách</h2>`,
  p(
    "Theo quy định pháp luật Việt Nam về bảo vệ dữ liệu cá nhân [chờ công ty: pháp chế xác nhận căn cứ pháp lý áp dụng], Quý khách có quyền biết, truy cập, chỉnh sửa, yêu cầu xóa, hạn chế hoặc rút lại sự đồng ý đối với dữ liệu của mình. Xin gửi yêu cầu tới địa chỉ ở mục 1; chúng tôi sẽ trả lời trong [chờ công ty: thời hạn phản hồi].",
  ),
  `<h2>7. Liên kết đến website khác</h2>`,
  p(
    "Website có liên kết tới các trang bên ngoài như YouTube, Facebook hoặc đối tác phân phối vé. Các trang này có chính sách riêng; chúng tôi không chịu trách nhiệm về dữ liệu Quý khách cung cấp tại đó.",
  ),
  `<h2>8. Thay đổi chính sách</h2>`,
  p(
    "Khi chính sách thay đổi, chúng tôi cập nhật ngày ở đầu trang. Thay đổi quan trọng sẽ được thông báo trên website.",
  ),
].join("");

const privacyEn = [
  `<h2>1. Who is responsible for your data</h2>`,
  p(
    "This website is run by [pending company: legal entity operating Red River Entertainment, address, tax code] (“we”). Send any request about personal data to [pending company: email or address for data requests].",
  ),
  `<h2>2. What we collect</h2>`,
  p("We only collect what you type into the two forms on this website:"),
  list(
    "<strong>Consultation form:</strong> name, organisation (optional), email, phone number, your need, your message and the page you were on when you sent it.",
    "<strong>Ticket booking:</strong> name, phone number, email, a note (optional), the event, ticket tiers and quantities, the total, and the language of the page you booked from. The system creates a booking code and a private lookup link for you. Staff may add payment status and payment method while processing the order.",
  ),
  p(
    "The website never asks for card numbers or passwords. We do not set advertising cookies and do not use third-party behaviour analytics [pending company: confirm again if analytics or advertising tools are added later].",
  ),
  `<h2>3. What we use it for</h2>`,
  list(
    "Replying to your consultation request.",
    "Holding, confirming and supporting your ticket booking; sending the confirmation email and order notices.",
    "Reconciling payments and handling complaints.",
    "Protecting the site from repeated or abusive submissions (rate limiting by network address).",
  ),
  p("We do not sell your data and do not use it for third-party advertising."),
  `<h2>4. Who can see it</h2>`,
  p(
    "Only authorised staff (consultation recipients and the ticketing team) can see requests and bookings. Email goes through [pending company: name of mail service provider]. Data is stored on servers [pending company: server location and operator]. We pass data to public authorities only when the law requires it.",
  ),
  `<h2>5. How long we keep it</h2>`,
  p(
    "Consultation requests are kept for [pending company: retention period for consultation requests]. Ticket bookings are kept for [pending company: retention period for bookings, per accounting and refund needs]. After that the data is deleted or anonymised.",
  ),
  `<h2>6. Your rights</h2>`,
  p(
    "Under Vietnamese personal data protection law [pending company: legal review to confirm the applicable legal basis], you may ask to know, access, correct, delete, restrict or withdraw consent for your data. Send your request to the address in section 1; we will reply within [pending company: response time].",
  ),
  `<h2>7. Links to other sites</h2>`,
  p(
    "The website links to outside sites such as YouTube, Facebook or ticket partners. They have their own policies; we are not responsible for data you give them.",
  ),
  `<h2>8. Changes to this policy</h2>`,
  p(
    "When the policy changes we update the date at the top of the page. Important changes will be announced on the website.",
  ),
].join("");

const termsVi = [
  `<h2>1. Phạm vi áp dụng</h2>`,
  p(
    "Điều khoản này áp dụng khi Quý khách dùng website Red River Entertainment, gửi yêu cầu tư vấn hoặc đặt chỗ vé sự kiện. Khi dùng website, Quý khách đồng ý với điều khoản này. Đơn vị cung cấp: [chờ công ty: tên pháp nhân, địa chỉ, mã số thuế].",
  ),
  `<h2>2. Thông tin trên website</h2>`,
  p(
    "Chúng tôi nỗ lực bảo đảm thông tin về sự kiện, không gian và giá luôn chính xác; tuy nhiên thông tin có thể thay đổi. Lịch, chương trình, nghệ sĩ và giá vé chính thức là thông tin hiển thị trên trang sự kiện tại thời điểm Quý khách đặt chỗ. Hình ảnh chỉ mang tính minh họa.",
  ),
  `<h2>3. Yêu cầu tư vấn</h2>`,
  p(
    "Việc gửi biểu mẫu tư vấn không làm phát sinh hợp đồng. Báo giá và hợp đồng thuê không gian được lập riêng bằng văn bản giữa hai bên.",
  ),
  `<h2>4. Đặt chỗ vé</h2>`,
  list(
    "Đặt chỗ trên website là giữ chỗ cho tới khi chúng tôi xác nhận thanh toán. Hạn giữ chỗ: [chờ công ty: hạn giữ chỗ và cách thanh toán].",
    "Số vé mỗi lần đặt bị giới hạn theo từng sự kiện và hiển thị trên trang sự kiện.",
    "Chúng tôi có thể từ chối hoặc hủy đơn khi vé hết, thông tin không hợp lệ hoặc nghi ngờ lạm dụng; khi đó khoản đã thanh toán (nếu có) được hoàn lại.",
    "Quý khách chịu trách nhiệm cung cấp đúng email và số điện thoại để nhận xác nhận.",
  ),
  `<h2>5. Hủy, đổi vé và hoàn tiền</h2>`,
  p(
    "Hạn hủy hoặc đổi vé: [chờ công ty: hạn hủy/đổi vé trước giờ diễn]. Phí hủy hoặc đổi: [chờ công ty: mức phí]. Hoàn tiền thực hiện trong [chờ công ty: thời hạn hoàn tiền] bằng cùng hình thức đã thanh toán. Nếu sự kiện bị hủy hoặc dời lịch do chúng tôi, Quý khách được đổi sang buổi mới hoặc hoàn tiền đầy đủ.",
  ),
  `<h2>6. Quy định khi tham dự</h2>`,
  p(
    "Mỗi sự kiện có thể có quy định riêng (độ tuổi, trang phục, vật dụng mang theo) hiển thị trên trang sự kiện. Để bảo đảm an toàn chung, chúng tôi có quyền từ chối tiếp đón hoặc đề nghị rời khỏi khu vực đối với người vi phạm quy định hoặc gây mất an toàn.",
  ),
  `<h2>7. Quyền sở hữu nội dung</h2>`,
  p(
    "Hình ảnh, văn bản và biểu tượng trên website thuộc về chúng tôi hoặc bên cấp phép cho chúng tôi. Quý khách không được sao chép cho mục đích thương mại khi chưa có sự đồng ý bằng văn bản.",
  ),
  `<h2>8. Giới hạn trách nhiệm</h2>`,
  p(
    "Trong phạm vi pháp luật cho phép, chúng tôi không chịu trách nhiệm về thiệt hại gián tiếp phát sinh do website tạm ngừng hoạt động hoặc do Quý khách nhập sai thông tin. [chờ công ty: pháp chế xác nhận nội dung mục này].",
  ),
  `<h2>9. Luật áp dụng và liên hệ</h2>`,
  p(
    "Điều khoản này theo pháp luật Việt Nam. Tranh chấp được giải quyết thông qua thương lượng, nếu không được thì tại [chờ công ty: tòa án hoặc cơ quan có thẩm quyền]. Liên hệ: [chờ công ty: email, số điện thoại hỗ trợ].",
  ),
].join("");

const termsEn = [
  `<h2>1. Scope</h2>`,
  p(
    "These terms apply when you use the Red River Entertainment website, send a consultation request or book event tickets. By using the website you agree to them. Provider: [pending company: legal entity, address, tax code].",
  ),
  `<h2>2. Information on the website</h2>`,
  p(
    "We try to keep event, space and price information accurate, but it may change. The schedule, programme, artists and ticket prices shown on the event page when you book are the ones that count. Photos are for illustration only.",
  ),
  `<h2>3. Consultation requests</h2>`,
  p(
    "Sending the consultation form does not create a contract. Quotes and venue hire contracts are made separately in writing between both sides.",
  ),
  `<h2>4. Ticket booking</h2>`,
  list(
    "A booking on the website holds your seats until we confirm payment. Holding period: [pending company: holding period and how to pay].",
    "The number of tickets per booking is limited per event and shown on the event page.",
    "We may refuse or cancel a booking when tickets sell out, details are invalid or abuse is suspected; any amount paid is then refunded.",
    "You are responsible for giving a correct email and phone number so you receive the confirmation.",
  ),
  `<h2>5. Cancellation, changes and refunds</h2>`,
  p(
    "Deadline to cancel or change a ticket: [pending company: cancellation/change deadline before the show]. Cancellation or change fee: [pending company: fee]. Refunds are made within [pending company: refund period] by the same method used to pay. If we cancel or reschedule an event you may switch to the new date or receive a full refund.",
  ),
  `<h2>6. Rules at the event</h2>`,
  p(
    "Each event may have its own rules (age, dress code, items you may bring) shown on the event page. We may refuse entry to, or ask to leave, anyone who breaks the rules or endangers safety.",
  ),
  `<h2>7. Ownership of content</h2>`,
  p(
    "Photos, text and marks on the website belong to us or our licensors. You may not copy them for commercial use without written consent.",
  ),
  `<h2>8. Limit of liability</h2>`,
  p(
    "To the extent the law allows, we are not liable for indirect loss caused by the website being unavailable or by details you entered wrongly. [pending company: legal review to confirm this section].",
  ),
  `<h2>9. Governing law and contact</h2>`,
  p(
    "These terms follow Vietnamese law. Disputes are settled by negotiation and, failing that, by [pending company: competent court or authority]. Contact: [pending company: email and support phone number].",
  ),
].join("");

export const POLICIES = [
  {
    key: "privacy",
    shared: { updatedOn: "2026-12-21 00:00:00" },
    force: ["updatedOn"],
    localized: { body: rich(privacyVi, privacyEn) },
  },
  {
    key: "terms",
    shared: { updatedOn: "2026-12-21 00:00:00" },
    force: ["updatedOn"],
    localized: { body: rich(termsVi, termsEn) },
  },
];
