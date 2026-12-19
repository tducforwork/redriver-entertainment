// Header thu gọn khi cuộn. Trang bên trong dùng hai ngưỡng để việc đổi chiều cao không gây giật.
export function initHeader(): void {
  const bar = document.querySelector<HTMLElement>(".bar");
  if (!bar) return;
  const overlay = document.body.matches(".home, .has-hero");
  const update = () => {
    const solid = bar.classList.contains("is-solid");
    bar.classList.toggle("is-solid", overlay ? window.scrollY > 48 : window.scrollY > (solid ? 10 : 96));
  };
  window.addEventListener("scroll", update, { passive: true });
  update();
}
