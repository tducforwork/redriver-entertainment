// Form đặt vé: tổng tạm tính, kiểm tra tại trường theo cùng quy tắc máy chủ, gửi JSON tới endpoint của sự kiện, chống
// nhấn hai lần. Không có script thì form gửi thẳng bằng POST thường và máy chủ chuyển về trang sự kiện.
type Errors = Record<string, string>;
type Reply = { ok?: boolean; code?: string; redirect?: string; errors?: Errors; tierId?: number } | null;
type Field = HTMLInputElement | HTMLTextAreaElement;

const emailShape = /^[^@\s<>()[\],;:"\\]+@[^@\s<>()[\],;:"\\]+\.[^@\s<>()[\],;:"\\.]+$/;
const phoneShape = /^\+?[0-9 ().-]+$/;

/** Tổng tạm tính: bỏ dòng số lượng 0 hoặc không hợp lệ; giá 0 vẫn hợp lệ. */
export function subtotal(lines: { price: number; quantity: number }[]): number {
  let total = 0;
  for (const { price, quantity } of lines) {
    if (Number.isInteger(quantity) && quantity > 0 && Number.isFinite(price) && price >= 0) total += price * quantity;
  }
  return total;
}

/** Quy tắc tại trường, trùng máy chủ (BookingForm). maxPerBooking tính trên tổng số vé. */
export function checkBooking(
  values: { name: string; phone: string; email: string; note: string; consent: boolean; quantities: number[] },
  maxPerBooking: number,
): Errors {
  const errors: Errors = {};
  if (!values.name) errors.name = "required";
  else if (values.name.length > 100) errors.name = "long";
  const digits = values.phone.replace(/[^0-9]/g, "").length;
  if (!values.phone) errors.phone = "required";
  else if (!phoneShape.test(values.phone)) errors.phone = "format";
  else if (digits < 8) errors.phone = "short";
  else if (digits > 15) errors.phone = "long";
  if (!values.email) errors.email = "required";
  else if (!emailShape.test(values.email)) errors.email = "format";
  if (values.note.length > 1000) errors.note = "long";
  if (!values.consent) errors.consent = "required";
  const total = values.quantities.reduce((sum, quantity) => sum + (quantity > 0 ? quantity : 0), 0);
  if (values.quantities.some((quantity) => !Number.isInteger(quantity) || quantity < 0)) errors.tickets = "range";
  else if (total === 0) errors.tickets = "required";
  else if (total > maxPerBooking) errors.tickets = "range";
  return errors;
}

const fieldNames = ["name", "phone", "email", "note", "consent", "tickets"];

export function initBooking(): void {
  const root = document.querySelector<HTMLElement>("[data-booking]");
  const form = root?.querySelector("form");
  const status = root?.querySelector<HTMLElement>("[data-status]");
  const button = form?.querySelector<HTMLButtonElement>("button[type=submit]");
  if (!root || !form || !status || !button) return;
  const messages = JSON.parse(root.dataset.messages ?? "{}") as Record<string, string>;
  const max = Number(root.dataset.max ?? "10");
  const locale = root.dataset.locale ?? "vi-VN";
  const unit = root.dataset.unit ?? "";
  const prefix = root.dataset.prefix ?? "";
  const field = (name: string): Field => form.elements.namedItem(name) as Field;
  const quantities = (): HTMLInputElement[] => Array.from(form.querySelectorAll<HTMLInputElement>("input[data-price]"));
  const label = button.textContent ?? "";
  const totalOutput = root.querySelector<HTMLElement>("[data-total]");
  form.noValidate = true;

  const money = (value: number): string => `${prefix}${new Intl.NumberFormat(locale).format(value)}${unit}`;
  const recount = (): void => {
    if (totalOutput)
      totalOutput.textContent = money(
        subtotal(quantities().map((input) => ({ price: Number(input.dataset.price), quantity: Number(input.value) }))),
      );
  };

  const values = () => ({
    name: field("name").value.trim(),
    phone: field("phone").value.trim(),
    email: field("email").value.trim(),
    note: field("note").value.trim(),
    consent: (field("consent") as HTMLInputElement).checked,
    quantities: quantities().map((input) => (input.value.trim() === "" ? 0 : Number(input.value))),
  });

  const mark = (name: string, code: string | undefined): void => {
    const error = document.getElementById(`booking-${name}-error`);
    if (!error) return;
    error.textContent = code ? (messages[`${name}.${code}`] ?? messages[`${name}.required`] ?? "") : "";
    const input = name === "tickets" ? quantities()[0] : (form.elements.namedItem(name) as Field | null);
    if (!input) return;
    if (code) {
      input.setAttribute("aria-invalid", "true");
      input.setAttribute("aria-describedby", error.id);
    } else {
      input.removeAttribute("aria-invalid");
      input.removeAttribute("aria-describedby");
    }
  };

  const show = (code: string, errors: Errors = {}): void => {
    const ok = code === "success";
    status.classList.toggle("contact-status--ok", ok);
    status.classList.toggle("contact-status--error", !ok);
    const text = status.querySelector("p");
    if (text) text.textContent = messages[`msg.${code}`] ?? messages["msg.request"] ?? "";
    status.querySelector("ul")?.replaceChildren(
      ...Object.entries(errors)
        .filter(([name]) => fieldNames.includes(name))
        .map(([name, error]) => {
          const line = document.createElement("li");
          line.textContent = messages[`${name}.${error}`] ?? messages[`${name}.required`] ?? "";
          return line;
        }),
    );
    status.hidden = false;
    status.focus();
  };

  const clear = (): void => {
    recount();
    const errors = checkBooking(values(), max);
    for (const name of fieldNames) {
      const input = name === "tickets" ? quantities()[0] : (form.elements.namedItem(name) as Field | null);
      if (input?.getAttribute("aria-invalid") && !errors[name]) mark(name, undefined);
    }
  };
  form.addEventListener("input", clear);
  form.addEventListener("change", clear);
  recount();

  const send = async (): Promise<void> => {
    // Lấy dữ liệu trước khi khóa nút; khóa để không gửi lặp. Mã gửi (key) giữ nguyên khi gửi lại nên không tạo đơn trùng.
    const body = new FormData(form);
    button.disabled = true;
    button.classList.add("is-busy");
    button.textContent = messages.sending ?? label;
    status.hidden = true;
    let code = "network";
    let errors: Errors = {};
    try {
      const response = await fetch(form.action, { method: "POST", body, headers: { Accept: "application/json" } });
      const reply = (await response.json().catch(() => null)) as Reply;
      if (response.ok && reply?.ok) {
        if (reply.redirect) {
          location.assign(reply.redirect);
          return;
        }
        code = "success";
      } else {
        errors = reply?.errors ?? {};
        for (const name of fieldNames) mark(name, errors[name]);
        code = reply?.code ?? (response.status >= 500 ? "save" : "request");
      }
    } catch {
      // Không tới được máy chủ: giữ nguyên dữ liệu và mã gửi.
    }
    button.disabled = false;
    button.classList.remove("is-busy");
    button.textContent = label;
    show(code, errors);
  };

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    if (button.disabled) return;
    const errors = checkBooking(values(), max);
    for (const name of fieldNames) mark(name, errors[name]);
    if (Object.keys(errors).length > 0) show("invalid", errors);
    else void send();
  });

  if (!status.hidden) status.focus();
}
