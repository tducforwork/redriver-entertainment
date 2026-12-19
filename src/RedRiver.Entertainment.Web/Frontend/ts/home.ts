// Hành vi thân Trang chủ: câu chuyện đổi ảnh theo cuộn, nền tảng chọn theo rê chuột/focus, ô ảnh tự mở chữ trên
// thiết bị cảm ứng. Không có script thì ảnh đầu và mọi chữ hiện sẵn.

import { switchedOff } from "./motion";

export function initHome(): void {
  if (!document.body.classList.contains("home")) return;
  initHeroSlides();
  if (!("IntersectionObserver" in window)) return;
  initStory();
  initPillars();
  initTiles();
}

// Hero: đổi cảnh nền bằng fade mỗi vài giây; dừng khi tab ẩn. Một cảnh hoặc ?motion=off thì giữ cảnh đầu.
const SLIDE_MS = 6000;

function initHeroSlides(): void {
  const slides = [...document.querySelectorAll<HTMLElement>(".hero__slide")];
  if (slides.length < 2 || switchedOff()) return;
  let current = 0;
  let timer = 0;
  const show = (next: number) => {
    slides[current].classList.remove("is-active");
    current = next % slides.length;
    slides[current].classList.add("is-active");
  };
  const start = () => {
    window.clearInterval(timer);
    timer = window.setInterval(() => show(current + 1), SLIDE_MS);
  };
  document.addEventListener("visibilitychange", () => (document.hidden ? window.clearInterval(timer) : start()));
  start();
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
