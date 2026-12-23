// Chữ hiển thị của mục "Tư vấn" (tiếng Việt). Chép có chọn lọc từ redriverco (commit 9a80ed4), đổi lĩnh vực thành nhu cầu.

export const needs: [string, string][] = [
  ["hall", "Thuê hội trường"],
  ["vip", "Thuê phòng VIP"],
  ["full-service", "Tổ chức sự kiện trọn gói"],
  ["artist", "Hợp tác biểu diễn/nghệ sĩ"],
  ["ticket-support", "Đặt vé/hỗ trợ đơn"],
  ["general", "Thông tin chung"],
];

export const statuses: Record<string, string> = {
  New: "Mới",
  InProgress: "Đang xử lý",
  Done: "Đã xong",
  Spam: "Rác",
};

export const emailStates: Record<string, string> = {
  Pending: "Chờ gửi",
  Sending: "Đang gửi",
  Sent: "Đã gửi",
  Failed: "Lỗi",
};

export const warnings: Record<string, string> = {
  smtp: "Máy chủ chưa cấu hình gửi email (SMTP). Yêu cầu vẫn được lưu, email đang chờ. Quản trị viên nhập ở tab “Gửi thư (SMTP)”.",
  recipients:
    "Chưa khai báo email nhận chung (tab “Người nhận”). Yêu cầu vẫn được lưu nhưng không có email thông báo: xem danh sách yêu cầu.",
  failed: "Có yêu cầu gửi email thông báo bị lỗi. Dùng bộ lọc “Email lỗi” để xem và gửi lại.",
};

const vietnam = new Intl.DateTimeFormat("vi-VN", {
  timeZone: "Asia/Ho_Chi_Minh",
  day: "2-digit",
  month: "2-digit",
  year: "numeric",
  hour: "2-digit",
  minute: "2-digit",
  hourCycle: "h23",
});

export const time = (value: string | null): string => (value ? vietnam.format(new Date(value)) : "—");

// Ngày dự kiến là ngày thuần yyyy-MM-dd, không đổi múi giờ.
export const day = (value: string | null): string => (value ? value.split("-").reverse().join("/") : "—");

export const emailState = (value: string | null): string => (value ? (emailStates[value] ?? value) : "Không gửi");

export const emailColor = (value: string | null): "positive" | "danger" | "warning" | "default" =>
  value === "Sent" ? "positive" : value === "Failed" ? "danger" : value ? "warning" : "default";
