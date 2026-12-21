// Bản đồ Google hiện sẵn trong trang; script chỉ thêm ô chọn để đổi địa điểm.
export function initMap(): void {
  const map = document.querySelector<HTMLElement>("[data-map]");
  const place = map?.querySelector("select");
  const frame = map?.querySelector<HTMLIFrameElement>("iframe");
  const bar = map?.querySelector<HTMLElement>("[data-map-bar]");
  if (!map || !place || !frame || !bar) return;
  bar.hidden = false;
  place.addEventListener("change", () => {
    frame.src = place.value;
    frame.title = `${map.dataset.title ?? ""}: ${place.selectedOptions[0]?.text ?? ""}`;
  });
}

// Bản đồ nhúng chỉ được gắn vào trang khi người dùng nhấn nút; trước đó trang không gọi máy chủ bản đồ nào.
export function initMapOnDemand(): void {
  const button = document.querySelector<HTMLButtonElement>("[data-map-load]");
  const target = button ? document.getElementById(button.getAttribute("aria-controls") ?? "") : null;
  const source = target?.dataset.src;
  if (!button || !target || !source) return;
  let address: URL;
  try {
    address = new URL(source);
  } catch {
    return;
  }
  if (address.protocol !== "https:" || !["www.google.com", "maps.google.com"].includes(address.hostname)) return;
  button.hidden = false;
  button.addEventListener("click", () => {
    const frame = document.createElement("iframe");
    frame.className = "contact-map__frame";
    frame.src = address.href;
    frame.title = target.dataset.title ?? "";
    frame.loading = "lazy";
    frame.referrerPolicy = "no-referrer-when-downgrade";
    target.replaceChildren(frame);
    target.hidden = false;
    button.hidden = true;
    target.focus();
  });
}
