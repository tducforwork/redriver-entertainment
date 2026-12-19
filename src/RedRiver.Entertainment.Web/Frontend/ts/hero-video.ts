// Video mở đầu Trang chủ: chỉ tải khi khách không bật giảm chuyển động. Không tải được thì giữ ảnh chờ.
import { switchedOff } from "./motion";

export function heroVideoAllowed(reducedMotion: boolean, off: boolean): boolean {
  return !reducedMotion && !off;
}

export function initHeroVideo(): void {
  const holder = document.querySelector<HTMLElement>("[data-hero-video]");
  const source = holder?.dataset.heroVideo;
  const reduced = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (!holder || !source || !heroVideoAllowed(reduced, switchedOff())) return;
  const video = document.createElement("video");
  video.className = "hero__video";
  video.muted = true;
  video.loop = true;
  video.autoplay = true;
  video.playsInline = true;
  video.addEventListener("error", () => video.remove());
  video.src = source;
  holder.append(video);
}
