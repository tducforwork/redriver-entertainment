// Đặt vé đang tắt (Ticketing:AcceptBookings=false) thì trang sự kiện hiện form liên hệ thay ô chọn vé: bỏ qua ca đặt vé.
// Không thấy cả hai khối thì không bỏ qua, ca kiểm thử sẽ báo lỗi. Bật lại để chạy đủ: Ticketing__AcceptBookings=true.
export const BOOKING_OFF = "Website đang tắt đặt vé (Ticketing:AcceptBookings=false)";

export async function bookingOff(page) {
  return (await page.locator(".event-aside--enquiry").count()) > 0;
}
