// Form tư vấn: kiểm tại trường theo cùng quy tắc máy chủ, gửi tới /api/contact và giữ dữ liệu khi lỗi.
// Không có script thì form gửi thẳng về trang Liên hệ. Chép có chọn lọc từ redriverco (commit 9a80ed4), đổi lĩnh vực
// thành nhu cầu và thêm ngày, số khách.
type Field = HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement;
type Errors = Record<string, string>;
type Reply = { ok?: boolean; code?: string; errors?: Errors } | null;

const names = [
  "name",
  "organisation",
  "email",
  "phone",
  "need",
  "topic",
  "preferredDate",
  "guests",
  "message",
  "consent",
];
const emailShape = /^[^@\s<>()[\],;:"\\]+@[^@\s<>()[\],;:"\\]+\.[^@\s<>()[\],;:"\\.]+$/;
const phoneShape = /^\+?[0-9 ().-]+$/;

function check(value: (name: string) => string, agreed: boolean): Errors {
  const errors: Errors = {};
  for (const name of ["name", "message"]) if (!value(name)) errors[name] = "required";
  if (value("message") && value("message").length < 10) errors.message = "short";
  const email = value("email");
  const phone = value("phone");
  if (!email && !phone) {
    errors.email = "required";
    errors.phone = "required";
  }
  if (email && !emailShape.test(email)) errors.email = "format";
  const digits = phone.replace(/[^0-9]/g, "").length;
  if (phone && !phoneShape.test(phone)) errors.phone = "format";
  else if (phone && digits < 8) errors.phone = "short";
  else if (phone && digits > 15) errors.phone = "long";
  if (!value("need")) errors.need = "required";
  const guests = value("guests");
  if (guests && !/^[0-9]+$/.test(guests)) errors.guests = "format";
  else if (guests && (Number(guests) < 1 || Number(guests) > 100000)) errors.guests = "range";
  if (!agreed) errors.consent = "required";
  return errors;
}

export function initContact(): void {
  const root = document.querySelector<HTMLElement>("[data-contact]");
  const form = root?.querySelector("form");
  const status = root?.querySelector<HTMLElement>("[data-status]");
  const button = form?.querySelector<HTMLButtonElement>("button[type=submit]");
  if (!root || !form || !status || !button) return;
  const messages = JSON.parse(root.dataset.messages ?? "{}") as Record<string, string>;
  const hotline = root.querySelector<HTMLElement>("[data-hotline]");
  const field = (name: string): Field => form.elements.namedItem(name) as Field;
  const value = (name: string): string => field(name).value.trim();
  const consent = (): HTMLInputElement => field("consent") as HTMLInputElement;
  const errorsNow = (): Errors => check(value, consent().checked);
  const label = button.textContent ?? "";
  form.noValidate = true;

  const counter = form.querySelector<HTMLElement>("[data-counter]");
  const count = (): void => {
    if (!counter) return;
    counter.hidden = false;
    counter.textContent = (root.dataset.count ?? "")
      .replace("{0}", String(field("message").value.length))
      .replace("{1}", String((field("message") as HTMLTextAreaElement).maxLength));
  };
  count();

  const mark = (name: string, code: string | undefined): void => {
    const input = field(name);
    const error = document.getElementById(`contact-${name}-error`);
    if (!error) return;
    error.textContent = code ? (messages[`${name}.${code}`] ?? "") : "";
    if (code) {
      input.setAttribute("aria-invalid", "true");
      input.setAttribute("aria-describedby", error.id);
    } else {
      input.removeAttribute("aria-invalid");
      input.removeAttribute("aria-describedby");
    }
  };

  const summaryLine = (name: string, code: string): HTMLLIElement => {
    const link = document.createElement("a");
    link.href = `#contact-${name}`;
    // Tên trường đứng trước để nhiều dòng cùng nội dung vẫn phân biệt được khi đọc từng liên kết.
    const caption = name === "consent" ? "" : (document.querySelector(`label[for=contact-${name}]`)?.textContent ?? "");
    const prefix = caption.replace(/\s*\*$/, "").trim();
    link.textContent = `${prefix ? `${prefix}: ` : ""}${messages[`${name}.${code}`] ?? ""}`;
    link.addEventListener("click", (event) => {
      event.preventDefault();
      document.getElementById(`contact-${name}`)?.focus();
    });
    const line = document.createElement("li");
    line.append(link);
    return line;
  };

  const show = (code: string, errors: Errors = {}): void => {
    const ok = code === "success";
    status.classList.toggle("contact-status--ok", ok);
    status.classList.toggle("contact-status--error", !ok);
    const text = status.querySelector("p");
    if (text) text.textContent = messages[code] ?? messages.request ?? "";
    status.querySelector("ul")?.replaceChildren(
      ...Object.entries(errors)
        .filter(([name]) => names.includes(name))
        .map(([name, error]) => summaryLine(name, error)),
    );
    status.hidden = false;
    if (hotline) hotline.hidden = code !== "save" && code !== "closed";
    status.focus();
  };

  // Lỗi biến mất ngay khi trường đã đúng; đang gõ thì không báo lỗi mới.
  const clear = (): void => {
    count();
    const errors = errorsNow();
    for (const name of names) if (field(name).getAttribute("aria-invalid") && !errors[name]) mark(name, undefined);
  };
  form.addEventListener("input", clear);
  form.addEventListener("change", (event) => {
    clear();
    const name = (event.target as Field).name;
    if ((name === "email" || name === "phone") && value(name)) mark(name, errorsNow()[name]);
  });

  // randomUUID chỉ có ở ngữ cảnh an toàn (HTTPS, localhost) và trình duyệt mới; thiếu thì tự dựng mã v4.
  const newKey = (): string => {
    if (typeof crypto.randomUUID === "function") return crypto.randomUUID();
    const bytes = crypto.getRandomValues(new Uint8Array(16));
    bytes[6] = (bytes[6] & 0x0f) | 0x40;
    bytes[8] = (bytes[8] & 0x3f) | 0x80;
    const hex = Array.from(bytes, (byte) => byte.toString(16).padStart(2, "0")).join("");
    return `${hex.slice(0, 8)}-${hex.slice(8, 12)}-${hex.slice(12, 16)}-${hex.slice(16, 20)}-${hex.slice(20)}`;
  };

  // Xóa hẳn dữ liệu khách (không dùng form.reset vì giá trị mặc định có thể là dữ liệu vừa gửi) và đổi mã gửi.
  const reset = (): void => {
    for (const name of names) {
      if (name === "consent") consent().checked = false;
      else field(name).value = "";
      mark(name, undefined);
    }
    field("key").value = newKey();
    count();
  };

  const send = async (): Promise<void> => {
    // Lấy dữ liệu trước khi khóa nút; khóa để không gửi lặp.
    const body = new FormData(form);
    // Trường định tuyến của form Umbraco: để lại thì Umbraco giành request thay cho /api/contact.
    body.delete("ufprt");
    button.disabled = true;
    button.classList.add("is-busy");
    button.textContent = messages.sending ?? label;
    status.hidden = true;
    let code = "network";
    let errors: Errors = {};
    try {
      const response = await fetch("/api/contact", { method: "POST", body });
      const reply = (await response.json().catch(() => null)) as Reply;
      if (response.ok && reply?.ok) {
        // Báo thành công trước: dọn form lỗi thì cũng không được biến lượt đã lưu thành "mất kết nối".
        code = "success";
        reset();
      } else {
        errors = reply?.errors ?? {};
        for (const name of names) mark(name, errors[name]);
        code = reply?.code ?? (response.status >= 500 ? "save" : "request");
      }
    } catch {
      // Không tới được máy chủ: giữ nguyên dữ liệu và mã gửi để gửi lại không tạo bản trùng.
    }
    button.disabled = false;
    button.classList.remove("is-busy");
    button.textContent = label;
    show(code, errors);
  };

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    if (button.disabled) return;
    const errors = errorsNow();
    for (const name of names) mark(name, errors[name]);
    if (Object.keys(errors).length > 0) show("invalid", errors);
    else void send();
  });

  // Trang dựng lại sau một lượt gửi không script rồi mới chạy script: đưa focus về thông báo.
  if (!status.hidden) status.focus();
}
