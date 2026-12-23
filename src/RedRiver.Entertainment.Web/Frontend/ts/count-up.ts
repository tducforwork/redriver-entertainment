// Con số ở Trang chủ và Giới thiệu đếm từ 0 lên khi cuộn tới, một lần. Trình đọc màn hình luôn nhận giá trị thật; không có script thì số hiện sẵn.
import { switchedOff } from "./motion";

const DURATION_MS = 1600;

/** Chữ hiện ở một thời điểm (progress 0–1): chỉ số đứng đầu thay đổi, giữ dấu phân nhóm và phần đi kèm như "60+". */
export function countText(text: string, progress: number): string {
  const digits = /^\d(?:[\d., ]*\d)?/.exec(text)?.[0];
  if (!digits || progress >= 1) return text;
  const separator = /\D/.exec(digits)?.[0] ?? "";
  if (separator && !/^\d{1,3}(?:[., ]\d{3})+$/.test(digits)) return text; // Số thập phân hoặc khoảng số: để nguyên.
  const value = String(Math.round(Number(digits.replace(/\D/g, "")) * progress));
  return text.replace(digits, value.replace(/\B(?=(?:\d{3})+$)/g, separator));
}

export function initCountUp(): void {
  if (switchedOff() || !("IntersectionObserver" in window)) return;
  const watcher = new IntersectionObserver(
    (entries) => {
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        watcher.unobserve(entry.target);
        run(entry.target as HTMLElement);
      }
    },
    { threshold: 1 },
  );
  // Form liên hệ cũng có data-count (bộ đếm ký tự), nên chỉ lấy trong khối con số.
  document.querySelectorAll<HTMLElement>(".home-stats [data-count]").forEach((figure) => {
    const text = figure.textContent?.trim() ?? "";
    // Giữ nguyên bề rộng của số cuối để cột bên cạnh không xê dịch khi đếm.
    figure.style.display = "inline-block";
    figure.style.minWidth = `${figure.getBoundingClientRect().width}px`;
    const face = document.createElement("span");
    face.setAttribute("aria-hidden", "true");
    face.textContent = countText(text, 0);
    const spoken = document.createElement("span");
    spoken.className = "visually-hidden";
    spoken.textContent = text;
    figure.dataset.count = text;
    figure.replaceChildren(face, spoken);
    watcher.observe(figure);
  });
}

function run(figure: HTMLElement): void {
  const face = figure.firstElementChild;
  const text = figure.dataset.count ?? "";
  if (!face) return;
  const start = performance.now();
  const step = (now: number) => {
    const elapsed = Math.min(Math.max(now - start, 0) / DURATION_MS, 1);
    face.textContent = countText(text, 1 - (1 - elapsed) ** 3);
    if (elapsed < 1) requestAnimationFrame(step);
  };
  requestAnimationFrame(step);
}
