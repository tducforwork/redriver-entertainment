// Menu phủ: dialog gốc giữ focus bên trong; khóa cuộn nền và trả focus về nút đã mở.
export function initDrawer(): void {
  const drawer = document.querySelector<HTMLDialogElement>(".drawer");
  const opener = document.querySelector<HTMLButtonElement>(".bar .menu-button--js");
  if (!drawer || !opener) return;
  opener.addEventListener("click", () => {
    drawer.showModal();
    document.body.classList.add("is-locked");
  });
  // Đóng do bấm link: không trả focus về nút Menu, vì focus đó hủy lượt cuộn tới neo cùng trang (#smart-parking).
  let closedByLink = false;
  drawer.querySelector("[data-close]")?.addEventListener("click", () => drawer.close());
  drawer.addEventListener("click", (event) => {
    if (!(event.target instanceof Element) || !event.target.closest("a")) return;
    closedByLink = true;
    drawer.close();
  });
  drawer.addEventListener("close", () => {
    document.body.classList.remove("is-locked");
    if (!closedByLink) opener.focus();
    closedByLink = false;
  });
  window.matchMedia("(min-width: 75rem)").addEventListener("change", (event) => {
    if (event.matches && drawer.open) drawer.close();
  });
}
