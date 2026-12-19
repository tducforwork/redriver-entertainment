// Chuyển động của trang. Luôn chạy, kể cả khi máy bật giảm chuyển động (kế hoạch yêu cầu mục 1.4); tắt script thì mọi thứ hiện sẵn.

// Kiểu hiện dần của từng khối. Thêm khối mới vào đây, không phải sửa view.
const reveals: [selector: string, effect: "up" | "left" | "right" | "zoom"][] = [
  ["main .section__head, .overview__lead, .overview__body, .meter__cell", "up"],
  [
    "main .card, .location-profile, .image-text > div, .related__title, .faq details, .cta-band .wrap > *, .article > :not(.prose), .spaces__item, .menu-board__item",
    "up",
  ],
  [".section > .wrap > .facts > div, .location > .media", "left"],
  [".location > div, .reviews__strip", "right"],
  [".board__cell, .partner-grid > li", "zoom"],
  [".home-heading, .mosaic > li, .news > li, .logos > li, .pillars__title, .story__step > *", "up"],
  [".history__nav, .tree > li, .leader-message > .media", "up"],
  [".news-card, .news-featured > *", "up"],
  [".job-filter, .job-table tbody tr, .careers-email .wrap > *, .job-page__head > *, .apply", "up"],
  [".contact-page__head > *, .contact-info, .contact-places > li, .contact-map", "up"],
];

export function initMotion(): void {
  if (switchedOff()) return;
  document.documentElement.classList.add("motion");
  initFuelLine();
  document.querySelectorAll<HTMLElement>(".meter__value").forEach(buildDrums);
  for (const [selector, effect] of reveals) {
    for (const element of document.querySelectorAll<HTMLElement>(selector)) element.dataset.anim = effect;
  }
  const watcher = new IntersectionObserver(
    (entries) => {
      // Các ô vào khung cùng lúc hiện lần lượt.
      entries
        .filter((entry) => entry.isIntersecting)
        .forEach((entry, order) => {
          const element = entry.target as HTMLElement;
          element.style.setProperty("--order", String(Math.min(order, 6)));
          element.classList.add("is-in");
          watcher.unobserve(element);
        });
    },
    { threshold: 0.15 },
  );
  for (const element of document.querySelectorAll("[data-reveal], [data-anim]")) watcher.observe(element);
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

// Vạch nhiên liệu trên cùng đầy dần theo phần trang đã đọc.
function initFuelLine(): void {
  const line = document.createElement("div");
  line.className = "fuel";
  line.setAttribute("aria-hidden", "true");
  document.body.append(line);
  const update = () => {
    const room = document.documentElement.scrollHeight - window.innerHeight;
    line.style.transform = `scaleX(${room > 0 ? Math.min(window.scrollY / room, 1) : 0})`;
  };
  window.addEventListener("scroll", update, { passive: true });
  window.addEventListener("resize", update);
  update();
}

// Mỗi chữ số thành một trống quay như mặt số cột bơm; trình đọc màn hình vẫn nhận nguyên giá trị.
function buildDrums(meter: HTMLElement): void {
  const value = meter.textContent?.trim() ?? "";
  const face = document.createElement("span");
  face.setAttribute("aria-hidden", "true");
  let position = 0;
  for (const character of value) {
    const cell = document.createElement("span");
    if (/\d/.test(character)) {
      cell.className = "drum";
      const reel = document.createElement("span");
      reel.className = "drum__reel";
      // Hai vòng 0–9 để số 0 cũng quay.
      reel.textContent = [..."01234567890123456789"].join("\n");
      reel.style.setProperty("--digit", String(10 + Number(character)));
      reel.style.setProperty("--position", String(position++));
      cell.append(reel);
    } else {
      cell.className = "drum-mark";
      cell.textContent = character;
    }
    face.append(cell);
  }
  const spoken = document.createElement("span");
  spoken.className = "visually-hidden";
  spoken.textContent = value;
  meter.setAttribute("aria-label", value);
  meter.replaceChildren(face, spoken);
}
