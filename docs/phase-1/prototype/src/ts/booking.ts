// Form giữ chỗ (kế hoạch website 3.5): nút −/+ và ô số cho từng hạng, tạm tính hiện ngay, chặn quá số vé tối đa mỗi đơn.
// Máy chủ vẫn kiểm lại số vé còn khi gửi (Phase 9); phần này chỉ giúp khách thấy lỗi sớm.
// Bộ mẫu không gửi dữ liệu: nút gửi chuyển sang trạng thái mô phỏng (?state=) hoặc trang xác nhận.
export type BookingLine = { price: number; qty: number | string };
export type BookingResult = { total: number; count: number; error: "over-max" | "invalid-qty" | null };

// Ô trống là 0 vé; số âm, số lẻ hoặc chữ là giá trị sai (null) và phải báo cho khách, không lặng lẽ bỏ qua.
function quantity(value: number | string): number | null {
  const number = Number(value);
  return Number.isInteger(number) && number >= 0 ? number : null;
}

// Nút −/+ luôn đưa về số nguyên kế tiếp trong khoảng 0–max, kể cả khi ô đang có số lẻ.
export function stepQuantity(value: number | string, step: number, max: number): number {
  const current = Number(value) || 0;
  const next = step > 0 ? Math.floor(current) + 1 : Math.ceil(current) - 1;
  return Math.max(0, Math.min(max, next));
}

export function bookingTotal(lines: BookingLine[], max: number): BookingResult {
  let total = 0;
  let count = 0;
  let invalid = false;
  for (const line of lines) {
    const parsed = quantity(line.qty);
    if (parsed === null) invalid = true;
    const qty = parsed ?? 0;
    count += qty;
    total += qty * line.price;
  }
  return { total, count, error: invalid ? "invalid-qty" : count > max ? "over-max" : null };
}

export function formatMoney(value: number, lang: string): string {
  return lang === "en" ? `VND ${value.toLocaleString("en-US")}` : `${value.toLocaleString("vi-VN")}đ`;
}

// Giá trị điền sẵn để xem từng trạng thái của form trong bộ mẫu.
const PRESETS: Record<string, number[]> = {
  "form-errors": [0, 0],
  "form-over-max": [8, 3],
  "form-tier-soldout": [2, 0],
  "form-sending": [2, 1],
  "form-save-error": [2, 1],
  "form-rate-limit": [2, 1],
};

// Đang gửi hoặc bị giới hạn tần suất: không gửi lại, kể cả khi nhấn Enter trong ô nhập.
const LOCKED = ["form-sending", "form-rate-limit"];

export function initBooking(): void {
  const form = document.querySelector<HTMLFormElement>("form[data-booking]");
  if (!form) return;
  const max = Number(form.dataset.max ?? "10");
  const rows = [...form.querySelectorAll<HTMLElement>(".booking-line[data-price]")];
  const inputs = rows.map((row) => row.querySelector<HTMLInputElement>("input[type=number]"));
  const state = new URLSearchParams(location.search).get("state") ?? "";
  const lang = () => document.documentElement.lang;

  const locked = LOCKED.includes(state);
  const submit = form.querySelector<HTMLButtonElement>("button[type=submit]");
  if (submit) submit.disabled = locked;

  PRESETS[state]?.forEach((value, index) => {
    const input = inputs[index];
    if (input && !input.disabled) input.value = String(value);
  });

  const render = () => {
    const lines = rows.map((row, index) => ({
      price: Number(row.dataset.price),
      qty: inputs[index]?.validity.badInput ? Number.NaN : (inputs[index]?.value ?? 0),
    }));
    const result = bookingTotal(lines, max);
    const total = form.querySelector("[data-booking-total]");
    if (total) total.textContent = formatMoney(result.total, lang());
    const count = form.querySelector("[data-booking-count]");
    if (count) count.textContent = String(result.count);
    const over = form.querySelector<HTMLElement>("[data-booking-over]");
    if (over) over.hidden = result.error !== "over-max";
    const invalid = form.querySelector<HTMLElement>("[data-booking-invalid]");
    if (invalid) invalid.hidden = result.error !== "invalid-qty";
    const none = form.querySelector<HTMLElement>("[data-booking-none]");
    if (none) none.hidden = state !== "form-errors" || result.count > 0;
    for (const [index, input] of inputs.entries()) {
      if (!input) continue;
      const qty = Number(input.value) || 0;
      const wrong =
        (result.error === "invalid-qty" && quantity(lines[index].qty) === null) ||
        (result.error === "over-max" && qty > 0) ||
        (state === "form-errors" && result.count === 0 && index === 0);
      if (wrong) input.setAttribute("aria-invalid", "true");
      else input.removeAttribute("aria-invalid");
      const [less, more] = rows[index].querySelectorAll<HTMLButtonElement>(".stepper button");
      if (less) less.disabled = input.disabled || qty <= 0;
      if (more) more.disabled = input.disabled || result.count >= max;
    }
    return result;
  };

  rows.forEach((row, index) => {
    const input = inputs[index];
    if (!input) return;
    row.querySelectorAll<HTMLButtonElement>(".stepper button").forEach((button) => {
      button.addEventListener("click", () => {
        input.value = String(stepQuantity(input.value, Number(button.dataset.step), max));
        render();
      });
    });
    input.addEventListener("input", render);
  });

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    if (locked) return;
    const result = render();
    if (result.error === "invalid-qty") {
      form.querySelector<HTMLInputElement>(".booking-line input[aria-invalid=true]")?.focus();
      return;
    }
    const required = [...form.querySelectorAll<HTMLInputElement>("[required]")];
    const missing = result.count === 0 || result.error !== null || required.some((field) => !field.validity.valid);
    const url = new URL(missing ? location.href : "xac-nhan-don.html", location.href);
    url.search = "";
    if (missing) url.searchParams.set("state", result.error ? "form-over-max" : "form-errors");
    if (lang() === "en") url.searchParams.set("lang", "en");
    url.hash = missing ? "dat-ve" : "";
    location.href = url.toString();
  });

  document.addEventListener("rr:language", () => render());
  render();
}
