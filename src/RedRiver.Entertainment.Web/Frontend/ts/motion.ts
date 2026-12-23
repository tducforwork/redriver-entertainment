// Chuyển động khi cuộn tới. Luôn chạy, kể cả khi máy bật giảm chuyển động (kế hoạch yêu cầu mục 1.4); tắt script thì mọi
// thứ hiện sẵn.

// Hai kiểu: "rise" cho chữ và thẻ (trồi lên, hiện dần); "curtain" cho ảnh (mở từ dưới lên như kéo màn sân khấu).
// Thêm khối mới vào đây, không phải sửa view; motion.spec.mjs báo khi một mục trên trang bị bỏ sót.
const reveals: [selector: string, effect: "rise" | "curtain"][] = [
  ["main .section__head, .home-heading, main .more, .cta-band .wrap > *, .partner-grid > li, .faq details", "rise"],
  ["main .event-grid > li, .news > li, .venues__head > *, .venue__body, .home-intro__body > *", "rise"],
  [".about-intro__body > *, .occasions > h2, .about-strengths__lead > *, .about-strengths__list > li", "rise"],
  [".service-list > li, .spaces-lead, .space-card, .space-services > li, .space-others > li", "rise"],
  [".space-intro > div > *, .space-specs > div, .space-highlights > li", "rise"],
  [".quick-facts > div, .event-main > section > *, .artist-grid > li, .event-aside", "rise"],
  [".news-card, .news-empty, .empty-state, .pager, .album-others h2", "rise"],
  [".article > *, .article .prose > *, .article-side__block", "rise"],
  [".contact-info, .contact-page .contact-form > :is(h2, .muted), .contact-page .contact-field", "rise"],
  [".contact-places > li, .contact-map", "rise"],
  [".home-intro__media, .mosaic > li, .about-intro__photos > .media, .occasion", "curtain"],
  [".news-featured, .photo-wall > *, .gallery > *", "curtain"],
];

export function initMotion(): void {
  if (switchedOff() || !("IntersectionObserver" in window)) return;
  const blocks = findBlocks();
  document.documentElement.classList.add("motion");
  for (const [element, effect] of blocks) element.dataset.anim = effect;
  const watcher = new IntersectionObserver(
    (entries) => {
      let order = 0;
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        const element = entry.target as HTMLElement;
        watcher.unobserve(element);
        if (entry.boundingClientRect.bottom <= 0) {
          // Vuốt nhanh nhảy qua khối: hiện sẵn, để khi cuộn ngược lên không gặp chỗ trống.
          settle(element);
          continue;
        }
        // Các ô vào khung cùng lúc hiện lần lượt.
        element.style.setProperty("--order", String(Math.min(order++, 6)));
        element.classList.add("is-in");
      }
    },
    // Tính theo mép màn hình, không theo tỉ lệ khối: khối cao hơn màn hình (bài viết trên điện thoại) vẫn hiện.
    // Mép trên nới rất xa để khối đã bị nhảy qua cũng được báo.
    { rootMargin: "1000000px 0px -8% 0px" },
  );
  for (const element of document.querySelectorAll("[data-reveal], [data-anim]")) watcher.observe(element);
  // Hiện xong thì gỡ dấu để hiệu ứng rê chuột và vị trí của khối trở lại như không có chuyển động.
  document.addEventListener("animationend", (event) => {
    if (event.animationName.startsWith("reveal-")) settle(event.target as HTMLElement);
  });
  // Đi bằng phím Tab: hiện sẵn mọi khối, để điểm focus không rơi vào chỗ còn mờ hay đang trượt.
  document.addEventListener("keydown", (event) => {
    if (event.key === "Tab") document.querySelectorAll<HTMLElement>("[data-anim]").forEach(settle);
  });
  // Focus tới bằng cách khác (liên kết báo lỗi, nút "tiếp" của bàn phím điện thoại): hiện ngay khối đó.
  // Khối đang trượt thì để yên: dời nó giữa lúc nhấn và nhả chuột sẽ làm mất cú bấm.
  document.addEventListener("focusin", (event) => {
    const block = (event.target as HTMLElement).closest<HTMLElement>("[data-anim]:not(.is-in)");
    if (block) settle(block);
  });
}

function settle(element: HTMLElement): void {
  element.classList.add("is-in");
  delete element.dataset.anim;
  element.style.removeProperty("--order");
}

function findBlocks(): Map<HTMLElement, "rise" | "curtain"> {
  const blocks = new Map<HTMLElement, "rise" | "curtain">();
  // Trang đã vẽ xong mới tới script (mạng chậm) thì không giấu phần khách đang nhìn, tránh nháy.
  const painted = performance.getEntriesByType("paint").length > 0;
  for (const [selector, effect] of reveals) {
    for (const element of document.querySelectorAll<HTMLElement>(selector)) {
      const box = painted ? element.getBoundingClientRect() : null;
      if (!box || box.top >= window.innerHeight || box.bottom <= 0) blocks.set(element, effect);
    }
  }
  // Khối lồng nhau: chỉ khối trong cùng chuyển động, khối bọc ngoài đứng yên.
  for (const element of [...blocks.keys()]) {
    let parent = element.parentElement;
    while (parent) {
      blocks.delete(parent);
      parent = parent.parentElement;
    }
  }
  return blocks;
}

// ?motion=off để xem trang đứng yên khi kiểm tra, được nhớ trong phiên; ?motion=on bật lại.
export function switchedOff(): boolean {
  let choice = new URLSearchParams(window.location.search).get("motion");
  try {
    if (choice) window.sessionStorage.setItem("motion", choice);
    else choice = window.sessionStorage.getItem("motion");
  } catch {
    // Trình duyệt chặn lưu trữ: chỉ áp dụng cho địa chỉ đang mở.
  }
  return choice === "off";
}
