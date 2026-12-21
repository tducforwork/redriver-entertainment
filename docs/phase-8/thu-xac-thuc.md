# Thử xác thực khu quản lý vé bằng tài khoản Backoffice

**Task:** P08-T01. **Ngày:** 21/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** máy phát triển, Umbraco 17.8.2, bản Debug
chạy ở https://localhost:44398 (cấu hình `rrent-p7`).

## Quyết định

**Chọn phương án A: Area MVC `/quan-ly-ve` dùng đăng nhập Backoffice.** Không sửa lõi Umbraco, không thêm gói.
Phương án B (mục "Đặt vé" trong Backoffice) không cần dùng; plan P08-T06 làm theo nhánh A.

## Cách hoạt động

- Khi đăng nhập Backoffice, Umbraco đặt cookie `RRENT_UCONTEXT` (scheme `UmbracoBackOffice`). Route MVC ngoài `/umbraco`
  dùng được cookie này bằng `AddAuthenticationSchemes(Constants.Security.BackOfficeAuthenticationType)`.
- `HttpContext.User` mặc định **không** có người dùng và `IBackOfficeSecurityAccessor.BackOfficeSecurity.CurrentUser` là
  `null` ở route này. Vì vậy chính sách phải chỉ định scheme (đã làm) và tự tra người dùng.
- Chính sách `RrTicketView` và `RrTicketManage` ([TicketAccessPolicy.cs](../../src/RedRiver.Entertainment.Web/Areas/QuanLyVe/TicketAccessPolicy.cs))
  tra người dùng bằng `IBackOfficeUserManager` rồi `IUserService`, **đọc nhóm từ database mỗi lượt**, không tin claim trong
  cookie. Người bị khóa hoặc chưa duyệt bị từ chối.
- Quy tắc nhóm là hàm thuần có test: [TicketAccess.cs](../../src/RedRiver.Entertainment.Core/Security/TicketAccess.cs)
  (`admin` và `rrTicketManager` được quản lý; `rrTicketViewer` chỉ xem; nhóm khác không có quyền).
- Mặc định cookie Backoffice đưa cả người **đã đăng nhập nhưng thiếu quyền** về trang đăng nhập (dễ gây vòng lặp).
  `TicketAuthorizationResultHandler` đổi trường hợp này thành **403**; chưa đăng nhập vẫn được chuyển tới đăng nhập.

## Kết quả theo tiêu chí (spec mục 8)

Thử bằng Node (đăng nhập Backoffice qua `scripts/management-api.mjs`, giữ cookie, gọi hai route thử `/quan-ly-ve/thu/xem` và
`/quan-ly-ve/thu/quan-ly`) và ba tài khoản MẪU tạo bằng Management API sau khi người dùng đồng ý.

| #   | Tiêu chí                                                    | Cách thử                                                                                                               | Kết quả                                                                                                                                                                                              |
| --- | ----------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Chưa đăng nhập bị chuyển tới đăng nhập, quay lại đúng trang | GET khi chưa đăng nhập; đọc mã trang đăng nhập                                                                         | **Đạt một phần.** 302 tới `/umbraco/login?ReturnUrl=%2Fquan-ly-ve%2Fthu%2Fxem`; mã trang đăng nhập đọc `ReturnUrl` trước. Chưa bấm đăng nhập trên trình duyệt (không nhập mật khẩu vào trình duyệt). |
| 2   | Đúng nhóm vào được, nhóm khác bị từ chối                    | Ba tài khoản MẪU + quản trị, GET/POST hai route                                                                        | **Đạt.** Bảng dưới                                                                                                                                                                                   |
| 3   | Đăng xuất Backoffice thì mất quyền                          | `GET /umbraco/management/api/v1/security/back-office/signout`, rồi gọi lại bằng cookie hiện tại và cookie cũ lưu trước | **Đạt.** Cả hai đều 302 về đăng nhập; cookie đã đăng xuất không phát lại được                                                                                                                        |
| 4   | Phiên hết hạn, đổi nhóm, khóa tài khoản xử lý đúng          | Đổi nhóm và vô hiệu hóa tài khoản khi phiên đang mở                                                                    | **Đạt** với đổi nhóm (403 ngay) và vô hiệu hóa (403 ngay). **Chưa thử** chờ cookie hết hạn thật.                                                                                                     |
| 5   | Không cần sửa lõi hay kéo gói ngoài                         | Xem thay đổi                                                                                                           | **Đạt.** Chỉ thêm mã trong `Web` và `Core`                                                                                                                                                           |

| Tài khoản (nhóm)               | `/xem` GET    | `/quan-ly` GET | `/quan-ly` POST |
| ------------------------------ | ------------- | -------------- | --------------- |
| Chưa đăng nhập                 | 302 đăng nhập | 302 đăng nhập  | 302 đăng nhập   |
| Biên tập viên (`rrEditor`)     | 403           | 403            | 403             |
| Xem đơn vé (`rrTicketViewer`)  | 200           | 403            | 403             |
| Quản lý vé (`rrTicketManager`) | 200           | 200            | 200             |
| Quản trị (`admin`)             | 200           | 200            | 200             |

Sau khi đổi nhóm tài khoản Quản lý vé sang Biên tập viên trong lúc phiên đang mở: `/quan-ly` và `/xem` đều 403 ngay. Sau khi
vô hiệu hóa tài khoản: 403 ngay.

## Lưu ý cho P08-T06

- Mọi POST của khu quản lý phải bật antiforgery (route thử đã tắt để thử quyền).
- Cookie Backoffice dùng tiền tố `__Host-` ở HTTPS; thử ở http không có phiên. Giữ HTTPS khi làm giao diện.
- Trang 403 hiện chỉ là mã trạng thái rỗng; P08-T06 thêm trang báo thiếu quyền ngắn gọn.
- Nhóm Tiếp nhận tư vấn (`rrConsult`) chưa được thử riêng vì cùng đường `TicketAccess.For` trả `None` (đã có test).

## Dọn dữ liệu thử

Đã xóa ba tài khoản MẪU cùng dòng liên quan (nhóm, phiên đăng nhập, nút gốc, token OpenIddict) trong một giao dịch ở
`RedRiverEntDev`; kiểm tra lại còn 0 tài khoản MẪU. File chứa thông tin đăng nhập thử đã xóa. Còn 10 tài khoản `thu-*@localhost.test`
đã bị vô hiệu hóa từ các phase trước, không thuộc phiên này, chưa đụng tới.

## Kiểm tra đã chạy

- `dotnet test tests/RedRiver.Entertainment.Core.Tests --filter TicketAccess`: 12 đạt.
- Thử HTTP như bảng trên, bản Debug chạy ở cổng 44398/5181.

## Chưa kiểm tra

- Đăng nhập thật bằng giao diện trình duyệt rồi quay lại trang ban đầu (tiêu chí 1, nửa sau).
- Cookie hết hạn tự nhiên.
