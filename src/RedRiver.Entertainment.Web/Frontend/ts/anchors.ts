// Cuộn mượt tới neo trong cùng trang. Trình duyệt bỏ qua scroll-behavior: smooth khi máy tắt hiệu ứng động,
// nên script tự cuộn (animation luôn chạy, kế hoạch yêu cầu mục 1.4). Tắt script hoặc ?motion=off thì nhảy như thường.
import { hashId } from "./hash";
import { switchedOff } from "./motion";

export function initAnchors(): void {
  if (switchedOff()) return;
  let frame = 0;
  const stop = () => window.cancelAnimationFrame(frame);
  // Người dùng tự cuộn hoặc bấm phím thì dừng ngay.
  for (const type of ["wheel", "touchstart", "mousedown", "keydown"]) {
    window.addEventListener(type, stop, { passive: true });
  }

  document.addEventListener("click", (event) => {
    if (event.defaultPrevented || event.button !== 0) return;
    if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
    const link = event.target instanceof Element ? event.target.closest("a") : null;
    if (!link || link.target === "_blank" || !link.hash || link.classList.contains("skip-link")) return;
    if (link.origin !== location.origin || link.pathname !== location.pathname || link.search !== location.search)
      return;
    const target = document.getElementById(hashId(link.hash));
    if (!target) return;
    event.preventDefault();
    if (link.hash !== location.hash) history.pushState(null, "", link.hash);
    if (!target.hasAttribute("tabindex")) target.setAttribute("tabindex", "-1");
    target.focus({ preventScroll: true });

    stop();
    const from = window.scrollY;
    // Tính lại mỗi khung hình: ảnh tải muộn có thể đẩy đích đi.
    const destination = () => {
      const root = document.documentElement;
      const padding = parseFloat(getComputedStyle(root).scrollPaddingTop) || 0;
      // Đích đang hiện dần còn dịch bằng translate: trừ đi để không dừng lệch khi hiệu ứng chạy xong.
      const shift = parseFloat(getComputedStyle(target).translate.split(" ")[1] ?? "") || 0;
      const top = target.getBoundingClientRect().top - shift + window.scrollY - padding;
      return Math.max(0, Math.min(top, root.scrollHeight - window.innerHeight));
    };
    const duration = Math.min(1000, 450 + Math.abs(destination() - from) / 8);
    let start: number | null = null;
    const step = (now: number) => {
      start ??= now;
      const progress = Math.min(1, (now - start) / duration);
      const eased = progress < 0.5 ? 4 * progress ** 3 : 1 - (-2 * progress + 2) ** 3 / 2;
      window.scrollTo({ top: from + (destination() - from) * eased, behavior: "instant" });
      if (progress < 1) frame = window.requestAnimationFrame(step);
    };
    frame = window.requestAnimationFrame(step);
  });
}
