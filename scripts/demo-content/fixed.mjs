// Nội dung demo cho các trang cấu trúc cố định (đã có từ seed-noi-dung): chỉ điền chữ và ảnh, không xóa node.
// Số liệu là giả định để xem bố cục (nguồn "Demo — chưa xác nhận"). Địa điểm: tầng 6 Sông Hồng Gamuda (người dùng chốt
// 21/12/2026 cho bản demo; DL-04 vẫn chờ công ty).
import { blockList, docs, fact, para, pick, rich, section } from "./helpers.mjs";
import { POLICIES } from "./policies.mjs";

const hero = (image, slot, captionVi, captionEn) => ({
  shared: { heroImage: pick(image, `${slot}:hero`) },
  localized: { heroCaption: [captionVi, captionEn] },
});

export const FIXED = [
  ...POLICIES,
  {
    key: "siteSettings",
    shared: { email: "lienhe@example.com" },
    localized: {
      address: ["Tầng 6, Sông Hồng Gamuda", "6th floor, Song Hong Gamuda"],
      defaultSeoDescription: [
        "Không gian biểu diễn và tổ chức sự kiện tại tầng 6 Sông Hồng Gamuda: sân khấu, hội trường tiệc, âm thanh ánh sáng và đặt chỗ vé trực tuyến.",
        "A performance and event venue on the 6th floor of Song Hong Gamuda: stage, banquet hall, sound and lighting, and online ticket booking.",
      ],
    },
  },
  {
    key: "home",
    shared: {
      heroImage: pick("stage-wide", "home:hero"),
      aboutImage: pick("hall-banquet-a", "home:about"),
      stats: blockList("blockStat", [
        fact("Sức chứa hội trường", "Hall capacity", "700 khách", "700 guests"),
        fact("Sự kiện mỗi năm", "Events a year", "60+"),
        fact("Dàn đèn sân khấu", "Stage lighting rig", "120 đèn", "120 fixtures"),
      ]),
    },
    localized: {
      brandSubtitle: [
        "Sân khấu và hội trường cho những đêm nhạc, tiệc và sự kiện đáng nhớ.",
        "A stage and hall for memorable concerts, galas and events.",
      ],
      aboutText: rich(
        para(
          "Red River Entertainment vận hành không gian biểu diễn trên tầng 6 Sông Hồng Gamuda, nơi một sân khấu lớn, dàn ánh sáng và hội trường tiệc nằm chung một không gian.",
          "Đội ngũ của chúng tôi lo từ dàn dựng, âm thanh ánh sáng đến phục vụ tiệc, để chủ nhà chỉ cần tập trung vào khách mời.",
        ),
        para(
          "Red River Entertainment runs a performance venue on the 6th floor of Song Hong Gamuda, where a large stage, a lighting rig and a banquet hall share one space.",
          "Our team handles staging, sound, lighting and catering so hosts can focus on their guests.",
        ),
      ),
    },
    refs: {
      pastItems: docs("album-autumn", "article-autumn"),
      newsItems: docs("article-winter-guide", "article-new-stage-lighting", "article-autumn"),
    },
  },
  {
    key: "about",
    ...hero("stage-banner", "about", "Sân khấu chính của hội trường", "The main stage of the hall"),
    shared: {
      ...hero("stage-banner", "about").shared,
      stats: blockList("blockStat", [
        fact("Năm hoạt động", "Years of operation", "5+"),
        fact("Sức chứa tối đa", "Maximum capacity", "700 khách", "700 guests"),
        fact("Đêm diễn mỗi năm", "Shows a year", "40+"),
      ]),
    },
    localized: {
      ...hero("stage-banner", "about", "Sân khấu chính của hội trường", "The main stage of the hall").localized,
      positioning: rich(
        para(
          "Chúng tôi làm một việc: biến một căn phòng thành nơi khách nhớ mãi. Sân khấu rộng, ánh sáng chuyên nghiệp và bàn tiệc tinh tế cho phép cùng một không gian đổi dáng theo từng sự kiện.",
        ),
        para(
          "We do one thing: turn a room into a place guests remember. A wide stage, professional lighting and refined banquet settings let the same space change shape for every event.",
        ),
      ),
      capability: rich(
        section(
          "Dàn dựng",
          "Sân khấu có giàn đèn, màn hình LED và lối lên xuống hai bên, phù hợp từ đêm nhạc acoustic đến chương trình lớn.",
        ),
        section(
          "Phục vụ tiệc",
          "Bàn tròn, bàn buffet và trang trí hoa nến theo chủ đề do đội ngũ nhà hàng và trang trí cùng thực hiện.",
        ),
      ),
    },
    refs: {
      eventTypes: docs("type-concert", "type-gala", "type-conference"),
      featuredItems: docs("article-autumn", "album-autumn", "album-gala"),
    },
  },
  {
    key: "spaces",
    ...hero("stage-services", "spaces", "Ánh sáng sân khấu", "Stage lighting"),
    shared: {
      ...hero("stage-services", "spaces").shared,
      services: blockList("blockServiceCard", [
        {
          title: ["Âm thanh, ánh sáng", "Sound and lighting"],
          text: [
            "Dàn đèn di động, màn hình LED và hệ thống âm thanh do kỹ thuật viên của chúng tôi vận hành suốt chương trình.",
            "Moving lights, LED screens and a sound system run by our own technicians for the whole programme.",
          ],
          image: pick("stage-lighting", "spaces:service:1"),
        },
        {
          title: ["Trang trí và bàn tiệc", "Decoration and banquet"],
          text: [
            "Hoa, nến và bàn tiệc theo chủ đề, từ tiệc ngồi bàn tròn đến quầy buffet.",
            "Flowers, candles and themed tables, from seated banquets to buffet counters.",
          ],
          image: pick("banquet-tables-a", "spaces:service:2"),
        },
        {
          title: ["Dàn dựng sự kiện", "Event production"],
          text: [
            "Từ kịch bản, sân khấu đến điều phối ngày diễn: một đầu mối cho cả chương trình.",
            "From script and staging to running order on the day: one contact for the whole programme.",
          ],
          image: pick("stage-show", "spaces:service:3"),
        },
      ]),
    },
    localized: {
      ...hero("stage-services", "spaces", "Ánh sáng sân khấu", "Stage lighting").localized,
      lead: [
        "Bốn không gian trên cùng một tầng, dùng riêng hoặc kết hợp theo quy mô chương trình.",
        "Four spaces on one floor, used separately or combined to fit the size of your programme.",
      ],
    },
  },
  {
    key: "grand-hall",
    ...hero("stage-chandelier", "hall", "Hội trường lớn", "The Grand Hall"),
    shared: {
      ...hero("stage-chandelier", "hall").shared,
      tileImage: pick("stage-chandelier", "hall:tile"),
      specs: blockList("blockSpec", [
        fact("Sức chứa", "Capacity", "700 khách (tiệc ngồi bàn tròn)", "700 guests (round-table banquet)"),
        fact("Diện tích", "Area", "900 m²"),
        fact("Sân khấu", "Stage", "12 m × 8 m"),
      ]),
      amenities: blockList("blockServiceCard", [
        {
          title: ["Sân khấu và giàn đèn", "Stage and lighting truss"],
          text: [
            "Sân khấu rộng với giàn đèn, màn hình LED và lối lên xuống hai bên.",
            "A wide stage with a lighting truss, LED screens and steps on both sides.",
          ],
        },
        {
          title: ["Đèn chùm trang trí", "Decorative chandeliers"],
          text: [
            "Những chùm đèn treo trần tạo điểm nhấn cho tiệc ngồi bàn tròn.",
            "Hanging chandeliers give banquet seating a focal point.",
          ],
        },
        {
          title: ["Phục vụ tại chỗ", "On-site catering"],
          text: [
            "Bếp và đội ngũ phục vụ cùng tầng, phục vụ tiệc từ 50 đến 700 khách.",
            "A kitchen and service team on the same floor, serving banquets of 50 to 700 guests.",
          ],
        },
      ]),
      gallery: blockList("blockGalleryItem", [
        {
          image: pick("stage-chandelier", "hall:photo:1"),
          caption: ["Sân khấu và đèn chùm", "The stage and chandeliers"],
        },
        {
          image: pick("hall-banquet-b", "hall:photo:2"),
          caption: ["Hội trường tiệc bàn tròn", "A banquet hall with round tables"],
        },
        {
          image: pick("stage-show", "hall:photo:3"),
          caption: ["Sân khấu có giàn đèn", "A stage with a lighting truss"],
        },
      ]),
      faq: blockList("blockFaq", [
        {
          question: ["Hội trường chứa được bao nhiêu khách?", "How many guests does the hall hold?"],
          answer: rich(
            para("Tối đa 700 khách khi bố trí tiệc bàn tròn; sức chứa thực tế phụ thuộc cách bố trí sân khấu."),
            para("Up to 700 guests in a round-table banquet layout; actual capacity depends on the stage layout."),
          ),
        },
        {
          question: ["Có thể mang nhà cung cấp riêng không?", "Can we bring our own suppliers?"],
          answer: rich(
            para("Có thể trao đổi với đội ngũ của chúng tôi để thống nhất quy định về an toàn và thời gian dàn dựng."),
            para("Please talk to our team to agree on safety rules and set-up times."),
          ),
        },
      ]),
    },
    localized: {
      ...hero("stage-chandelier", "hall", "Hội trường lớn", "The Grand Hall").localized,
      summary: [
        "Sân khấu lớn và hội trường tiệc dưới những chùm đèn chùm.",
        "A large stage and banquet hall under hanging chandeliers.",
      ],
      description: rich(
        para(
          "Hội trường lớn kết hợp sân khấu biểu diễn và khu tiệc ngồi bàn tròn trong cùng một không gian, phù hợp đêm nhạc, gala, lễ kỷ niệm và hội nghị khách hàng.",
        ),
        para(
          "The Grand Hall combines a performance stage and a round-table banquet area in one space, suited to concerts, galas, anniversaries and client conferences.",
        ),
      ),
    },
    refs: { eventTypes: docs("type-concert", "type-gala", "type-conference") },
  },
  {
    key: "vip-rooms",
    ...hero("hall-banquet-a", "vip", "Phòng VIP", "VIP Rooms"),
    shared: {
      ...hero("hall-banquet-a", "vip").shared,
      tileImage: pick("hall-banquet-a", "vip:tile"),
      specs: blockList("blockSpec", [
        fact("Sức chứa mỗi phòng", "Capacity per room", "12–20 khách", "12–20 guests"),
        fact("Số phòng", "Rooms", "4"),
      ]),
    },
    localized: {
      ...hero("hall-banquet-a", "vip", "Phòng VIP", "VIP Rooms").localized,
      summary: [
        "Phòng riêng cho tiệc nhỏ, gặp gỡ đối tác và đón khách quan trọng.",
        "Private rooms for small dinners, partner meetings and important guests.",
      ],
      description: rich(
        para("Các phòng VIP nằm gần hội trường chính, phục vụ riêng và có thể mở rộng thành một phòng lớn."),
        para("The VIP rooms sit next to the main hall, are served separately and can be opened into one larger room."),
      ),
    },
  },
  {
    key: "bar",
    ...hero("banquet-tables-b", "bar", "Quầy bar", "The Bar"),
    shared: {
      ...hero("banquet-tables-b", "bar").shared,
      tileImage: pick("banquet-tables-b", "bar:tile"),
      specs: blockList("blockSpec", [fact("Phục vụ", "Service", "Theo sự kiện", "During events")]),
    },
    localized: {
      ...hero("banquet-tables-b", "bar", "Quầy bar", "The Bar").localized,
      summary: [
        "Quầy đồ uống và món nhẹ phục vụ khách trước và trong chương trình.",
        "A counter for drinks and light bites before and during the programme.",
      ],
      description: rich(
        para("Quầy bar đặt cạnh hội trường, phục vụ đồ uống, rượu vang và món nhẹ theo thực đơn của từng sự kiện."),
        para("The bar sits next to the hall and serves drinks, wine and light bites from each event's menu."),
      ),
    },
  },
  {
    key: "equipment",
    ...hero("stage-lighting", "equipment", "Thiết bị âm thanh, ánh sáng", "Sound and lighting equipment"),
    shared: {
      ...hero("stage-lighting", "equipment").shared,
      tileImage: pick("stage-lighting", "equipment:tile"),
      specs: blockList("blockSpec", [
        fact("Màn hình LED", "LED screens", "3 cụm"),
        fact("Đèn di động", "Moving lights", "120 đèn", "120 fixtures"),
      ]),
    },
    localized: {
      ...hero("stage-lighting", "equipment", "Thiết bị âm thanh, ánh sáng", "Sound and lighting equipment").localized,
      summary: [
        "Âm thanh, ánh sáng, màn hình LED và nhạc cụ do kỹ thuật viên vận hành.",
        "Sound, lighting, LED screens and instruments run by our technicians.",
      ],
      description: rich(
        para(
          "Thiết bị luôn được vận hành bởi kỹ thuật viên của chúng tôi, đi kèm kịch bản ánh sáng theo từng tiết mục.",
        ),
        para("Equipment is always operated by our own technicians, with a lighting plan for each act."),
      ),
    },
  },
  {
    key: "events",
    ...hero("stage-show", "events", "Sân khấu có giàn đèn", "A stage with a lighting truss"),
    localized: {
      ...hero("stage-show", "events", "Sân khấu có giàn đèn", "A stage with a lighting truss").localized,
      lead: [
        "Đêm nhạc, gala và chương trình sắp diễn ra tại tầng 6 Sông Hồng Gamuda.",
        "Concerts, galas and programmes coming up on the 6th floor of Song Hong Gamuda.",
      ],
      emptyMessage: [
        "Hiện chưa có sự kiện sắp diễn ra. Hãy quay lại sau hoặc liên hệ để đặt lịch.",
        "No upcoming events at the moment. Check back soon or get in touch to book a date.",
      ],
    },
  },
  {
    key: "news",
    ...hero("stage-news", "news", "Buổi biểu diễn trên sân khấu", "A show on the stage"),
    localized: {
      ...hero("stage-news", "news", "Buổi biểu diễn trên sân khấu", "A show on the stage").localized,
      lead: [
        "Tin hoạt động, sự kiện đã tổ chức và kinh nghiệm chuẩn bị chương trình.",
        "Updates, past events and tips for planning a programme.",
      ],
    },
    refs: { featuredArticle: docs("article-autumn") },
  },
  {
    key: "gallery",
    ...hero("stage-wide", "gallery", "Toàn cảnh sân khấu", "A wide view of the stage"),
    localized: {
      ...hero("stage-wide", "gallery", "Toàn cảnh sân khấu", "A wide view of the stage").localized,
      lead: ["Hình ảnh từ các chương trình đã diễn ra.", "Photos from programmes we have hosted."],
    },
  },
  {
    key: "contact",
    ...hero("hall-banquet-b", "contact", "Hội trường tiệc", "The banquet hall"),
    localized: {
      ...hero("hall-banquet-b", "contact", "Hội trường tiệc", "The banquet hall").localized,
      invitation: [
        "Cho chúng tôi biết ngày, quy mô và loại chương trình; đội ngũ sẽ liên hệ lại để tư vấn.",
        "Tell us the date, size and kind of programme and our team will get back to you.",
      ],
    },
    refs: { locations: docs("location") },
  },
];
