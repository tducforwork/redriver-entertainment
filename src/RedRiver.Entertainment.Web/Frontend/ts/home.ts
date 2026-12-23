// Hành vi thân Trang chủ: câu chuyện đổi ảnh theo cuộn, nền tảng chọn theo rê chuột/focus, ô ảnh tự mở chữ trên
// thiết bị cảm ứng. Không có script thì ảnh đầu và mọi chữ hiện sẵn.

import { switchedOff } from "./motion";

export function initHome(): void {
  if (!document.body.classList.contains("home")) return;
  initHeroSlides();
  initVenues();
  if (!("IntersectionObserver" in window)) return;
  initStory();
  initPillars();
  initTiles();
}

// Hero: đổi cảnh nền bằng fade mỗi vài giây; dừng khi tab ẩn hoặc khách bấm tạm dừng. Cảnh sau chỉ tải khi đến lượt, tải
// xong mới đổi, ảnh lỗi thì bỏ qua. Không có cảnh nào khác hoặc ?motion=off thì giữ cảnh đầu và không hiện nút.
const SLIDE_MS = 6000;

function initHeroSlides(): void {
  const media = document.querySelector<HTMLElement>(".hero__media");
  const first = media?.querySelector<HTMLElement>(".hero__slide");
  const rest = media?.querySelector<HTMLTemplateElement>("[data-hero-slides]");
  const toggle = document.querySelector<HTMLButtonElement>(".hero__toggle");
  if (!media || !first || !rest || !toggle || switchedOff()) return;

  const waiting = [...rest.content.querySelectorAll<HTMLElement>(".hero__slide")];
  const slides = [first];
  let current = 0;
  let paused = false;
  let timer = 0;
  let turn = 0; // Tăng mỗi lần hẹn lại, để ảnh tải xong muộn không đổi cảnh khi khách đã tạm dừng.

  const loadNext = async (): Promise<void> => {
    for (let slide = waiting.shift(); slide; slide = waiting.shift()) {
      media.append(slide);
      try {
        await slide.querySelector("img")?.decode();
        slides.push(slide);
        return;
      } catch {
        slide.remove();
      }
    }
  };
  const advance = async (): Promise<void> => {
    const mine = turn;
    if (current === slides.length - 1) await loadNext();
    if (mine !== turn) return;
    if (slides.length > 1) {
      slides[current].classList.remove("is-active");
      current = (current + 1) % slides.length;
      slides[current].classList.add("is-active");
    }
    schedule();
  };
  const schedule = (): void => {
    turn += 1;
    window.clearTimeout(timer);
    if (!paused && !document.hidden) timer = window.setTimeout(() => void advance(), SLIDE_MS);
  };

  const pauseLabel = toggle.getAttribute("aria-label") ?? "";
  toggle.addEventListener("click", () => {
    paused = !paused;
    toggle.classList.toggle("is-paused", paused);
    toggle.setAttribute("aria-label", paused ? (toggle.dataset.playLabel ?? pauseLabel) : pauseLabel);
    schedule();
  });
  toggle.hidden = false;
  document.addEventListener("visibilitychange", schedule);
  if (document.readyState === "complete") schedule();
  else window.addEventListener("load", schedule, { once: true });
}

// Không gian & Dịch vụ: rê chuột hoặc focus vào cột nào thì cả khung hiện ảnh của không gian đó.
function initVenues(): void {
  const items = [...document.querySelectorAll<HTMLElement>(".venues__list > li")];
  const choose = (item: HTMLElement) => items.forEach((other) => other.classList.toggle("is-active", other === item));
  for (const item of items) {
    item.addEventListener("mouseenter", () => choose(item));
    item.addEventListener("focusin", () => choose(item));
  }
}

// Câu chuyện: ảnh của bước đang ở giữa màn hình hiện ra.
function initStory(): void {
  const frames = [...document.querySelectorAll<HTMLElement>(".story__frame")];
  if (frames.length < 2) return;
  const stepper = new IntersectionObserver(
    (entries) => {
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        const index = Number((entry.target as HTMLElement).dataset.step);
        frames.forEach((frame, position) => frame.classList.toggle("is-active", position === index));
      }
    },
    { rootMargin: "-50% 0px -50% 0px" },
  );
  document.querySelectorAll(".story__step").forEach((step) => stepper.observe(step));
}

// Nền tảng: rê chuột vào chữ hoặc focus để chọn; màn hình cảm ứng chọn mục ở giữa màn hình.
function initPillars(): void {
  const items = [...document.querySelectorAll<HTMLElement>(".pillars__list > li")];
  if (items.length === 0) return;
  const choose = (item: HTMLElement) => items.forEach((other) => other.classList.toggle("is-active", other === item));
  const touchOnly = window.matchMedia("(hover: none)");
  const watcher = new IntersectionObserver(
    (entries) => {
      for (const entry of entries) {
        if (entry.isIntersecting && touchOnly.matches) choose(entry.target as HTMLElement);
      }
    },
    { rootMargin: "-48% 0px -48% 0px" },
  );
  for (const item of items) {
    // Chỉ phần chữ kích hoạt khi rê chuột, vì ảnh của mọi mục nằm chồng lên nhau.
    item.querySelector(".pillar__copy")?.addEventListener("mouseenter", () => choose(item));
    item.querySelector(".pillar")?.addEventListener("focus", () => choose(item));
    watcher.observe(item);
  }
}

// Không có hover: ô nằm giữa màn hình tự mở chữ giải thích; chạm vẫn mở trang ngay.
function initTiles(): void {
  const noHover = window.matchMedia("(hover: none), (max-width: 63.99rem)");
  const centred = new IntersectionObserver(
    (entries) => {
      for (const entry of entries) {
        entry.target.classList.toggle("is-centre", noHover.matches && entry.isIntersecting);
      }
    },
    { rootMargin: "-35% 0px -35% 0px" },
  );
  const watch = () => {
    centred.disconnect();
    document.querySelectorAll(".tile").forEach((tile) => {
      tile.classList.remove("is-centre");
      centred.observe(tile);
    });
  };
  noHover.addEventListener("change", watch);
  watch();
}
