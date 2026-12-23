// Node demo tạo mới (P09-T01): loại sự kiện, địa điểm, nghệ sĩ, sự kiện, bài viết, album. Toàn bộ là nội dung giả định để
// xem bố cục; bản tiếng Anh là bản nháp chưa hiệu đính. Địa điểm: tầng 6 Sông Hồng Gamuda (chốt cho demo 21/12/2026).
import { blockList, docs, make, para, photo, pick, qa, rich, section } from "./helpers.mjs";

const at = (date, time) => `${date} ${time}:00`;

const eventShared = ({
  date,
  start = "20:00",
  end = "22:30",
  doors = "19:00",
  poster,
  hero,
  ticket,
  types,
  artists = [],
  extra = {},
}) => ({
  startAt: at(date, start),
  endAt: at(date, end),
  doorsAt: at(date, doors),
  venue: docs("fixed:grand-hall"),
  eventType: docs(...types),
  ...(artists.length ? { artists: docs(...artists) } : {}),
  posterImage: pick(poster, `event:${date}:poster`),
  heroImage: pick(hero ?? poster, `event:${date}:hero`),
  ticketMode: [ticket],
  ...extra,
});

export const DEMO_NODES = [
  // --- Dữ liệu dùng chung ---
  make("type-concert", "fixed:data-event-types", "eventType", "Đêm nhạc", "Concert", undefined, {
    localized: { displayName: ["Đêm nhạc", "Concert"] },
  }),
  make("type-gala", "fixed:data-event-types", "eventType", "Tiệc gala", "Gala", undefined, {
    localized: { displayName: ["Tiệc gala", "Gala"] },
  }),
  make(
    "type-conference",
    "fixed:data-event-types",
    "eventType",
    "Hội nghị, họp mặt",
    "Conference and gathering",
    undefined,
    { localized: { displayName: ["Hội nghị, họp mặt", "Conference and gathering"] } },
  ),
  make(
    "location",
    "fixed:data-locations",
    "location",
    "Tầng 6 Sông Hồng Gamuda",
    "6th floor, Song Hong Gamuda",
    undefined,
    {
      localized: { address: ["Tầng 6, Sông Hồng Gamuda", "6th floor, Song Hong Gamuda"] },
    },
  ),
  make("artist-gio-mua", "fixed:data-artists", "artist", "Dàn nhạc Gió Mùa", "Gio Mua Orchestra", undefined, {
    localized: {
      role: ["Dàn nhạc thính phòng", "Chamber orchestra"],
      bio: [
        "Dàn nhạc gồm mười hai nghệ sĩ, chuyên biểu diễn các tác phẩm cổ điển và nhạc phim.",
        "A twelve-piece ensemble playing classical arrangements and film themes.",
      ],
    },
  }),
  make("artist-hong-ha", "fixed:data-artists", "artist", "Tứ tấu Hồng Hà", "Hong Ha Quartet", undefined, {
    localized: {
      role: ["Tứ tấu dây", "String quartet"],
      bio: [
        "Nhóm bốn nghệ sĩ đàn dây, biểu diễn nhạc không lời tại các buổi tiệc và đêm nhạc thính phòng.",
        "Four string players performing instrumental music at dinners and small concerts.",
      ],
    },
  }),
  make("artist-song-do", "fixed:data-artists", "artist", "Ban nhạc Sông Đỏ", "Song Do Band", undefined, {
    localized: {
      role: ["Ban nhạc pop acoustic", "Acoustic pop band"],
      bio: [
        "Ban nhạc gồm năm nghệ sĩ, trình diễn những ca khúc Việt Nam quen thuộc trong bản phối acoustic.",
        "A five-piece band with acoustic arrangements of familiar Vietnamese songs.",
      ],
    },
  }),

  // --- Sự kiện sắp diễn ra ---
  make("event-new-year-gala", "fixed:events", "eventPage", "Gala đón năm mới", "New Year Gala", "new-year-gala", {
    shared: eventShared({
      date: "2026-12-31",
      start: "19:30",
      end: "23:59",
      doors: "18:30",
      poster: "stage-chandelier",
      ticket: "Đặt chỗ trên website",
      types: ["type-gala"],
      artists: ["artist-gio-mua", "artist-hong-ha"],
      extra: {
        featured: true,
        showCountdown: true,
        ageLimit: "Từ 12 tuổi",
        faq: blockList("blockFaq", [
          qa(
            "Chương trình gồm những nội dung nào?",
            "What does the evening include?",
            "Chương trình gồm tiệc buffet, hai phần hòa nhạc và nghi thức đếm ngược chào năm mới.",
            "A buffet dinner, two concert sets and the new year countdown.",
          ),
          qa(
            "Quý khách đăng ký giữ chỗ bằng cách nào?",
            "How do I reserve a place?",
            "Quý khách vui lòng điền biểu mẫu liên hệ trên trang này, đội ngũ của chúng tôi sẽ liên hệ lại để xác nhận.",
            "Please complete the contact form on this page and our team will contact you to confirm.",
          ),
        ]),
      },
    }),
    localized: {
      summary: [
        "Dạ tiệc buffet và chương trình hòa nhạc chào đón năm mới trong không gian trang trọng của Hội trường lớn.",
        "A buffet dinner and concert to welcome the new year under the chandeliers of the Grand Hall.",
      ],
      program: rich(
        `<h2>Chương trình</h2><ul><li>18:30 Đón tiếp khách mời và tiệc nhẹ</li><li>19:30 Khai mạc, hòa nhạc phần một</li><li>21:00 Tiệc buffet</li><li>22:30 Hòa nhạc phần hai</li><li>23:59 Đếm ngược chào năm mới</li></ul>`,
        `<h2>Programme</h2><ul><li>6:30 pm Welcome drinks</li><li>7:30 pm Opening and first half of the concert</li><li>9:00 pm Buffet dinner</li><li>10:30 pm Second half of the concert</li><li>11:59 pm New year countdown</li></ul>`,
      ),
      rules: rich(
        para("Kính đề nghị Quý khách mặc trang phục lịch sự và không mang đồ ăn, đồ uống từ bên ngoài vào hội trường."),
        para("Guests are kindly requested to wear smart dress and not to bring food or drink from outside."),
      ),
    },
  }),
  make(
    "event-acoustic-night",
    "fixed:events",
    "eventPage",
    "Đêm nhạc acoustic tháng Giêng",
    "January Acoustic Night",
    "acoustic-night",
    {
      shared: eventShared({
        date: "2027-01-23",
        poster: "stage-performer",
        ticket: "Đặt chỗ trên website",
        types: ["type-concert"],
        artists: ["artist-song-do"],
        extra: { showCountdown: true, ageLimit: "Mọi lứa tuổi" },
      }),
      localized: {
        summary: [
          "Đêm nhạc ấm cúng với những ca khúc Việt Nam quen thuộc trong bản phối acoustic mới.",
          "A warm acoustic night with fresh arrangements of familiar Vietnamese songs.",
        ],
        program: rich(
          para("Chương trình gồm hai phần, mỗi phần khoảng bốn mươi phút, nghỉ giữa giờ mười lăm phút."),
          para("Two sets of about forty minutes each with a fifteen-minute interval."),
        ),
      },
    },
  ),
  make("event-spring-concert", "fixed:events", "eventPage", "Hòa nhạc mùa xuân", "Spring Concert", "spring-concert", {
    shared: eventShared({
      date: "2027-02-27",
      poster: "stage-banner",
      ticket: "Liên kết ngoài",
      types: ["type-concert"],
      artists: ["artist-hong-ha"],
      extra: { externalTicketUrl: "https://example.com/ve-hoa-nhac-mua-xuan" },
    }),
    localized: {
      summary: [
        "Đêm hòa nhạc không lời cùng đàn dây, dành cho khán giả yêu mến âm nhạc trong không gian tĩnh lặng, trang nhã.",
        "An evening of instrumental string music for those who appreciate a quiet, refined setting.",
      ],
    },
  }),
  make("event-open-day", "fixed:events", "eventPage", "Ngày hội mở cửa tham quan", "Open Day", "open-day", {
    shared: eventShared({
      date: "2027-03-13",
      start: "10:00",
      end: "16:00",
      doors: "09:30",
      poster: "hall-banquet-b",
      ticket: "Không bán vé",
      types: ["type-conference"],
      extra: { noTicketDisplay: ["Vào cửa tự do"], ageLimit: "Mọi lứa tuổi" },
    }),
    localized: {
      summary: [
        "Kính mời Quý khách tham quan sân khấu, hội trường tiệc và trao đổi trực tiếp về kế hoạch tổ chức sự kiện.",
        "You are invited to tour the stage and banquet hall and discuss your event plans with our team.",
      ],
    },
  }),
  make(
    "event-corporate-gala",
    "fixed:events",
    "eventPage",
    "Tiệc tri ân khách hàng",
    "Customer Appreciation Gala",
    "customer-gala",
    {
      shared: eventShared({
        date: "2027-04-10",
        poster: "banquet-tables-a",
        ticket: "Đặt chỗ trên website",
        types: ["type-gala"],
        artists: ["artist-gio-mua"],
        extra: { showCountdown: true },
      }),
      localized: {
        summary: [
          "Dạ tiệc kết hợp chương trình nghệ thuật, thay lời tri ân gửi tới quý khách hàng và đối tác.",
          "A dinner with live performance for customers and partners.",
        ],
      },
    },
  ),
  // --- Sự kiện đã qua ---
  make("event-autumn-night", "fixed:events", "eventPage", "Đêm nhạc mùa thu", "Autumn Concert", "autumn-night", {
    shared: eventShared({
      date: "2026-10-24",
      poster: "stage-wide",
      ticket: "Không bán vé",
      types: ["type-concert"],
      artists: ["artist-song-do", "artist-hong-ha"],
      extra: { noTicketDisplay: ["Vào cửa tự do"], album: docs("album-autumn") },
    }),
    localized: {
      summary: [
        "Đêm nhạc mùa thu đã khép lại thành công với sự hiện diện của hơn sáu trăm khán giả.",
        "The autumn concert came to a successful close in the presence of more than six hundred guests.",
      ],
    },
  }),

  // --- Tin tức ---
  ...[
    [
      "article-autumn",
      "Nhìn lại đêm nhạc mùa thu",
      "Looking back at the autumn concert",
      "autumn-concert-recap",
      "Sự kiện đã tổ chức",
      "2026-10-26",
      "stage-wide",
      "stage-wide",
      ["Hai phần biểu diễn, hơn sáu trăm khán giả", "Công tác dàn dựng"],
      ["Two performances, more than six hundred guests", "Behind the staging"],
      "Đêm nhạc mùa thu khép lại trọn vẹn sau ba giờ biểu diễn.",
      "The autumn concert closed after three hours of performances.",
      ["event-autumn-night"],
    ],
    [
      "article-winter-guide",
      "Lựa chọn không gian cho tiệc cuối năm",
      "Choosing a space for your year-end party",
      "year-end-party-space",
      "Kiến thức tổ chức sự kiện",
      "2026-11-18",
      "hall-banquet-a",
      "hall-banquet-a",
      ["Số lượng khách mời", "Nhu cầu về sân khấu", "Thống nhất thực đơn sớm"],
      ["Number of guests", "Whether a stage is required", "Confirm the menu early"],
      "Ba nội dung nên cân nhắc trước khi lựa chọn hội trường cho tiệc cuối năm.",
      "Three points to consider before choosing a hall for a year-end party.",
      [],
    ],
    [
      "article-new-stage-lighting",
      "Nâng cấp hệ thống ánh sáng sân khấu",
      "A new stage lighting rig",
      "new-stage-lighting",
      "Hoạt động",
      "2026-12-02",
      "stage-lighting",
      "stage-lighting",
      ["Những điểm mới", "Dành cho đơn vị tổ chức"],
      ["What has changed", "For hosts"],
      "Hội trường lớn đã hoàn tất nâng cấp hệ thống đèn sân khấu.",
      "The Grand Hall has upgraded the moving lights over the stage.",
      [],
    ],
    [
      "article-banquet-checklist",
      "Những việc cần chuẩn bị trước một buổi tiệc",
      "A checklist before a banquet night",
      "banquet-checklist",
      "Kiến thức tổ chức sự kiện",
      "2026-12-09",
      "banquet-tables-a",
      "table-decor",
      ["Trước hai tuần", "Trước một ngày"],
      ["Two weeks before", "The day before"],
      "Những chi tiết cần lưu ý để buổi tiệc diễn ra chu đáo.",
      "Details worth attention for a well-prepared banquet.",
      [],
    ],
    [
      "article-new-year-prep",
      "Chuẩn bị cho Gala đón năm mới",
      "Getting ready for the New Year Gala",
      "new-year-gala-prep",
      "Hoạt động",
      "2026-12-15",
      "stage-chandelier",
      "stage-chandelier",
      ["Sân khấu", "Thực đơn"],
      ["The stage", "The menu"],
      "Công tác chuẩn bị sân khấu và thực đơn cho đêm giao thừa đang được hoàn thiện.",
      "Preparations for the stage and menu for New Year's Eve are being completed.",
      ["event-new-year-gala"],
    ],
    [
      "article-bar-menu",
      "Thực đơn đồ uống mùa đông",
      "A winter drinks menu",
      "winter-drinks",
      "Hoạt động",
      "2026-12-18",
      "banquet-tables-b",
      "banquet-tables-b",
      ["Đồ uống nóng", "Món nhẹ dùng kèm"],
      ["Warm drinks", "Light bites to go with them"],
      "Quầy bar bổ sung thực đơn đồ uống nóng phục vụ các chương trình mùa đông.",
      "The bar adds warm drinks to the menu for winter shows.",
      [],
    ],
  ].map(
    ([key, nameVi, nameEn, slug, category, published, cover, hero, headsVi, headsEn, summaryVi, summaryEn, events]) =>
      make(key, "fixed:news", "articlePage", nameVi, nameEn, slug, {
        shared: {
          publishedOn: at(published, "00:00"),
          category: [category],
          coverImage: pick(cover, `${key}:cover`),
          heroImage: pick(hero, `${key}:hero`),
          ...(events.length ? { relatedEvent: docs(...events) } : {}),
          images: blockList("blockGalleryItem", [photo(cover, `${key}:photo:1`)]),
        },
        localized: {
          summary: [summaryVi, summaryEn],
          body: rich(
            headsVi
              .map((heading) => section(heading, "Nội dung chi tiết sẽ do đội ngũ biên tập bổ sung trước khi công bố."))
              .join(""),
            headsEn
              .map((heading) => section(heading, "Detailed copy will be added by the editorial team before launch."))
              .join(""),
          ),
        },
      }),
  ),

  // --- Album ---
  make("album-autumn", "fixed:gallery", "albumPage", "Đêm nhạc mùa thu", "Autumn Concert", "autumn-concert", {
    shared: {
      albumDate: at("2026-10-24", "00:00"),
      coverImage: pick("stage-wide", "album-autumn:cover"),
      heroImage: pick("stage-wide", "album-autumn:hero"),
      relatedEvent: docs("event-autumn-night"),
      gallery: blockList("blockGalleryItem", [
        photo("stage-wide", "album-autumn:1"),
        photo("stage-performer", "album-autumn:2"),
        photo("stage-lighting", "album-autumn:3"),
        photo("stage-banner", "album-autumn:4"),
      ]),
    },
  }),
  make("album-gala", "fixed:gallery", "albumPage", "Tiệc gala cuối năm 2025", "Year-end Gala 2025", "gala-2025", {
    shared: {
      albumDate: at("2025-12-27", "00:00"),
      coverImage: pick("hall-banquet-a", "album-gala:cover"),
      heroImage: pick("hall-banquet-a", "album-gala:hero"),
      gallery: blockList("blockGalleryItem", [
        photo("hall-banquet-a", "album-gala:1"),
        photo("hall-banquet-b", "album-gala:2"),
        photo("stage-chandelier", "album-gala:3"),
      ]),
    },
  }),
  make(
    "album-banquet",
    "fixed:gallery",
    "albumPage",
    "Bàn tiệc và trang trí",
    "Banquet tables and decoration",
    "banquet-decor",
    {
      shared: {
        albumDate: at("2026-09-12", "00:00"),
        coverImage: pick("table-decor", "album-banquet:cover"),
        heroImage: pick("banquet-tables-c", "album-banquet:hero"),
        gallery: blockList("blockGalleryItem", [
          photo("banquet-tables-a", "album-banquet:1"),
          photo("banquet-tables-b", "album-banquet:2"),
          photo("banquet-tables-c", "album-banquet:3"),
          photo("table-decor", "album-banquet:4"),
        ]),
      },
    },
  ),
];

export const DEMO_TICKETS = [
  {
    event: "event-new-year-gala",
    sales: true,
    openFrom: null,
    maxPerBooking: 8,
    noteVi: "Thanh toán chuyển khoản trong 24 giờ sau khi đặt; vé gửi qua email khi nhận được tiền.",
    noteEn: "Pay by bank transfer within 24 hours of booking; tickets are emailed once payment is received.",
    tiers: [
      {
        nameVi: "Vé thường",
        nameEn: "Standard",
        descVi: "Bàn tiệc khu giữa hội trường",
        descEn: "Banquet table in the middle of the hall",
        price: 450000,
        capacity: 300,
      },
      {
        nameVi: "Vé VIP",
        nameEn: "VIP",
        descVi: "Bàn gần sân khấu, đồ uống chào mừng",
        descEn: "Table near the stage with a welcome drink",
        price: 900000,
        capacity: 80,
      },
      {
        nameVi: "Vé trẻ em",
        nameEn: "Child",
        descVi: "Dưới 12 tuổi, miễn phí khi đi cùng người lớn",
        descEn: "Under 12, free with an adult",
        price: 0,
        capacity: 40,
      },
    ],
  },
  {
    event: "event-acoustic-night",
    sales: true,
    openFrom: null,
    maxPerBooking: 6,
    noteVi: "Thanh toán chuyển khoản trong 24 giờ sau khi đặt.",
    noteEn: "Pay by bank transfer within 24 hours of booking.",
    tiers: [
      {
        nameVi: "Vé vào cửa",
        nameEn: "General admission",
        descVi: "Ghế ngồi tự do",
        descEn: "Open seating",
        price: 350000,
        capacity: 150,
      },
    ],
  },
  {
    event: "event-corporate-gala",
    sales: true,
    openFrom: "2027-01-31T17:00:00",
    maxPerBooking: 10,
    noteVi: "Vé mở bán từ ngày 01/02/2027.",
    noteEn: "Tickets go on sale on 1 February 2027.",
    tiers: [
      {
        nameVi: "Bàn mười khách",
        nameEn: "Table of ten",
        descVi: "Một bàn tròn mười chỗ",
        descEn: "One round table of ten",
        price: 6000000,
        capacity: 30,
      },
    ],
  },
];
