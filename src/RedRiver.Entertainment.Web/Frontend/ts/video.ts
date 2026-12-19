// YouTube chỉ được nạp khi người xem bấm; trước đó là ảnh đại diện và liên kết thường.
export function initVideos(): void {
  for (const link of document.querySelectorAll<HTMLAnchorElement>("a[data-youtube]")) {
    link.addEventListener("click", (event) => {
      event.preventDefault();
      const frame = document.createElement("iframe");
      frame.className = "video video--playing";
      frame.src = `https://www.youtube-nocookie.com/embed/${encodeURIComponent(link.dataset.youtube ?? "")}?autoplay=1`;
      frame.title = link.dataset.title ?? "YouTube";
      frame.allow = "autoplay; encrypted-media; picture-in-picture";
      frame.allowFullscreen = true;
      link.replaceWith(frame);
      frame.focus();
    });
  }
}
