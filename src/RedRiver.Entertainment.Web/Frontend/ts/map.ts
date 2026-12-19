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
