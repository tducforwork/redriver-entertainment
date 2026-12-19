// Mega menu: mở bằng nhấn hoặc bàn phím; Escape, nhấn vùng tối và rời header đều đóng bảng.
export function initMegaMenu(): void {
  const bar = document.querySelector<HTMLElement>(".bar");
  const veil = document.querySelector<HTMLElement>(".veil");
  if (!bar || !veil) return;
  const triggers = [...bar.querySelectorAll<HTMLButtonElement>("[data-mega]")];
  const panelOf = (button: HTMLButtonElement) => document.getElementById(button.getAttribute("aria-controls") ?? "");

  const showPreview = (panel: HTMLElement, item: HTMLElement) => {
    const image = panel.querySelector<HTMLImageElement>(".mega__feature img");
    const title = panel.querySelector<HTMLElement>(".mega__feature strong");
    if (title) title.textContent = item.textContent?.trim() ?? "";
    if (!image) return;
    image.hidden = !item.dataset.preview;
    if (item.dataset.preview) image.src = item.dataset.preview;
  };

  const close = (returnFocus: boolean) => {
    for (const button of triggers) {
      if (button.getAttribute("aria-expanded") !== "true") continue;
      button.setAttribute("aria-expanded", "false");
      const panel = panelOf(button);
      if (panel) panel.hidden = true;
      if (returnFocus) button.focus();
    }
    bar.classList.remove("is-open");
    veil.hidden = true;
  };

  const open = (button: HTMLButtonElement) => {
    close(false);
    const panel = panelOf(button);
    if (!panel) return;
    button.setAttribute("aria-expanded", "true");
    panel.hidden = false;
    bar.classList.add("is-open");
    veil.hidden = false;
    const first = panel.querySelector<HTMLElement>("li a");
    if (first) showPreview(panel, first);
  };

  for (const button of triggers) {
    button.addEventListener("click", () => {
      if (button.getAttribute("aria-expanded") === "true") close(false);
      else open(button);
    });
    const panel = panelOf(button);
    if (!panel) continue;
    for (const item of panel.querySelectorAll<HTMLElement>("li a")) {
      item.addEventListener("mouseenter", () => showPreview(panel, item));
      item.addEventListener("focus", () => showPreview(panel, item));
      item.addEventListener("click", () => close(false));
    }
  }

  veil.addEventListener("click", () => close(false));
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") close(true);
  });
  bar.addEventListener("focusout", (event) => {
    if (event.relatedTarget instanceof Node && !bar.contains(event.relatedTarget)) close(false);
  });
  window.matchMedia("(min-width: 75rem)").addEventListener("change", (event) => {
    if (!event.matches) close(false);
  });
}
