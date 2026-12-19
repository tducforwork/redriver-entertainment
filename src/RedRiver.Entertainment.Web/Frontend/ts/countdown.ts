// Đồng hồ đếm ngược đến giờ bắt đầu sự kiện (kế hoạch website 2.5).
// Chỉ hiện khi sự kiện còn ở tương lai; tới giờ bắt đầu thì tự ẩn, không đứng ở 00:00:00 như website cũ.
// Markup để sẵn [hidden]: không có JS thì người xem chỉ thấy ngày giờ ở khối thông tin.
export type CountdownParts = { days: number; hours: number; minutes: number };

const MINUTE = 60_000;

export function countdownParts(startIso: string, now: Date): CountdownParts | null {
  const start = Date.parse(startIso);
  if (Number.isNaN(start)) return null;
  const left = start - now.getTime();
  if (left <= 0) return null;
  // Làm tròn lên: phút cuối hiện 1 phút, không hiện 00/00/00 trước giờ bắt đầu.
  const totalMinutes = Math.ceil(left / MINUTE);
  return {
    days: Math.floor(totalMinutes / 1440),
    hours: Math.floor((totalMinutes % 1440) / 60),
    minutes: totalMinutes % 60,
  };
}

// Thời gian tới lần đổi số gần nhất (mốc phút tính từ giờ bắt đầu), để đồng hồ ẩn đúng giờ bắt đầu.
export function nextTickDelay(starts: string[], now: Date): number | null {
  const delays = starts
    .map((start) => Date.parse(start) - now.getTime())
    .filter((left) => left > 0)
    .map((left) => left % MINUTE || MINUTE);
  return delays.length ? Math.min(...delays) : null;
}

function render(node: HTMLElement): void {
  const parts = countdownParts(node.dataset.countdownStart ?? "", new Date());
  node.hidden = parts === null;
  if (!parts) return;
  for (const unit of ["days", "hours", "minutes"] as const) {
    const value = node.querySelector<HTMLElement>(`[data-countdown-${unit}]`);
    if (value) value.textContent = String(parts[unit]).padStart(2, "0");
  }
}

export function initCountdowns(): void {
  const nodes = [...document.querySelectorAll<HTMLElement>("[data-countdown-start]")];
  if (!nodes.length) return;
  const starts = nodes.map((node) => node.dataset.countdownStart ?? "");
  const tick = () => {
    nodes.forEach(render);
    const delay = nextTickDelay(starts, new Date());
    if (delay !== null) window.setTimeout(tick, delay);
  };
  tick();
}
