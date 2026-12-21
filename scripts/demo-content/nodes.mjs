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
      role: ["Dàn nhạc giao hưởng nhỏ", "Chamber orchestra"],
      bio: [
        "Dàn nhạc mười hai người chuyên chơi các bản phối cổ điển và nhạc phim.",
        "A twelve-piece ensemble playing classical arrangements and film themes.",
      ],
    },
  }),
  make("artist-hong-ha", "fixed:data-artists", "artist", "Tứ tấu Hồng Hà", "Hong Ha Quartet", undefined, {
    localized: {
      role: ["Tứ tấu dây", "String quartet"],
      bio: [
        "Bốn nghệ sĩ đàn dây biểu diễn nhạc không lời trong các buổi tiệc và đêm nhạc nhỏ.",
        "Four string players performing instrumental music at dinners and small concerts.",
      ],
    },
  }),
  make("artist-song-do", "fixed:data-artists", "artist", "Ban nhạc Sông Đỏ", "Song Do Band", undefined, {
    localized: {
      role: ["Ban nhạc pop acoustic", "Acoustic pop band"],
      bio: [
        "Ban nhạc năm thành viên với các bản phối acoustic của nhạc Việt quen thuộc.",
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
            "Vé gồm những gì?",
            "What does the ticket include?",
            "Vé gồm chỗ ngồi, thực đơn tiệc buffet và chương trình biểu diễn.",
            "The ticket covers a seat, the buffet dinner and the programme.",
          ),
          qa(
            "Có thể đổi tên người nhận vé không?",
            "Can the ticket holder's name be changed?",
            "Có, liên hệ với chúng tôi trước ngày diễn ít nhất hai ngày.",
            "Yes, contact us at least two days before the event.",
          ),
        ]),
      },
    }),
    localized: {
      summary: [
        "Bữa tiệc buffet và chương trình hòa nhạc đón giao thừa dưới những chùm đèn chùm của Hội trường lớn.",
        "A buffet dinner and concert to welcome the new year under the chandeliers of the Grand Hall.",
      ],
      program: rich(
        `<h2>Chương trình</h2><ul><li>18:30 Đón khách và tiệc nhẹ</li><li>19:30 Khai mạc, hòa nhạc phần một</li><li>21:00 Tiệc buffet</li><li>22:30 Hòa nhạc phần hai</li><li>23:59 Đếm ngược giao thừa</li></ul>`,
        `<h2>Programme</h2><ul><li>6:30 pm Welcome drinks</li><li>7:30 pm Opening and first half of the concert</li><li>9:00 pm Buffet dinner</li><li>10:30 pm Second half of the concert</li><li>11:59 pm New year countdown</li></ul>`,
      ),
      rules: rich(
        para("Trang phục lịch sự. Không mang đồ ăn, đồ uống từ ngoài vào. Vé đã mua không hoàn lại sau khi in vé."),
        para("Smart dress code. No outside food or drink. Tickets are not refundable once issued."),
      ),
    },
  }),
  make(
    "event-acoustic-night",
    "fixed:events",
    "eventPage",
    "Đêm acoustic tháng Giêng",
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
          "Đêm nhạc acoustic ấm áp với những bản phối mới của nhạc Việt quen thuộc.",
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
        "Chương trình hòa nhạc nhạc không lời do đối tác phân phối vé; đặt vé ở trang của đối tác.",
        "An instrumental concert with tickets sold by a partner; book on the partner's page.",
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
        "Tham quan sân khấu, hội trường tiệc và trao đổi về kế hoạch tổ chức sự kiện của bạn.",
        "Tour the stage and banquet hall and talk through your own event plans.",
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
          "Tiệc tối kết hợp biểu diễn; vé sẽ mở bán từ đầu tháng Hai.",
          "A dinner with live performance; tickets go on sale in early February.",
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
        "Đêm nhạc mùa thu với sân khấu ánh sáng xanh tím đã khép lại với hơn sáu trăm khách.",
        "The autumn concert under blue and violet lights closed with more than six hundred guests.",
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
      ["Một đêm, hai ban nhạc, hơn sáu trăm khách", "Hậu trường dàn dựng"],
      ["One night, two bands, more than six hundred guests", "Behind the staging"],
      "Đêm nhạc mùa thu khép lại sau ba giờ biểu diễn.",
      "The autumn concert closed after three hours of performances.",
      ["event-autumn-night"],
    ],
    [
      "article-winter-guide",
      "Chọn không gian cho tiệc cuối năm",
      "Choosing a space for your year-end party",
      "year-end-party-space",
      "Kiến thức tổ chức sự kiện",
      "2026-11-18",
      "hall-banquet-a",
      "hall-banquet-a",
      ["Bắt đầu từ số khách", "Sân khấu hay không sân khấu", "Chốt thực đơn sớm"],
      ["Start with the guest count", "To stage or not to stage", "Lock the menu early"],
      "Ba câu hỏi nên trả lời trước khi chọn hội trường cho tiệc cuối năm.",
      "Three questions to answer before you pick a hall for a year-end party.",
      [],
    ],
    [
      "article-new-stage-lighting",
      "Dàn đèn sân khấu mới",
      "A new stage lighting rig",
      "new-stage-lighting",
      "Hoạt động",
      "2026-12-02",
      "stage-lighting",
      "stage-lighting",
      ["Những gì thay đổi", "Dành cho khách thuê"],
      ["What has changed", "For hosts"],
      "Hội trường lớn vừa nâng cấp dàn đèn di động cho sân khấu.",
      "The Grand Hall has upgraded the moving lights over the stage.",
      [],
    ],
    [
      "article-banquet-checklist",
      "Danh sách việc cần làm trước một đêm tiệc",
      "A checklist before a banquet night",
      "banquet-checklist",
      "Kiến thức tổ chức sự kiện",
      "2026-12-09",
      "banquet-tables-a",
      "table-decor",
      ["Hai tuần trước", "Một ngày trước"],
      ["Two weeks before", "The day before"],
      "Những việc nhỏ dễ bị quên khi chuẩn bị một đêm tiệc.",
      "Small things that are easy to forget when preparing a banquet night.",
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
      "Đội ngũ đang dựng sân khấu và chốt thực đơn cho đêm giao thừa.",
      "The team is building the stage and finalising the menu for new year's eve.",
      ["event-new-year-gala"],
    ],
    [
      "article-bar-menu",
      "Thực đơn đồ uống mùa lạnh",
      "A winter drinks menu",
      "winter-drinks",
      "Hoạt động",
      "2026-12-18",
      "banquet-tables-b",
      "banquet-tables-b",
      ["Đồ uống nóng", "Món nhẹ đi kèm"],
      ["Warm drinks", "Light bites to go with them"],
      "Quầy bar bổ sung thực đơn đồ uống nóng cho các đêm diễn mùa đông.",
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
