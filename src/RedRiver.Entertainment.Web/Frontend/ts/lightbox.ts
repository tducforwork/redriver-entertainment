// Thư viện ảnh: không có script thì mỗi ô là liên kết tới ảnh lớn; có script thì mở trong dialog gốc.
import { swipeStep } from "./swipe";

export function initGalleries(): void {
  for (const gallery of document.querySelectorAll<HTMLElement>("[data-gallery]")) {
    const items = [...gallery.querySelectorAll<HTMLAnchorElement>("a[data-lightbox]")];
    if (items.length) setUp(gallery, items);
  }
}

function setUp(gallery: HTMLElement, items: HTMLAnchorElement[]): void {
  const dialog = document.createElement("dialog");
  dialog.className = "lightbox";
  dialog.setAttribute("aria-label", gallery.dataset.label ?? "");
  const button = (label: string) => {
    const element = document.createElement("button");
    element.type = "button";
    element.className = "btn btn--secondary";
    element.textContent = label;
    return element;
  };
  const close = button(gallery.dataset.close ?? "");
  const previous = button(gallery.dataset.previous ?? "");
  const next = button(gallery.dataset.next ?? "");
  const image = document.createElement("img");
  const caption = document.createElement("p");
  caption.setAttribute("aria-live", "polite");
  const nav = document.createElement("div");
  nav.className = "lightbox__nav";
  nav.append(previous, next);
  nav.hidden = items.length < 2;
  dialog.append(close, image, caption, nav);
  document.body.append(dialog);

  let index = 0;
  const show = (position: number) => {
    index = (position + items.length) % items.length;
    const item = items[index];
    if (!item) return;
    const text = item.dataset.caption ?? "";
    image.src = item.href;
    image.alt = item.querySelector("img")?.alt || text;
    caption.textContent = `${text} (${index + 1}/${items.length})`.trim();
  };

  items.forEach((item, position) =>
    item.addEventListener("click", (event) => {
      event.preventDefault();
      show(position);
      dialog.showModal();
      document.body.classList.add("is-locked");
    }),
  );
  close.addEventListener("click", () => dialog.close());
  previous.addEventListener("click", () => show(index - 1));
  next.addEventListener("click", () => show(index + 1));
  dialog.addEventListener("keydown", (event) => {
    if (event.key !== "ArrowLeft" && event.key !== "ArrowRight") return;
    event.preventDefault();
    show(index + (event.key === "ArrowLeft" ? -1 : 1));
  });
  let start: { x: number; y: number } | null = null;
  image.addEventListener("pointerdown", (event) => {
    start = event.pointerType === "touch" ? { x: event.clientX, y: event.clientY } : null;
  });
  image.addEventListener("pointerup", (event) => {
    if (!start || items.length < 2) return;
    const step = swipeStep(event.clientX - start.x, event.clientY - start.y, window.visualViewport?.scale ?? 1);
    start = null;
    if (step) show(index + step);
  });
  dialog.addEventListener("click", (event) => {
    if (event.target === dialog) dialog.close();
  });
  dialog.addEventListener("close", () => {
    document.body.classList.remove("is-locked");
    items[index]?.focus();
  });
}
