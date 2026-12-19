# Kế hoạch xây dựng website Red River Entertainment

**Stack:** Umbraco CMS — C# — ASP.NET Core MVC — Razor Views — EF Core — SQL Server — Windows Server/IIS  
**Ngôn ngữ:** Tiếng Việt và tiếng Anh; mặc định tiếng Việt (như redriverco).  
**Phạm vi:** Website giới thiệu mảng sự kiện, tin tức, sự kiện, form tư vấn và module đặt vé ở mức khung (base).  
**Dự án anh em:** Website tập đoàn redriverco (thư mục `C:\asp\redriver-website`) — nguồn kế thừa phong cách, header, layout,
form tư vấn, quy trình và công cụ.

## Mục lục

1. [Định hướng, mục tiêu và nguyên tắc thiết kế](#dinh-huong)
2. [Sơ đồ website và thành phần dùng chung](#so-do-website)
3. [Đặc tả từng trang: section, nội dung và chức năng](#dac-ta-trang)
4. [Stack Umbraco + MVC, quản trị và vận hành](#stack)
5. [Quy trình thực hiện, nội dung cần chuẩn bị và nghiệm thu](#thuc-hien)

---

<a id="dinh-huong"></a>

## 1. Định hướng, mục tiêu và nguyên tắc thiết kế

### 1.1. Vai trò của website

Làm mới hoàn toàn website mảng sự kiện của Red River tại `redriver-entertainment.com.vn`. Website giới thiệu Red River
Entertainment là đơn vị tổ chức sự kiện và cho thuê không gian biểu diễn (hội trường, phòng VIP, quầy bar, thiết bị âm
thanh ánh sáng), đăng sự kiện sắp diễn ra, tin tức, và tiếp nhận yêu cầu tư vấn.

Website phục vụ bốn nhóm người đọc:

| Nhóm người đọc                      | Thông tin họ cần                                                        |
| ----------------------------------- | ----------------------------------------------------------------------- |
| Khán giả                            | Sắp có show gì, ở đâu, giá vé, cách giữ chỗ                             |
| Khách thuê không gian, tổ chức tiệc | Có không gian nào, sức chứa, thiết bị, dịch vụ đi kèm, liên hệ ai       |
| Doanh nghiệp, đối tác               | Năng lực tổ chức, sự kiện đã làm, đối tác, liên hệ hợp tác              |
| Người tìm hiểu thương hiệu          | Red River Entertainment thuộc hệ sinh thái Red River, hoạt động gần đây |

Giai đoạn này làm đầy đủ phần giới thiệu, sự kiện, tin tức, thư viện ảnh và tư vấn. **Đặt vé chỉ làm bản khung**: dữ liệu
hạng vé, form giữ chỗ, email và trang quản lý đơn; chưa có sơ đồ ghế, thanh toán trực tuyến, vé điện tử hoặc tài khoản
khách hàng (mục [4.7](#dat-ve)). Phần còn lại của đặt vé làm khi có yêu cầu bài toán.

### 1.2. Hiện trạng website cũ (khảo sát 18/12/2026)

| Hạng mục     | Hiện trạng                                                                                                                                                                       |
| ------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Menu         | Trang chủ, Giới thiệu, Dịch vụ, Tin tức, Đặt vé, Liên hệ, Đăng nhập                                                                                                              |
| URL          | `/intro/gioi-thieu.introduce`, `/intro/dich-vu.services`, `/intro/tin-tuc.news`, `/intro/dat-ve.ticket`, `/intro/lien-he.contact_company`, `/login`                              |
| Trang chủ    | Đồng hồ đếm ngược “Nhạc hội 2025” đã về 0; đoạn giới thiệu; khối Đối tác trống; ba ô dịch vụ; ba tin hiển thị nguyên văn toàn bài                                                |
| Dịch vụ      | Live concert, Phòng VIP, Hội trường lớn sức chứa 700, Quầy bar, Nhạc cụ, Thiết bị âm thanh ánh sáng và màn hình LED                                                              |
| Đặt vé       | Chọn hạng ghế Tier 1 (100.000đ), Tier 2 (80.000đ), Tier 3A/3B/3C (60.000đ); thanh toán ví Heovang hoặc chuyển khoản                                                              |
| Tin tức      | Ba bài đăng cùng ngày 20/02/2025 (tiệc sinh nhật, đám cưới, quầy bar)                                                                                                            |
| Lỗi kỹ thuật | Chứng chỉ HTTPS hết hạn; một số tài nguyên trả 404                                                                                                                               |
| Lỗi nội dung | Thương hiệu lẫn “RedRiver Media” và “Red River Entertainment”; bản quyền 2022; lỗi chính tả “Điểu khoản”; bài viết mất chữ đầu; logo trên header là logo “Red River Corporation” |

Các số liệu trên chỉ là hiện trạng website cũ, chưa phải dữ liệu đã được công ty xác nhận. Phase 0 kiểm kê đầy đủ.

### 1.3. Phong cách: cùng nhà với redriverco, sân khấu hơn

Website phải nhìn ra ngay là cùng hệ thống với redriverco:

- Dùng lại nguyên hệ thống thiết kế redriverco: font, lưới, khoảng cách, nút, form, breadcrumb, banner trang con, chuyển
  động, quy tắc ảnh.
- **Header giống redriverco** (mục [2.3](#header)); chỉ khác nội dung menu.
- Footer cùng cấu trúc, đổi nội dung.

Điểm khác duy nhất có chủ đích: mảng giải trí dùng nhiều ảnh sân khấu tối, nên thêm **biến thể nền tối** cho phần mở đầu,
khối sự kiện nổi bật và thư viện ảnh. Các trang đọc nhiều chữ (giới thiệu, tin tức, chính sách, liên hệ) giữ nền sáng như
redriverco.

### 1.4. Hệ thống hình ảnh và giao diện

| Thành phần          | Quy định                                                                                                                                           |
| ------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| Nguồn token         | Kế thừa token và CSS nền của redriverco (`docs/phase-1/design-system.md`, `docs/phase-1/tokens` bên dự án redriverco); không tự đặt lại giá trị    |
| Màu nền sáng        | Trắng `#FFFFFF`, xen kẽ trắng ấm `#F7F6F3` (như redriverco)                                                                                        |
| Màu nền tối         | Bổ sung ở Phase 1: nền than đậm, lấy từ màu chữ than `#202320` của redriverco hoặc sâu hơn; chữ trắng/xám nhạt đạt tương phản WCAG AA              |
| Màu chữ             | Than đen `#202320`; chữ phụ `#626662`                                                                                                              |
| Màu nhấn            | Đỏ theo logo như redriverco; trên nền tối kiểm tra lại tương phản                                                                                  |
| Logo                | Cần logo Red River Entertainment chính thức; nếu công ty chưa có, dùng logo Red River kèm chữ “Entertainment” theo quy định thương hiệu được duyệt |
| Chữ                 | Saira Semi Condensed 600 cho tiêu đề, Plus Jakarta Sans cho nội dung, menu và nhãn; tự lưu trữ, dùng lại file font của redriverco                  |
| Cỡ chữ, khung, lưới | Như redriverco: nội dung 18px desktop/16px mobile; khung 1.280px; lưới 12/8/4 cột                                                                  |
| Ảnh                 | Ảnh sân khấu, khán giả, không gian thật; ưu tiên ảnh ngang có điểm lấy nét; chữ trên ảnh luôn có lớp phủ đủ tương phản                             |
| Chuyển động         | Như redriverco: fade và dịch chuyển nhẹ 200–400ms; animation luôn chạy                                                                             |

Không dùng màn hình chờ, hiệu ứng con trỏ, cuộn cưỡng bức, carousel tự chạy chứa thông tin chính, nhạc hoặc video tự
phát có tiếng.

---

<a id="so-do-website"></a>

## 2. Sơ đồ website và thành phần dùng chung

### 2.1. Sitemap

```text
Trang chủ

Giới thiệu

Không gian & Dịch vụ
├── Tổng quan
├── Hội trường lớn
├── Phòng VIP
├── Quầy bar
└── Thiết bị & nhạc cụ

Sự kiện
├── Danh sách (Sắp diễn ra / Đã tổ chức)
├── Chi tiết sự kiện
└── Đặt vé (form giữ chỗ trong trang sự kiện)

Tin tức
├── Danh sách
└── Chi tiết bài viết

Thư viện ảnh
├── Danh sách album
└── Album

Liên hệ

Footer
├── Chính sách bảo mật
└── Điều khoản sử dụng
```

Danh sách trang “Không gian & Dịch vụ” là đề xuất theo website cũ; chốt lại ở Phase 0 theo dữ liệu công ty.

Trang quản lý đặt vé `/quan-ly-ve` là khu quản trị, không nằm trong sitemap công khai.

### 2.2. Ngôn ngữ và đường dẫn

Như redriverco mục 2.2:

- Hai ngôn ngữ đầy đủ: tiếng Việt và tiếng Anh; tiếng Việt mặc định.
- Tiền tố URL `/vi` và `/en`; truy cập tên miền gốc chuyển về `/vi`.
- Đổi ngôn ngữ mở đúng trang, sự kiện, bài viết và giữ bộ lọc tương ứng.
- Slug cố định bằng tiếng Anh, giống nhau ở hai ngôn ngữ, thống nhất với redriverco.
- Nhãn giao diện, nút, thông báo, email và trang hệ thống có đủ hai ngôn ngữ (Dictionary).

| Trang (sau tiền tố)  | Đường dẫn         |
| -------------------- | ----------------- |
| Trang chủ            | `/`               |
| Giới thiệu           | `/about`          |
| Không gian & Dịch vụ | `/spaces`         |
| Trang không gian     | `/spaces/{slug}`  |
| Sự kiện              | `/events`         |
| Chi tiết sự kiện     | `/events/{slug}`  |
| Tin tức              | `/news`           |
| Bài viết             | `/news/{slug}`    |
| Thư viện ảnh         | `/gallery`        |
| Album                | `/gallery/{slug}` |
| Liên hệ              | `/contact`        |
| Chính sách bảo mật   | `/privacy`        |
| Điều khoản sử dụng   | `/terms`          |

Khu quản lý đặt vé `/quan-ly-ve` nằm ngoài tiền tố ngôn ngữ, giao diện tiếng Việt, dành cho nhân viên.

Quyết định 18/12/2026: website có tiếng Anh ngay từ bản đầu (thay cho mặc định tạm “chỉ tiếng Việt” trước đó).

<a id="header"></a>

### 2.3. Header

Header **dùng lại nguyên** thiết kế, markup, CSS và TypeScript header của redriverco (kế hoạch redriverco mục 2.3, bản đã
duyệt). Chỉ thay nội dung:

**Desktop**

- Logo bên trái, nhấn về Trang chủ của ngôn ngữ hiện tại.
- Menu chính ở giữa, in hoa cỡ nhỏ, giãn chữ: **Giới thiệu · Không gian & Dịch vụ · Sự kiện · Tin tức · Thư viện ảnh**
  (EN: About · Spaces & Services · Events · News · Gallery — chốt tên tiếng Anh ở P00-T03).
- Nút “Liên hệ” bên phải.
- Dải phụ mảnh phía trên, trôi đi khi cuộn: hotline đã xác nhận, liên kết “Red River Corporation” về redriverco (đúng ngôn
  ngữ đang xem) và bộ chọn `VI / EN` như redriverco.
- “Không gian & Dịch vụ” mở bảng menu rộng toàn màn hình như redriverco: cột tên nhóm có nút vào trang tổng quan, danh sách
  trang không gian, ảnh lớn đổi theo mục đang trỏ hoặc focus; phần trang phía sau làm tối.
- “Sự kiện” là liên kết thường (không mở bảng menu) ở bản đầu.
- Header trong suốt trên ảnh mở đầu của Trang chủ và banner trang con; khi cuộn hoặc mở menu thì chuyển nền trắng, thu
  gọn và giữ ở đầu màn hình.
- Mục đang xem đánh dấu bằng chữ và đường gạch đỏ.
- Hoạt động bằng chuột và bàn phím; hover chỉ là hỗ trợ.

**Mobile**

- Logo và nút mở menu; không có dải phụ. Hotline và bộ chọn `VI / EN` nằm trong menu.
- Menu dạng bảng phủ, nhóm “Không gian & Dịch vụ” mở/thu được.
- Khóa cuộn nền khi menu mở; đóng bằng nút đóng hoặc Escape, trả focus về nút mở; vùng nhấn tối thiểu 44px.

Website cũ có mục “Đăng nhập” trên header; website mới **bỏ**, vì khách không cần tài khoản ở giai đoạn này.

### 2.4. Footer

Cùng cấu trúc bốn nhóm như redriverco:

1. Logo, mô tả ngắn, tên pháp lý; dòng “Thuộc hệ sinh thái Red River” dẫn về redriverco.
2. Khám phá: Giới thiệu, Sự kiện, Tin tức, Thư viện ảnh.
3. Không gian & Dịch vụ.
4. Địa chỉ, hotline, email, mạng xã hội chính thức.

Dòng cuối: bản quyền (năm tự cập nhật), Chính sách bảo mật, Điều khoản sử dụng.

### 2.5. Các thành phần chung

Như redriverco mục 2.5:

- Banner ảnh tràn viền mở đầu mọi trang con, header trong suốt đè lên; trong banner chỉ có breadcrumb và một H1.
- Nút cuối trang dẫn đến Liên hệ, giữ sẵn chủ đề (ví dụ tên không gian).
- Ảnh thư viện mở lớn, có chú thích, nút đóng và điều khiển bàn phím.
- Video chỉ phát khi người dùng nhấn.
- Trạng thái hover, focus, loading, thành công, lỗi đầy đủ.
- Không popup quảng cáo hoặc popup tự bật.

Bổ sung cho website sự kiện:

- **Thẻ sự kiện:** ảnh, ngày (khối ngày–tháng nổi bật), tên, địa điểm, nhãn trạng thái vé.
- **Nhãn trạng thái vé:** Sắp mở bán, Đang mở đặt chỗ, Hết vé, Đã diễn ra, Không bán vé.
- **Đồng hồ đếm ngược** (tùy chọn) chỉ hiện khi sự kiện còn ở tương lai; tự ẩn khi đã bắt đầu. Không lặp lại lỗi đồng hồ về
  0 của website cũ.

---

<a id="dac-ta-trang"></a>

## 3. Đặc tả từng trang: section, nội dung và chức năng

### 3.1. Trang chủ

**Mục tiêu:** màn hình đầu cho thấy đây là nơi tổ chức sự kiện và biểu diễn; phần tiếp theo dẫn đến show sắp tới, không
gian cho thuê và liên hệ.

| Thứ tự | Section              | Nội dung và cách trình bày                                                                                                          | Chức năng                              |
| ------ | -------------------- | ----------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| 1      | Mở đầu               | Nền tối, ảnh hoặc video sân khấu không tiếng; tên thương hiệu và một dòng phụ. Nếu có sự kiện nổi bật sắp tới: tên, ngày, đếm ngược | Nút đến sự kiện nổi bật hoặc danh sách |
| 2      | Sự kiện sắp diễn ra  | Tối đa ba thẻ sự kiện gần nhất; ẩn cả section nếu không có sự kiện tương lai                                                        | Dẫn đến chi tiết và danh sách          |
| 3      | Giới thiệu ngắn      | Một đoạn định vị, ảnh; con số chỉ dùng khi đã xác nhận (ví dụ sức chứa hội trường)                                                  | Dẫn đến Giới thiệu                     |
| 4      | Không gian & Dịch vụ | Lưới ô ảnh các không gian, tên luôn hiện, mô tả một câu hiện khi rê chuột/focus (như ô lĩnh vực redriverco)                         | Mỗi ô dẫn đến trang không gian         |
| 5      | Sự kiện đã tổ chức   | Một ô ảnh lớn và hai ô nhỏ, nền tối                                                                                                 | Dẫn đến bài viết hoặc album            |
| 6      | Đối tác              | Lưới logo được phép công bố; ẩn section khi chưa có logo                                                                            | —                                      |
| 7      | Tin tức mới          | Ba bài, chỉ tiêu đề, ảnh, ngày và mô tả ngắn — không hiện toàn bài như website cũ                                                   | Dẫn đến bài viết và danh sách          |
| 8      | Liên hệ              | Ảnh tràn chiều rộng, lời mời tổ chức sự kiện hoặc thuê không gian                                                                   | Nút “Liên hệ tư vấn”                   |

### 3.2. Giới thiệu

1. Banner và H1.
2. Định vị: Red River Entertainment là ai, thuộc hệ sinh thái Red River.
3. Loại sự kiện phục vụ: concert, tiệc doanh nghiệp, tiệc cưới, sinh nhật, khai trương, hội nghị (chốt theo dữ liệu công
   ty).
4. Năng lực: không gian, đội ngũ, thiết bị; con số đã xác nhận.
5. Sự kiện tiêu biểu (chọn từ bài viết/album).
6. Đối tác.
7. Liên hệ cuối trang.

### 3.3. Không gian & Dịch vụ

**Trang tổng quan:** banner, đoạn dẫn, lưới ô các không gian/dịch vụ, khối dịch vụ đi kèm (âm thanh ánh sáng, bar, trang
trí, MC…), liên hệ.

**Trang không gian** (Hội trường lớn, Phòng VIP, Quầy bar, Thiết bị & nhạc cụ — cùng một mẫu):

1. Banner.
2. Mô tả và công năng phù hợp (loại sự kiện).
3. Thông số đã xác nhận: sức chứa theo kiểu bố trí, diện tích, thiết bị.
4. Tiện ích nổi bật (danh sách có icon).
5. Thư viện ảnh của không gian.
6. Sự kiện đã tổ chức tại không gian (nếu có).
7. Câu hỏi thường gặp (tùy chọn).
8. Nút “Liên hệ đặt không gian”, điền sẵn tên không gian vào form tư vấn.

Đặt phòng/hội trường ở giai đoạn này đi qua form tư vấn, không có lịch trống hoặc đặt trực tuyến.

### 3.4. Sự kiện

**Danh sách**

1. Banner và H1.
2. Hai tab: **Sắp diễn ra** (mặc định, sắp theo ngày tăng dần) và **Đã tổ chức** (ngày giảm dần).
3. Lọc theo loại sự kiện (concert, tiệc, hội nghị…) khi có từ hai loại trở lên.
4. Lưới thẻ sự kiện, phân trang 9 thẻ; tab và bộ lọc lưu trong URL.
5. Không có sự kiện sắp tới: thông báo và nút xem sự kiện đã tổ chức hoặc liên hệ.

Sự kiện tự chuyển sang “Đã tổ chức” khi qua thời điểm kết thúc, không cần biên tập viên sửa tay.

**Chi tiết sự kiện**

1. Banner nền tối: ảnh poster, tên, ngày giờ, địa điểm, nhãn trạng thái vé, đồng hồ đếm ngược (tùy chọn).
2. Khối thông tin nhanh: thời gian mở cửa/bắt đầu, địa điểm (liên kết trang không gian), độ tuổi/quy định nếu có.
3. Giới thiệu chương trình, nghệ sĩ/khách mời (ảnh, tên, mô tả ngắn).
4. **Hạng vé và đặt chỗ** (mục [3.5](#dat-ve-trang)).
5. Lưu ý, quy định, câu hỏi thường gặp.
6. Album ảnh sau sự kiện (khi đã diễn ra).
7. Sự kiện khác sắp diễn ra.

<a id="dat-ve-trang"></a>

### 3.5. Đặt vé — bản khung

Khối “Vé” trong trang sự kiện, theo trạng thái:

| Trạng thái        | Hiển thị                                                                                          |
| ----------------- | ------------------------------------------------------------------------------------------------- |
| Không bán vé      | Không có khối vé; có thể hiện “Vào cửa tự do” hoặc nút liên hệ theo cấu hình                      |
| Sắp mở bán        | Bảng hạng vé và giá, ngày mở bán; nút bị tắt                                                      |
| Đang mở đặt chỗ   | Bảng hạng vé (tên, giá, mô tả, còn/hết), nút “Đặt vé” mở form                                     |
| Hết vé            | Bảng hạng vé ghi “Hết vé”; nút liên hệ                                                            |
| Đặt vé ở nơi khác | Nút “Mua vé” dẫn đến liên kết ngoài do biên tập viên nhập (ví dụ đơn vị phân phối vé), mở tab mới |
| Đã diễn ra        | Không còn khối vé                                                                                 |

**Form giữ chỗ**

| Trường                 | Quy định                                                  |
| ---------------------- | --------------------------------------------------------- |
| Hạng vé và số lượng    | Chọn một hoặc nhiều hạng; mỗi đơn tối đa 10 vé (cấu hình) |
| Họ và tên              | Bắt buộc                                                  |
| Điện thoại             | Bắt buộc                                                  |
| Email                  | Bắt buộc, để nhận xác nhận                                |
| Ghi chú                | Không bắt buộc, tối đa 1.000 ký tự                        |
| Đồng ý xử lý thông tin | Bắt buộc; dẫn đến chính sách bảo mật                      |

**Luồng**

1. Khách chọn hạng vé, số lượng, nhập thông tin; tổng tiền tạm tính hiển thị ngay.
2. Máy chủ kiểm tra lại số vé còn và giữ chỗ trong một giao dịch, không bán vượt số lượng.
3. Tạo đơn có mã (ví dụ `RRE-24A7KQ`), trạng thái “Mới”.
4. Hiển thị trang xác nhận với mã đơn, tổng tiền và hướng dẫn thanh toán do công ty cấu hình (ví dụ chuyển khoản, nhân viên
   gọi lại).
5. Gửi email xác nhận cho khách theo ngôn ngữ khách đã đặt, và email thông báo tiếng Việt cho người phụ trách.
6. Nhân viên xử lý tiếp trong trang quản lý: liên hệ, xác nhận thanh toán, hủy.

Không thanh toán trực tuyến, không chọn ghế trên sơ đồ, không vé QR ở bản khung. Không tái sử dụng ví Heovang của website cũ
nếu chưa có yêu cầu.

### 3.6. Tin tức

Như redriverco mục 3.14, rút gọn:

- Danh sách: tiêu đề, một bài nổi bật, lọc theo nhóm (Hoạt động, Sự kiện đã tổ chức, Kiến thức tổ chức sự kiện — chốt ở
  Phase 0), tìm kiếm theo tiêu đề và mô tả, lưới 9 bài mỗi trang; bộ lọc lưu trong URL.
- Bài viết: breadcrumb, nhóm, tiêu đề, mô tả, ngày, ảnh đại diện, nội dung có ảnh và chú thích, mục lục khi có từ ba tiêu
  đề phụ, nút sao chép liên kết, tối đa ba bài liên quan, liên kết sự kiện hoặc không gian liên quan nếu được gắn.

### 3.7. Thư viện ảnh

- Danh sách album: ảnh bìa, tên, ngày, sự kiện liên quan; nền tối.
- Album: lưới ảnh, mở lớn có chú thích, điều khiển bàn phím và vuốt trên mobile.
- Album có thể gắn với sự kiện; trang sự kiện đã diễn ra hiện album tương ứng.

### 3.8. Liên hệ và form tư vấn

Tái dùng trang Liên hệ và form tư vấn của redriverco (mục 3.16 và 4.7 bên đó). Khác biệt:

- Trường “Lĩnh vực quan tâm” đổi thành **“Nhu cầu”**: Thuê hội trường, Thuê phòng VIP, Tổ chức sự kiện trọn gói, Hợp tác
  biểu diễn/nghệ sĩ, Đặt vé/hỗ trợ đơn, Thông tin chung.
- Thêm trường không bắt buộc: ngày dự kiến, số khách dự kiến.
- Chủ đề điền sẵn từ nút trên trang không gian hoặc sự kiện.
- Bản đồ chỉ tải khi người dùng nhấn.

### 3.9. Trang chính sách và trang hệ thống

Như redriverco mục 3.17. Chính sách bảo mật bổ sung dữ liệu đặt vé (họ tên, điện thoại, email, đơn). 404 có liên kết về
Trang chủ, Sự kiện và Liên hệ.

---

<a id="stack"></a>

## 4. Stack Umbraco + MVC, quản trị và vận hành

### 4.1. Stack chính thức

| Thành phần    | Công nghệ                                                         |
| ------------- | ----------------------------------------------------------------- |
| CMS           | Umbraco CMS, cùng dòng LTS và phiên bản với redriverco (17.x)     |
| Backend       | C#, ASP.NET Core (.NET cùng bản redriverco)                       |
| Rendering     | Razor Views, render phía máy chủ                                  |
| Frontend      | HTML, CSS, TypeScript, build bằng esbuild như redriverco          |
| Database      | Microsoft SQL Server — một database cho Umbraco và các bảng riêng |
| Nội dung      | Umbraco Backoffice, Media Library, uSync                          |
| Hai ngôn ngữ  | Umbraco Language Variants và Dictionary, như redriverco           |
| Form tư vấn   | Tái dùng module tư vấn của redriverco (controller, bảng, email)   |
| Đặt vé        | ASP.NET Core MVC + EF Core, project riêng trong solution          |
| Gửi thông báo | SMTP, hàng đợi email có thử lại                                   |
| Hosting       | Windows Server + IIS + HTTPS                                      |
| Môi trường    | Development, Staging, Production                                  |

Một ứng dụng duy nhất: Umbraco chạy website và Backoffice, module đặt vé chạy cùng tiến trình. Không frontend headless,
không tách dịch vụ vé riêng ở bản đầu.

### 4.2. Cấu trúc solution

```text
RedRiver.Entertainment.sln
├── src/RedRiver.Entertainment.Web        Umbraco, Views, Frontend, Controllers trang, Area QuanLyVe
├── src/RedRiver.Entertainment.Core       Logic dùng chung, form tư vấn, cấu hình
├── src/RedRiver.Entertainment.Ticketing  Đặt vé: entity, DbContext EF Core, migration, service — không phụ thuộc Umbraco
└── tests/…                               Test đơn vị và tích hợp
```

Project Ticketing không tham chiếu Umbraco; liên kết với nội dung bằng `Key` (GUID) của node sự kiện. Khi có yêu cầu đặt
vé đầy đủ, module mở rộng trong project này mà không chạm phần nội dung.

### 4.3. Kế thừa từ redriverco

| Kế thừa                                                         | Cách làm                                                     |
| --------------------------------------------------------------- | ------------------------------------------------------------ |
| `.editorconfig`, Prettier, format Razor/PowerShell/SQL          | Sao chép, giữ nguyên quy tắc                                 |
| Token, font, CSS nền, component, header, footer, banner         | Sao chép có chọn lọc, đổi namespace; ghi nguồn trong nhật ký |
| Form tư vấn, bảng, hàng đợi email, mục “Tư vấn” Backoffice      | Sao chép, đổi trường “Lĩnh vực” thành “Nhu cầu”              |
| Chuyển hướng URL cũ, SEO, sitemap, robots                       | Sao chép                                                     |
| Script build, check, deploy, bàn giao; CI GitHub                | Sao chép, đổi tên dự án và đường dẫn                         |
| Tài liệu vận hành (`dung-local`, `deploy`, `ghi-chu-phat-hanh`) | Viết lại theo dự án này dựa trên bản redriverco              |
| Công cụ cào website cũ (`C:\asp\redriver-cong-cu-cao`)          | Dùng lại cho Phase 0                                         |

Không dùng chung database, Media hay site IIS với redriverco. Hai website triển khai độc lập.

### 4.4. Mô hình nội dung Umbraco

**Document Types cho trang:** Trang chủ, Giới thiệu, Tổng quan không gian, Trang không gian, Danh sách sự kiện, Sự kiện,
Danh sách tin, Bài viết, Danh sách album, Album, Liên hệ, Trang chính sách.

**Dữ liệu dùng chung (không sinh trang):** Địa điểm, Đối tác, Nghệ sĩ/khách mời, Loại sự kiện, Cấu hình
website, Bản ghi chuyển hướng. Câu hỏi thường gặp là khối trong từng trang (đổi 19/12/2026, Phase 3).

**Trường chính của Sự kiện**

| Trường                    | Ghi chú                                              |
| ------------------------- | ---------------------------------------------------- |
| Tên, slug, mô tả ngắn     | Bắt buộc                                             |
| Bắt đầu, kết thúc, mở cửa | Ngày giờ; múi giờ Asia/Bangkok                       |
| Địa điểm                  | Chọn từ Địa điểm hoặc trang không gian               |
| Loại sự kiện              | Chọn từ danh mục                                     |
| Ảnh poster, ảnh banner    | Có điểm lấy nét                                      |
| Nội dung, nghệ sĩ, FAQ    | Block List giới hạn loại khối                        |
| Chế độ vé                 | Không bán vé / Đặt chỗ trên website / Liên kết ngoài |
| Liên kết vé ngoài         | Khi chọn Liên kết ngoài                              |
| Đếm ngược, nổi bật        | Bật/tắt                                              |
| Album liên quan           | Chọn album                                           |

Hạng vé, giá, số lượng và thời gian mở bán **không** lưu trong Umbraco mà trong module đặt vé (mục 4.7), để giá và tồn
vé có giao dịch và lịch sử thay đổi.

Dùng Compositions cho SEO, banner mở đầu, liên hệ cuối trang; Block List với Element Types giới hạn. Không có trình dựng
trang tự do.

**Hai ngôn ngữ** (như redriverco mục 4.5):

- Một content node có biến thể Việt–Anh; tiêu đề, mô tả, nội dung, chú thích, SEO thay đổi theo ngôn ngữ.
- Ngày giờ, địa điểm, chế độ vé, ảnh poster và quan hệ dữ liệu dùng chung giữa hai ngôn ngữ.
- Cấu hình `/vi`, `/en` bằng culture và hostname; Dictionary cho nhãn giao diện, nút, thông báo.
- Hai ngôn ngữ đặt là bắt buộc, Umbraco kiểm tra đủ trước lần xuất bản đầu; sau đó mỗi biến thể lưu nháp riêng.

### 4.5. Cây nội dung

```text
Website Red River Entertainment
├── Trang chủ và các trang công khai
├── Dữ liệu dùng chung
│   ├── Địa điểm
│   ├── Đối tác
│   ├── Nghệ sĩ/khách mời
│   └── Loại sự kiện
└── Cấu hình website
```

### 4.6. Quản trị và phân quyền

Như redriverco mục 4.4 (Quản trị viên, Người duyệt, Biên tập viên; thông báo khi lưu thay cho gửi duyệt). Bổ sung nhóm:

| Nhóm       | Quyền                                                                           |
| ---------- | ------------------------------------------------------------------------------- |
| Quản lý vé | Vào `/quan-ly-ve`: cấu hình hạng vé, xem và xử lý đơn; không sửa nội dung trang |
| Xem đơn vé | Chỉ xem đơn và xuất danh sách; không đổi giá, số lượng hoặc trạng thái          |

Biên tập viên không xem được dữ liệu đơn vé.

<a id="dat-ve"></a>

### 4.7. Module đặt vé — bản khung

**Bảng dữ liệu** (EF Core, migration riêng, schema SQL `ticketing`):

| Bảng            | Trường chính                                                                                                                                              |
| --------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `TicketEvents`  | Id, ContentKey (GUID node Umbraco), Trạng thái bán, Mở bán từ, Đóng bán lúc, Tối đa vé mỗi đơn, Hướng dẫn thanh toán VI/EN                                |
| `TicketTiers`   | Id, TicketEventId, Tên VI/EN, Mô tả VI/EN, Giá (VND, số nguyên), Số lượng, Thứ tự, Đang dùng                                                              |
| `Bookings`      | Id, Mã đơn, TicketEventId, Họ tên, Điện thoại, Email, Ghi chú, Tổng tiền, Trạng thái, Ngôn ngữ (vi/en), Nguồn, Mã chống gửi trùng, Thời điểm tạo/cập nhật |
| `BookingItems`  | Id, BookingId, TicketTierId, Số lượng, Đơn giá tại thời điểm đặt                                                                                          |
| `BookingEvents` | Lịch sử: BookingId, Trạng thái cũ/mới, Người thao tác, Ghi chú, Thời điểm                                                                                 |

Trạng thái đơn: Mới → Đã liên hệ → Đã thanh toán; hoặc Đã hủy. Có cột dự phòng phương thức và mã tham chiếu thanh toán để
mở rộng.

**Quy tắc**

- Vé còn = Số lượng hạng − tổng vé trong đơn chưa hủy. Kiểm tra và tạo đơn trong cùng giao dịch có khóa hạng vé, chống
  bán vượt khi nhiều người đặt cùng lúc.
- Không nhận đơn khi ngoài thời gian mở bán, sự kiện đã bắt đầu hoặc node sự kiện chưa xuất bản.
- Không tin giá hoặc số lượng từ trình duyệt; tính lại ở máy chủ.
- Chống spam như form tư vấn (trường ẩn, giới hạn tần suất, chống giả mạo yêu cầu) và mã chống gửi trùng.
- Lưu đơn trước, gửi email sau qua hàng đợi dùng chung với form tư vấn; email lỗi không làm mất đơn.
- Không ghi nội dung đơn hoặc thông tin cá nhân vào log.

**Endpoint công khai**

- `GET` trang sự kiện: Razor đọc hạng vé và vé còn qua service.
- `POST /{vi|en}/events/{slug}/booking`: tạo đơn, ghi ngôn ngữ, chuyển đến trang xác nhận cùng ngôn ngữ.
- Trang xác nhận chỉ hiện chi tiết đơn khi có mã đơn kèm token ngẫu nhiên trong URL; không liệt kê đơn theo mã đoán được.

**Khu quản lý `/quan-ly-ve`** (MVC Area, Razor, giao diện đơn giản dùng CSS nền của dự án):

- Danh sách sự kiện có bán vé, liên kết đến node Umbraco tương ứng.
- Cấu hình bán vé của sự kiện: trạng thái, thời gian mở/đóng, hạng vé (thêm, sửa, ngừng dùng; không xóa hạng đã có đơn).
- Danh sách đơn: lọc theo sự kiện, trạng thái, ngày; tìm theo mã, điện thoại, email; phân trang.
- Chi tiết đơn: đổi trạng thái kèm ghi chú, xem lịch sử.
- Xuất CSV danh sách đơn.
- Thống kê nhanh theo sự kiện: số đơn, số vé, doanh thu tạm tính theo trạng thái.

**Đăng nhập khu quản lý:** dùng tài khoản Backoffice Umbraco và nhóm quyền ở mục 4.6, không tạo hệ đăng nhập riêng. Cách
xác thực Area MVC bằng tài khoản Backoffice của Umbraco 17 phải được thử ở bước đầu Phase 8 (P08-T01). Nếu không làm được
ổn định, phương án dự phòng là mục “Đặt vé” trong Backoffice như mục “Tư vấn” của redriverco; ghi quyết định vào nhật ký.

**Ngoài phạm vi bản khung:** sơ đồ chỗ ngồi, chọn ghế, giữ chỗ có thời hạn, thanh toán trực tuyến, vé điện tử/QR, soát vé
tại cửa, tài khoản khách hàng, mã giảm giá, hoàn tiền tự động.

### 4.8. Form tư vấn và dữ liệu riêng

Như redriverco mục 4.7 (`POST /api/contact`, bảng riêng, hàng đợi email thử lại ba lần, Backoffice “Tư vấn”, trạng thái
Mới/Đang xử lý/Đã hoàn tất/Spam). Người nhận email cấu hình theo nhu cầu (mục 3.8).

### 4.9. Ảnh, tìm kiếm, SEO và chuyển URL cũ

- Media Library: thư mục theo sự kiện, không gian, album, tin tức; mỗi ảnh có chú thích, văn bản thay thế, điểm lấy nét.
- Examine cho tìm kiếm tin tức, tách theo ngôn ngữ, hỗ trợ tiếng Việt có dấu và không dấu.
- SEO như redriverco mục 4.9: canonical, `hreflang` vi/en, sitemap hai ngôn ngữ, robots; dữ liệu có cấu trúc gồm
  Organization, BreadcrumbList, Article và **Event** (có `offers` khi đang bán vé).
- Chuyển hướng 301 từ URL cũ (website cũ chỉ có tiếng Việt): `/intro/gioi-thieu.introduce` → `/vi/about`,
  `/intro/dich-vu.services` → `/vi/spaces`, `/intro/tin-tuc.news` → `/vi/news`, `/intro/dat-ve.ticket` → `/vi/events`,
  `/intro/lien-he.contact_company` → `/vi/contact`; `/login` trả 410; bài cũ còn giá trị chuyển sang `/vi/news/{slug}`.
  Danh sách đầy đủ lập ở Phase 0.

### 4.10. Hiệu năng, triển khai và vận hành

Như redriverco mục 4.10. Bổ sung:

- **Gia hạn và tự động gia hạn chứng chỉ HTTPS** cho `redriver-entertainment.com.vn` (website cũ đang hết hạn).
- Sao lưu database bao gồm bảng đặt vé; kiểm tra phục hồi đơn vé trước bàn giao.
- Cache trang sự kiện không được giữ số vé còn quá cũ: phần vé còn đọc trực tiếp hoặc cache ngắn và làm mới khi có đơn.

### 4.11. Quy chuẩn định dạng mã nguồn — bắt buộc

Áp dụng nguyên mục 4.11 của kế hoạch redriverco: format mọi file mã nguồn, cấu hình, script và tài liệu tạo/sửa; 4 dấu
cách cho C#/Razor, 2 cho CSS/TS/JSON; dòng tối đa khoảng 120 ký tự; UTF-8; CI kiểm tra định dạng. Code chạy đúng nhưng chưa
format chưa được xem là hoàn thành.

---

<a id="thuc-hien"></a>

## 5. Quy trình thực hiện, nội dung cần chuẩn bị và nghiệm thu

### 5.1. Trình tự

Thực hiện theo [kế hoạch triển khai 12 phase](KE-HOACH-TRIEN-KHAI.md), cùng khung với redriverco: kiểm kê → thiết kế →
nền tảng → mô hình nội dung → giao diện chung → các trang → form → đặt vé → nội dung/SEO → kiểm thử → triển khai.

Vì kế thừa nhiều từ redriverco, Phase 1, 2 và 4 chủ yếu là sao chép, điều chỉnh và kiểm tra lại, không thiết kế lại từ
đầu.

### 5.2. Điểm cần duyệt

- Phase 1: biến thể nền tối, Trang chủ và Chi tiết sự kiện (desktop/mobile).
- Phase 4: trang mẫu Chi tiết sự kiện chạy từ CMS.
- Phase 8: luồng đặt chỗ và khu quản lý vé.
- Phase 10: nghiệm thu tổng.

### 5.3. Bộ tài liệu công ty cần cung cấp

| Nhóm               | Dữ liệu cần có                                                                      |
| ------------------ | ----------------------------------------------------------------------------------- |
| Thương hiệu        | Tên chính thức (Red River Entertainment hay RedRiver Media), logo, quy định sử dụng |
| Pháp lý và liên hệ | Tên pháp lý, địa chỉ, hotline, email nhận tư vấn và đơn vé                          |
| Không gian         | Danh sách không gian, sức chứa theo kiểu bố trí, diện tích, thiết bị, ảnh thật      |
| Dịch vụ            | Dịch vụ đang cung cấp, phạm vi, điều kiện                                           |
| Sự kiện            | Sự kiện sắp tới, sự kiện đã tổ chức, ảnh, nghệ sĩ được phép công bố                 |
| Vé                 | Hạng vé, giá, số lượng, cách thanh toán và xác nhận hiện đang áp dụng               |
| Đối tác            | Danh sách, logo, xác nhận được công bố                                              |
| Vận hành           | Người quản trị, người duyệt, người nhận tư vấn, người quản lý vé                    |
| Hạ tầng            | Tên miền, chứng chỉ HTTPS, Windows Server/IIS, SQL Server, SMTP                     |
| Chính sách         | Bảo mật (gồm dữ liệu đặt vé), điều khoản, chính sách hủy/đổi vé                     |
| Tiếng Anh          | Người dịch/hiệu đính bản tiếng Anh, bảng thuật ngữ, tên tiếng Anh của không gian    |

Không tự bịa sức chứa, số liệu, nghệ sĩ, giá vé hoặc đối tác để lấp chỗ trống. Website cũ không có tiếng Anh, nên toàn bộ
nội dung tiếng Anh phải viết mới: biên tập tiếng Việt trước, rồi dịch và hiệu đính tiếng Anh.

### 5.4. Tiêu chuẩn hoàn thành

Website được nghiệm thu khi:

- Mọi file tạo/sửa đã format theo mục 4.11, kiểm tra định dạng đạt.
- Header, footer và hệ thống giao diện nhất quán với redriverco; biến thể nền tối được duyệt.
- Đủ trang và chức năng ở mục 2–3 bằng hai ngôn ngữ, chuyển ngôn ngữ đúng trang; nhân viên cập nhật được qua Backoffice
  mà không sửa mã.
- Sự kiện tự chuyển “Đã tổ chức”; đếm ngược không hiện khi đã qua.
- Đặt chỗ không bán vượt số lượng khi đặt đồng thời; đơn được lưu, gửi email và xử lý được ở `/quan-ly-ve`.
- Yêu cầu tư vấn được lưu, thông báo và theo dõi.
- URL cũ chuyển hướng đúng; HTTPS hợp lệ và tự gia hạn.
- Không còn nội dung mẫu, liên kết lỗi hoặc dữ liệu chưa xác nhận.
- Có sao lưu, hướng dẫn vận hành và phương án quay lại bản trước.

**Các mặc định đã chốt (18/12/2026):** Umbraco + MVC trong một ứng dụng; module đặt vé là project riêng dùng EF Core; header
giống redriverco, menu riêng; kế thừa hệ thống thiết kế redriverco và thêm biến thể nền tối; giữ khung 12 phase như
redriverco; tiếng Việt mặc định và tiếng Anh đầy đủ, URL `/vi`, `/en` (chốt 18/12/2026). **Mặc định tạm, chờ chốt:** tên
thương hiệu; danh sách không gian.
