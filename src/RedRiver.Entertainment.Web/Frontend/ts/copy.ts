// Nút sao chép: chỉ hiện khi trình duyệt cho dùng clipboard; tắt script thì nút vẫn ẩn.
export function initCopy(): void {
  if (!navigator.clipboard) return;
  for (const button of document.querySelectorAll<HTMLButtonElement>("button[data-copy]")) {
    const status = button.parentElement?.querySelector<HTMLElement>("[role=status]");
    button.hidden = false;
    button.addEventListener("click", () => {
      void navigator.clipboard.writeText(button.dataset.copy ?? "").then(() => {
        if (!status) return;
        status.textContent = status.dataset.done ?? "";
        window.setTimeout(() => (status.textContent = ""), 4000);
      });
    });
  }
}
