// Đo tương phản chữ nằm trên ảnh hero. axe-core không đo được phần này (đánh dấu "chưa xác định"), nên ẩn chữ, chụp ảnh nền
// sau từng dòng chữ và tính tỉ lệ tương phản (WCAG 1.4.3) trên từng điểm ảnh; lấy phân vị thứ 5 thấp nhất để loại vài điểm
// sáng nhỏ. Trả về danh sách dòng chữ không đạt. `roots` là các khối chữ cần đo.
export async function heroContrastFailures(page, label, roots = [".hero__text", ".page-hero__text"]) {
  const failures = [];
  const items = await page.evaluate(
    (selector) =>
      [...document.querySelectorAll(selector)].flatMap((root) =>
        [...root.querySelectorAll("*")]
          .filter((el) => [...el.childNodes].some((n) => n.nodeType === 3 && n.textContent.trim()))
          .map((el) => {
            const r = el.getBoundingClientRect();
            const s = getComputedStyle(el);
            const m = s.color.match(/[\d.]+/g).map(Number);
            return {
              text: el.textContent.trim().slice(0, 30),
              rect: { x: r.x + scrollX, y: r.y + scrollY, width: r.width, height: r.height },
              rgb: m.slice(0, 3),
              alpha: m[3] ?? 1,
              large: parseFloat(s.fontSize) >= 24 || (parseFloat(s.fontSize) >= 18.66 && Number(s.fontWeight) >= 700),
            };
          })
          .filter((i) => i.rect.width > 4 && i.rect.height > 4),
      ),
    roots.join(", "),
  );
  const hideText = await page.addStyleTag({
    content: `${roots.map((root) => `${root} *`).join(", ")} { color: transparent !important; text-shadow: none !important; border-color: transparent !important; text-decoration-color: transparent !important; }`,
  });
  for (const item of items) {
    const png = await page.screenshot({ clip: item.rect, fullPage: true });
    const ratio = await page.evaluate(
      async ({ b64, rgb, alpha }) => {
        const img = new Image();
        img.src = `data:image/png;base64,${b64}`;
        await img.decode();
        const canvas = new OffscreenCanvas(img.width, img.height);
        const ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0);
        const data = ctx.getImageData(0, 0, img.width, img.height).data;
        const lin = (v) => ((v /= 255) <= 0.03928 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4);
        const lum = (r, g, b) => 0.2126 * lin(r) + 0.7152 * lin(g) + 0.0722 * lin(b);
        const ratios = [];
        for (let i = 0; i < data.length; i += 4) {
          const bg = [data[i], data[i + 1], data[i + 2]];
          const fg = rgb.map((c, k) => alpha * c + (1 - alpha) * bg[k]);
          const [a, b] = [lum(...fg), lum(...bg)];
          ratios.push((Math.max(a, b) + 0.05) / (Math.min(a, b) + 0.05));
        }
        ratios.sort((x, y) => x - y);
        return ratios[Math.floor(ratios.length * 0.05)];
      },
      { b64: png.toString("base64"), rgb: item.rgb, alpha: item.alpha },
    );
    const need = item.large ? 3 : 4.5;
    if (ratio < need) failures.push(`${label} "${item.text}": ${ratio.toFixed(2)} < ${need}`);
  }
  await hideText.evaluate((style) => style.remove());
  return failures;
}
