"use strict";
(() => {
  // docs/phase-1/prototype/src/ts/contact-prefill.ts
  var NEEDS = ["hall", "vip", "full-service", "artist", "ticket-support", "general"];
  var TOPIC = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;
  function contactPrefill(search) {
    const query = new URLSearchParams(search);
    const need = query.get("need");
    const topic = query.get("topic");
    return {
      need: NEEDS.find((item) => item === need) ?? null,
      topic: topic && topic.length <= 80 && TOPIC.test(topic) ? topic : null
    };
  }
  var TOPIC_NAMES = /* @__PURE__ */ new Map([
    ["hoi-truong-lon", { vi: "H\u1ED9i tr\u01B0\u1EDDng l\u1EDBn", en: "Grand Hall" }],
    ["phong-vip", { vi: "Ph\xF2ng VIP", en: "VIP Rooms" }],
    ["quay-bar", { vi: "Qu\u1EA7y bar", en: "Bar" }],
    [
      "thiet-bi-nhac-cu",
      { vi: "Thi\u1EBFt b\u1ECB & nh\u1EA1c c\u1EE5", en: "Professional Sound, Lighting, LED Screens & Musical Instruments" }
    ],
    ["dem-nhac-mau", { vi: "\u0110\xEAm nh\u1EA1c m\u1EABu", en: "Sample concert" }]
  ]);
  function topicName(topic, lang) {
    return topic && TOPIC_NAMES.get(topic)?.[lang] || null;
  }

  // docs/phase-1/prototype/src/ts/prototype.ts
  var ATTRIBUTES = ["aria-label", "placeholder", "href", "title", "alt", "content"];
  function currentLang() {
    return new URLSearchParams(location.search).get("lang") === "en" ? "en" : "vi";
  }
  function currentState() {
    return new URLSearchParams(location.search).get("state") || "default";
  }
  function setParam(name, value) {
    const url = new URL(location.href);
    if (value) url.searchParams.set(name, value);
    else url.searchParams.delete(name);
    history.replaceState(null, "", url);
  }
  function applyLanguage(lang) {
    document.documentElement.lang = lang;
    document.querySelectorAll("[data-vi]").forEach((node) => {
      const text = lang === "en" ? node.dataset.en : node.dataset.vi;
      if (text !== void 0) node.textContent = text;
    });
    for (const name of ATTRIBUTES) {
      document.querySelectorAll(`[data-vi-${name}]`).forEach((node) => {
        const value = node.getAttribute(`data-${lang}-${name}`);
        if (value !== null) node.setAttribute(name, value);
      });
    }
    document.querySelectorAll(".lang a").forEach((link) => {
      const current = link.lang === lang;
      if (current) link.setAttribute("aria-current", "true");
      else link.removeAttribute("aria-current");
    });
    setParam("lang", lang === "en" ? "en" : null);
    document.dispatchEvent(new CustomEvent("rr:language", { detail: lang }));
  }
  var TICKET_STATES = ["none", "soon", "open", "soldout", "external", "past"];
  function applyState(state) {
    document.documentElement.dataset.state = state;
    if (TICKET_STATES.includes(state))
      document.querySelectorAll("[data-ticket-state]").forEach((node) => node.dataset.ticketState = state);
    document.querySelectorAll("[data-show-state]").forEach((node) => {
      const states = (node.dataset.showState ?? "").split(/\s+/);
      node.hidden = !states.includes(state);
    });
    document.querySelectorAll("[data-invalid-state]").forEach((node) => {
      if ((node.dataset.invalidState ?? "").split(/\s+/).includes(state)) node.setAttribute("aria-invalid", "true");
    });
    document.querySelectorAll("[data-hide-state]").forEach((node) => {
      const states = (node.dataset.hideState ?? "").split(/\s+/);
      node.hidden = states.includes(state);
    });
  }
  function keepLanguageOnLinks() {
    document.addEventListener("click", (event) => {
      if (!(event.target instanceof Element)) return;
      const link = event.target.closest("a[href]");
      if (!link || link.closest(".lang") || link.target === "_blank") return;
      const url = new URL(link.href, location.href);
      if (url.origin !== location.origin || !url.pathname.endsWith(".html")) return;
      if (currentLang() === "en") url.searchParams.set("lang", "en");
      link.href = url.toString();
    });
  }
  function initLanguageSwitch() {
    document.querySelectorAll(".lang a").forEach((link) => {
      link.addEventListener("click", (event) => {
        event.preventDefault();
        applyLanguage(link.lang === "en" ? "en" : "vi");
      });
    });
  }
  var SPACES = /* @__PURE__ */ new Map([
    ["vip", { topic: "phong-vip", need: "vip" }],
    ["bar", { topic: "quay-bar", need: "general" }],
    ["equipment", { topic: "thiet-bi-nhac-cu", need: "general" }]
  ]);
  function initSpace() {
    const space = SPACES.get(new URLSearchParams(location.search).get("space") ?? "");
    if (!space) return;
    document.querySelectorAll("[data-space-name]").forEach((node) => {
      for (const lang of ["vi", "en"]) node.dataset[lang] = topicName(space.topic, lang) ?? "";
      node.textContent = node.dataset.vi ?? "";
    });
    document.querySelectorAll("[data-space-note]").forEach((node) => node.hidden = false);
    document.querySelectorAll("a[data-space-contact]").forEach((link) => {
      link.href = `lien-he.html?need=${space.need}&topic=${space.topic}`;
    });
  }
  function initContactPrefill() {
    const need = document.querySelector("select[data-need]");
    const topic = document.querySelector("input[data-topic]");
    if (!need || !topic) return;
    const prefill = contactPrefill(location.search);
    if (prefill.need) need.value = prefill.need;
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
  function initMapOnClick() {
    document.querySelectorAll("[data-map-load]").forEach((button) => {
      button.addEventListener("click", () => {
        const frame = document.getElementById(button.getAttribute("aria-controls") ?? "");
        if (!frame) return;
        frame.hidden = false;
        button.hidden = true;
        frame.focus();
      });
    });
  }
  function initSimulatedForms() {
    document.querySelectorAll("form[data-simulate]").forEach((form) => {
      form.addEventListener("submit", (event) => {
        event.preventDefault();
        const url = new URL(location.href);
        url.searchParams.set("state", form.checkValidity() ? "form-sent" : "form-errors");
        location.href = url.toString();
      });
    });
  }
  function init() {
    applyState(currentState());
    initSpace();
    initLanguageSwitch();
    keepLanguageOnLinks();
    initMapOnClick();
    initSimulatedForms();
    if (currentLang() === "en") applyLanguage("en");
    else document.querySelectorAll(".lang a[lang=vi]").forEach((link) => link.setAttribute("aria-current", "true"));
    initContactPrefill();
    const status = document.querySelector(".contact-status[tabindex]:not([hidden])");
    if (status && /^form-(errors|over-max|tier-soldout|save-error|rate-limit|sent)$/.test(currentState())) {
      const focus = () => window.setTimeout(() => status.focus(), 0);
      if (document.readyState === "complete") focus();
      else window.addEventListener("load", focus, { once: true });
    }
  }
  init();
})();
