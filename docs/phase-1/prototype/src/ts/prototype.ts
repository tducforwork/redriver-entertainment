// Chỉ dùng cho bộ mẫu Phase 1 (không chuyển sang website thật):
// - đổi VI/EN bằng data-vi/data-en (chữ) và data-vi-<thuộc tính>/data-en-<thuộc tính> (aria-label, placeholder, href…);
// - chọn biến thể trang bằng ?state=, hiện phần tử có data-show-state chứa trạng thái đang chọn;
// - giữ ?lang và ?state khi đi giữa các trang của bộ mẫu.
import { contactPrefill, topicName, type Need } from "./contact-prefill";

export type Lang = "vi" | "en";

const ATTRIBUTES = ["aria-label", "placeholder", "href", "title", "alt", "content"];

export function currentLang(): Lang {
  return new URLSearchParams(location.search).get("lang") === "en" ? "en" : "vi";
}

export function currentState(): string {
  return new URLSearchParams(location.search).get("state") || "default";
}

function setParam(name: string, value: string | null): void {
  const url = new URL(location.href);
  if (value) url.searchParams.set(name, value);
  else url.searchParams.delete(name);
  history.replaceState(null, "", url);
}

export function applyLanguage(lang: Lang): void {
  document.documentElement.lang = lang;
  document.querySelectorAll<HTMLElement>("[data-vi]").forEach((node) => {
    const text = lang === "en" ? node.dataset.en : node.dataset.vi;
    if (text !== undefined) node.textContent = text;
  });
  for (const name of ATTRIBUTES) {
    document.querySelectorAll<HTMLElement>(`[data-vi-${name}]`).forEach((node) => {
      const value = node.getAttribute(`data-${lang}-${name}`);
      if (value !== null) node.setAttribute(name, value);
    });
  }
  document.querySelectorAll<HTMLAnchorElement>(".lang a").forEach((link) => {
    const current = link.lang === lang;
    if (current) link.setAttribute("aria-current", "true");
    else link.removeAttribute("aria-current");
  });
  setParam("lang", lang === "en" ? "en" : null);
  document.dispatchEvent(new CustomEvent("rr:language", { detail: lang }));
}

const TICKET_STATES = ["none", "soon", "open", "soldout", "external", "past"];

export function applyState(state: string): void {
  document.documentElement.dataset.state = state;
  if (TICKET_STATES.includes(state))
    document.querySelectorAll<HTMLElement>("[data-ticket-state]").forEach((node) => (node.dataset.ticketState = state));
  document.querySelectorAll<HTMLElement>("[data-show-state]").forEach((node) => {
    const states = (node.dataset.showState ?? "").split(/\s+/);
    node.hidden = !states.includes(state);
  });
  // Trường có lỗi trong trạng thái mô phỏng: data-invalid-state="form-errors".
  document.querySelectorAll<HTMLElement>("[data-invalid-state]").forEach((node) => {
    if ((node.dataset.invalidState ?? "").split(/\s+/).includes(state)) node.setAttribute("aria-invalid", "true");
  });
  document.querySelectorAll<HTMLElement>("[data-hide-state]").forEach((node) => {
    const states = (node.dataset.hideState ?? "").split(/\s+/);
    node.hidden = states.includes(state);
  });
}

// Liên kết nội bộ của bộ mẫu giữ ngôn ngữ đang xem; trạng thái chỉ giữ khi liên kết tự ghi ?state=.
function keepLanguageOnLinks(): void {
  document.addEventListener("click", (event) => {
    if (!(event.target instanceof Element)) return;
    const link = event.target.closest<HTMLAnchorElement>("a[href]");
    if (!link || link.closest(".lang") || link.target === "_blank") return;
    const url = new URL(link.href, location.href);
    if (url.origin !== location.origin || !url.pathname.endsWith(".html")) return;
    if (currentLang() === "en") url.searchParams.set("lang", "en");
    link.href = url.toString();
  });
}

function initLanguageSwitch(): void {
  document.querySelectorAll<HTMLAnchorElement>(".lang a").forEach((link) => {
    link.addEventListener("click", (event) => {
      event.preventDefault();
      applyLanguage(link.lang === "en" ? "en" : "vi");
    });
  });
}

// Trang không gian (M06) là một mẫu cho bốn không gian: ?space= đổi tên, nhu cầu và chủ đề; nội dung còn lại là của Hội trường lớn.
const SPACES = new Map<string, { topic: string; need: Need }>([
  ["vip", { topic: "phong-vip", need: "vip" }],
  ["bar", { topic: "quay-bar", need: "general" }],
  ["equipment", { topic: "thiet-bi-nhac-cu", need: "general" }],
]);

function initSpace(): void {
  const space = SPACES.get(new URLSearchParams(location.search).get("space") ?? "");
  if (!space) return;
  document.querySelectorAll<HTMLElement>("[data-space-name]").forEach((node) => {
    for (const lang of ["vi", "en"] as const) node.dataset[lang] = topicName(space.topic, lang) ?? "";
    node.textContent = node.dataset.vi ?? "";
  });
  document.querySelectorAll<HTMLElement>("[data-space-note]").forEach((node) => (node.hidden = false));
  document.querySelectorAll<HTMLAnchorElement>("a[data-space-contact]").forEach((link) => {
    link.href = `lien-he.html?need=${space.need}&topic=${space.topic}`;
  });
}

function initContactPrefill(): void {
  const need = document.querySelector<HTMLSelectElement>("select[data-need]");
  const topic = document.querySelector<HTMLInputElement>("input[data-topic]");
  if (!need || !topic) return;
  const prefill = contactPrefill(location.search);
  if (prefill.need) need.value = prefill.need;
  // Đổi ngôn ngữ chỉ thay tên đã điền sẵn, không đè chữ khách đã sửa.
  let filled = "";
  const fill = () => {
    const name = topicName(prefill.topic, currentLang());
    if (!name || topic.value !== filled) return;
    filled = name;
    topic.value = name;
  };
  fill();
  document.addEventListener("rr:language", fill);
}

// Bản đồ chỉ tải khi người dùng nhấn (kế hoạch website 3.8). Bộ mẫu thay iframe Google bằng khung giữ chỗ.
function initMapOnClick(): void {
  document.querySelectorAll<HTMLButtonElement>("[data-map-load]").forEach((button) => {
    button.addEventListener("click", () => {
      const frame = document.getElementById(button.getAttribute("aria-controls") ?? "");
      if (!frame) return;
      frame.hidden = false;
      button.hidden = true;
      frame.focus();
    });
  });
}

// Form liên hệ của bộ mẫu không gửi đi: thiếu trường bắt buộc thì sang trạng thái lỗi, đủ thì sang "đã gửi".
function initSimulatedForms(): void {
  document.querySelectorAll<HTMLFormElement>("form[data-simulate]").forEach((form) => {
    form.addEventListener("submit", (event) => {
      event.preventDefault();
      const url = new URL(location.href);
      url.searchParams.set("state", form.checkValidity() ? "form-sent" : "form-errors");
      location.href = url.toString();
    });
  });
}

function init(): void {
  applyState(currentState());
  initSpace();
  initLanguageSwitch();
  keepLanguageOnLinks();
  initMapOnClick();
  initSimulatedForms();
  if (currentLang() === "en") applyLanguage("en");
  else document.querySelectorAll(".lang a[lang=vi]").forEach((link) => link.setAttribute("aria-current", "true"));
  initContactPrefill();
  // Trạng thái lỗi của form: đưa focus vào thông báo như form redriverco sau khi gửi.
  // Chờ trang tải xong: trình duyệt cuộn tới #neo sau DOMContentLoaded và trả focus về body.
  const status = document.querySelector<HTMLElement>(".contact-status[tabindex]:not([hidden])");
  if (status && /^form-(errors|over-max|tier-soldout|save-error|rate-limit|sent)$/.test(currentState())) {
    const focus = () => window.setTimeout(() => status.focus(), 0);
    if (document.readyState === "complete") focus();
    else window.addEventListener("load", focus, { once: true });
  }
}

init();
