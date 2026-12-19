"use strict";
(() => {
  // docs/phase-1/prototype/src/ts/hash.ts
  function hashId(hash) {
    const raw = hash.slice(1);
    try {
      return decodeURIComponent(raw);
    } catch {
      return raw;
    }
  }

  // docs/phase-1/prototype/src/ts/motion.ts
  var reveals = [
    ["main .section__head, .overview__lead, .overview__body, .meter__cell", "up"],
    [
      "main .card, .location-profile, .image-text > div, .related__title, .faq details, .cta-band .wrap > *, .article > :not(.prose), .spaces__item, .menu-board__item",
      "up"
    ],
    [".section > .wrap > .facts > div, .location > .media", "left"],
    [".location > div, .reviews__strip", "right"],
    [".board__cell, .partner-grid > li", "zoom"],
    [".home-heading, .mosaic > li, .news > li, .logos > li, .pillars__title, .story__step > *", "up"],
    [".history__nav, .tree > li, .leader-message > .media", "up"],
    [".news-card, .news-featured > *", "up"],
    [".job-filter, .job-table tbody tr, .careers-email .wrap > *, .job-page__head > *, .apply", "up"],
    [".contact-page__head > *, .contact-info, .contact-places > li, .contact-map", "up"]
  ];
  function initMotion() {
    if (switchedOff()) return;
    document.documentElement.classList.add("motion");
    initFuelLine();
    document.querySelectorAll(".meter__value").forEach(buildDrums);
    for (const [selector, effect] of reveals) {
      for (const element of document.querySelectorAll(selector)) element.dataset.anim = effect;
    }
    const watcher = new IntersectionObserver(
      (entries) => {
        entries.filter((entry) => entry.isIntersecting).forEach((entry, order) => {
          const element = entry.target;
          element.style.setProperty("--order", String(Math.min(order, 6)));
          element.classList.add("is-in");
          watcher.unobserve(element);
        });
      },
      { threshold: 0.15 }
    );
    for (const element of document.querySelectorAll("[data-reveal], [data-anim]")) watcher.observe(element);
  }
  function switchedOff() {
    let choice = new URLSearchParams(window.location.search).get("motion");
    try {
      if (choice) window.sessionStorage.setItem("motion", choice);
      else choice = window.sessionStorage.getItem("motion");
    } catch {
    }
    return choice === "off";
  }
  function initFuelLine() {
    const line = document.createElement("div");
    line.className = "fuel";
    line.setAttribute("aria-hidden", "true");
    document.body.append(line);
    const update = () => {
      const room = document.documentElement.scrollHeight - window.innerHeight;
      line.style.transform = `scaleX(${room > 0 ? Math.min(window.scrollY / room, 1) : 0})`;
    };
    window.addEventListener("scroll", update, { passive: true });
    window.addEventListener("resize", update);
    update();
  }
  function buildDrums(meter) {
    const value = meter.textContent?.trim() ?? "";
    const face = document.createElement("span");
    face.setAttribute("aria-hidden", "true");
    let position = 0;
    for (const character of value) {
      const cell = document.createElement("span");
      if (/\d/.test(character)) {
        cell.className = "drum";
        const reel = document.createElement("span");
        reel.className = "drum__reel";
        reel.textContent = [..."01234567890123456789"].join("\n");
        reel.style.setProperty("--digit", String(10 + Number(character)));
        reel.style.setProperty("--position", String(position++));
        cell.append(reel);
      } else {
        cell.className = "drum-mark";
        cell.textContent = character;
      }
      face.append(cell);
    }
    const spoken = document.createElement("span");
    spoken.className = "visually-hidden";
    spoken.textContent = value;
    meter.setAttribute("aria-label", value);
    meter.replaceChildren(face, spoken);
  }

  // docs/phase-1/prototype/src/ts/anchors.ts
  function initAnchors() {
    if (switchedOff()) return;
    let frame = 0;
    const stop = () => window.cancelAnimationFrame(frame);
    for (const type of ["wheel", "touchstart", "mousedown", "keydown"]) {
      window.addEventListener(type, stop, { passive: true });
    }
    document.addEventListener("click", (event) => {
      if (event.defaultPrevented || event.button !== 0) return;
      if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
      const link = event.target instanceof Element ? event.target.closest("a") : null;
      if (!link || link.target === "_blank" || !link.hash || link.classList.contains("skip-link")) return;
      if (link.origin !== location.origin || link.pathname !== location.pathname || link.search !== location.search)
        return;
      const target = document.getElementById(hashId(link.hash));
      if (!target) return;
      event.preventDefault();
      if (link.hash !== location.hash) history.pushState(null, "", link.hash);
      if (!target.hasAttribute("tabindex")) target.setAttribute("tabindex", "-1");
      target.focus({ preventScroll: true });
      stop();
      const from = window.scrollY;
      const destination = () => {
        const root = document.documentElement;
        const padding = parseFloat(getComputedStyle(root).scrollPaddingTop) || 0;
        const shift = parseFloat(getComputedStyle(target).translate.split(" ")[1] ?? "") || 0;
        const top = target.getBoundingClientRect().top - shift + window.scrollY - padding;
        return Math.max(0, Math.min(top, root.scrollHeight - window.innerHeight));
      };
      const duration = Math.min(1e3, 450 + Math.abs(destination() - from) / 8);
      let start = null;
      const step = (now) => {
        start ??= now;
        const progress = Math.min(1, (now - start) / duration);
        const eased = progress < 0.5 ? 4 * progress ** 3 : 1 - (-2 * progress + 2) ** 3 / 2;
        window.scrollTo({ top: from + (destination() - from) * eased, behavior: "instant" });
        if (progress < 1) frame = window.requestAnimationFrame(step);
      };
      frame = window.requestAnimationFrame(step);
    });
  }

  // docs/phase-1/prototype/src/ts/booking.ts
  function quantity(value) {
    const number = Number(value);
    return Number.isInteger(number) && number >= 0 ? number : null;
  }
  function stepQuantity(value, step, max) {
    const current = Number(value) || 0;
    const next = step > 0 ? Math.floor(current) + 1 : Math.ceil(current) - 1;
    return Math.max(0, Math.min(max, next));
  }
  function bookingTotal(lines, max) {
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
  function formatMoney(value, lang) {
    return lang === "en" ? `VND ${value.toLocaleString("en-US")}` : `${value.toLocaleString("vi-VN")}\u0111`;
  }
  var PRESETS = {
    "form-errors": [0, 0],
    "form-over-max": [8, 3],
    "form-tier-soldout": [2, 0],
    "form-sending": [2, 1],
    "form-save-error": [2, 1],
    "form-rate-limit": [2, 1]
  };
  var LOCKED = ["form-sending", "form-rate-limit"];
  function initBooking() {
    const form = document.querySelector("form[data-booking]");
    if (!form) return;
    const max = Number(form.dataset.max ?? "10");
    const rows = [...form.querySelectorAll(".booking-line[data-price]")];
    const inputs = rows.map((row) => row.querySelector("input[type=number]"));
    const state = new URLSearchParams(location.search).get("state") ?? "";
    const lang = () => document.documentElement.lang;
    const locked = LOCKED.includes(state);
    const submit = form.querySelector("button[type=submit]");
    if (submit) submit.disabled = locked;
    PRESETS[state]?.forEach((value, index) => {
      const input = inputs[index];
      if (input && !input.disabled) input.value = String(value);
    });
    const render2 = () => {
      const lines = rows.map((row, index) => ({
        price: Number(row.dataset.price),
        qty: inputs[index]?.validity.badInput ? Number.NaN : inputs[index]?.value ?? 0
      }));
      const result = bookingTotal(lines, max);
      const total = form.querySelector("[data-booking-total]");
      if (total) total.textContent = formatMoney(result.total, lang());
      const count = form.querySelector("[data-booking-count]");
      if (count) count.textContent = String(result.count);
      const over = form.querySelector("[data-booking-over]");
      if (over) over.hidden = result.error !== "over-max";
      const invalid = form.querySelector("[data-booking-invalid]");
      if (invalid) invalid.hidden = result.error !== "invalid-qty";
      const none = form.querySelector("[data-booking-none]");
      if (none) none.hidden = state !== "form-errors" || result.count > 0;
      for (const [index, input] of inputs.entries()) {
        if (!input) continue;
        const qty = Number(input.value) || 0;
        const wrong = result.error === "invalid-qty" && quantity(lines[index].qty) === null || result.error === "over-max" && qty > 0 || state === "form-errors" && result.count === 0 && index === 0;
        if (wrong) input.setAttribute("aria-invalid", "true");
        else input.removeAttribute("aria-invalid");
        const [less, more] = rows[index].querySelectorAll(".stepper button");
        if (less) less.disabled = input.disabled || qty <= 0;
        if (more) more.disabled = input.disabled || result.count >= max;
      }
      return result;
    };
    rows.forEach((row, index) => {
      const input = inputs[index];
      if (!input) return;
      row.querySelectorAll(".stepper button").forEach((button) => {
        button.addEventListener("click", () => {
          input.value = String(stepQuantity(input.value, Number(button.dataset.step), max));
          render2();
        });
      });
      input.addEventListener("input", render2);
    });
    form.addEventListener("submit", (event) => {
      event.preventDefault();
      if (locked) return;
      const result = render2();
      if (result.error === "invalid-qty") {
        form.querySelector(".booking-line input[aria-invalid=true]")?.focus();
        return;
      }
      const required = [...form.querySelectorAll("[required]")];
      const missing = result.count === 0 || result.error !== null || required.some((field) => !field.validity.valid);
      const url = new URL(missing ? location.href : "xac-nhan-don.html", location.href);
      url.search = "";
      if (missing) url.searchParams.set("state", result.error ? "form-over-max" : "form-errors");
      if (lang() === "en") url.searchParams.set("lang", "en");
      url.hash = missing ? "dat-ve" : "";
      location.href = url.toString();
    });
    document.addEventListener("rr:language", () => render2());
    render2();
  }

  // docs/phase-1/prototype/src/ts/copy.ts
  function initCopy() {
    if (!navigator.clipboard) return;
    for (const button of document.querySelectorAll("button[data-copy]")) {
      const status = button.parentElement?.querySelector("[role=status]");
      button.hidden = false;
      button.addEventListener("click", () => {
        void navigator.clipboard.writeText(button.dataset.copy ?? "").then(() => {
          if (!status) return;
          status.textContent = status.dataset.done ?? "";
          window.setTimeout(() => status.textContent = "", 4e3);
        });
      });
    }
  }

  // docs/phase-1/prototype/src/ts/countdown.ts
  var MINUTE = 6e4;
  function countdownParts(startIso, now) {
    const start = Date.parse(startIso);
    if (Number.isNaN(start)) return null;
    const left = start - now.getTime();
    if (left <= 0) return null;
    const totalMinutes = Math.ceil(left / MINUTE);
    return {
      days: Math.floor(totalMinutes / 1440),
      hours: Math.floor(totalMinutes % 1440 / 60),
      minutes: totalMinutes % 60
    };
  }
  function nextTickDelay(starts, now) {
    const delays = starts.map((start) => Date.parse(start) - now.getTime()).filter((left) => left > 0).map((left) => left % MINUTE || MINUTE);
    return delays.length ? Math.min(...delays) : null;
  }
  function render(node) {
    const parts = countdownParts(node.dataset.countdownStart ?? "", /* @__PURE__ */ new Date());
    node.hidden = parts === null;
    if (!parts) return;
    for (const unit of ["days", "hours", "minutes"]) {
      const value = node.querySelector(`[data-countdown-${unit}]`);
      if (value) value.textContent = String(parts[unit]).padStart(2, "0");
    }
  }
  function initCountdowns() {
    const nodes = [...document.querySelectorAll("[data-countdown-start]")];
    if (!nodes.length) return;
    const starts = nodes.map((node) => node.dataset.countdownStart ?? "");
    const tick = () => {
      nodes.forEach(render);
      const delay = nextTickDelay(starts, /* @__PURE__ */ new Date());
      if (delay !== null) window.setTimeout(tick, delay);
    };
    tick();
  }

  // docs/phase-1/prototype/src/ts/drawer.ts
  function initDrawer() {
    const drawer = document.querySelector(".drawer");
    const opener = document.querySelector(".bar .menu-button--js");
    if (!drawer || !opener) return;
    opener.addEventListener("click", () => {
      drawer.showModal();
      document.body.classList.add("is-locked");
    });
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

  // docs/phase-1/prototype/src/ts/header.ts
  function initHeader() {
    const bar = document.querySelector(".bar");
    if (!bar) return;
    const overlay = document.body.matches(".home, .has-hero");
    const update = () => {
      const solid = bar.classList.contains("is-solid");
      bar.classList.toggle("is-solid", overlay ? window.scrollY > 48 : window.scrollY > (solid ? 10 : 96));
    };
    window.addEventListener("scroll", update, { passive: true });
    update();
  }

  // docs/phase-1/prototype/src/ts/home.ts
  function initHome() {
    if (!document.body.classList.contains("home")) return;
    initHeroSlides();
    if (!("IntersectionObserver" in window)) return;
    initStory();
    initPillars();
    initTiles();
  }
  var SLIDE_MS = 6e3;
  function initHeroSlides() {
    const slides = [...document.querySelectorAll(".hero__slide")];
    if (slides.length < 2 || switchedOff()) return;
    let current = 0;
    let timer = 0;
    const show = (next) => {
      slides[current].classList.remove("is-active");
      current = next % slides.length;
      slides[current].classList.add("is-active");
    };
    const start = () => {
      window.clearInterval(timer);
      timer = window.setInterval(() => show(current + 1), SLIDE_MS);
    };
    document.addEventListener("visibilitychange", () => document.hidden ? window.clearInterval(timer) : start());
    start();
  }
  function initStory() {
    const frames = [...document.querySelectorAll(".story__frame")];
    if (frames.length < 2) return;
    const stepper = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (!entry.isIntersecting) continue;
          const index = Number(entry.target.dataset.step);
          frames.forEach((frame, position) => frame.classList.toggle("is-active", position === index));
        }
      },
      { rootMargin: "-50% 0px -50% 0px" }
    );
    document.querySelectorAll(".story__step").forEach((step) => stepper.observe(step));
  }
  function initPillars() {
    const items = [...document.querySelectorAll(".pillars__list > li")];
    if (items.length === 0) return;
    const choose = (item) => items.forEach((other) => other.classList.toggle("is-active", other === item));
    const touchOnly = window.matchMedia("(hover: none)");
    const watcher = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (entry.isIntersecting && touchOnly.matches) choose(entry.target);
        }
      },
      { rootMargin: "-48% 0px -48% 0px" }
    );
    for (const item of items) {
      item.querySelector(".pillar__copy")?.addEventListener("mouseenter", () => choose(item));
      item.querySelector(".pillar")?.addEventListener("focus", () => choose(item));
      watcher.observe(item);
    }
  }
  function initTiles() {
    const noHover = window.matchMedia("(hover: none), (max-width: 63.99rem)");
    const centred = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          entry.target.classList.toggle("is-centre", noHover.matches && entry.isIntersecting);
        }
      },
      { rootMargin: "-35% 0px -35% 0px" }
    );
    const watch = () => {
      centred.disconnect();
      document.querySelectorAll(".tile").forEach((tile) => {
        tile.classList.remove("is-centre");
        centred.observe(tile);
      });
    };
    noHover.addEventListener("change", watch);
    watch();
  }

  // docs/phase-1/prototype/src/ts/lightbox.ts
  function initGalleries() {
    for (const gallery of document.querySelectorAll("[data-gallery]")) {
      const items = [...gallery.querySelectorAll("a[data-lightbox]")];
      if (items.length) setUp(gallery, items);
    }
  }
  function setUp(gallery, items) {
    const dialog = document.createElement("dialog");
    dialog.className = "lightbox";
    const button = (label) => {
      const element = document.createElement("button");
      element.type = "button";
      element.className = "btn btn--secondary";
      element.textContent = label;
      return element;
    };
    const close = button(gallery.dataset.close ?? "");
    const previous = button(gallery.dataset.previous ?? "");
    const next = button(gallery.dataset.next ?? "");
    const image = document.createElement("img");
    const caption = document.createElement("p");
    caption.setAttribute("aria-live", "polite");
    const nav = document.createElement("div");
    nav.className = "lightbox__nav";
    nav.append(previous, next);
    nav.hidden = items.length < 2;
    dialog.append(close, image, caption, nav);
    document.body.append(dialog);
    let index = 0;
    const show = (position) => {
      index = (position + items.length) % items.length;
      const item = items[index];
      if (!item) return;
      const text = item.dataset.caption ?? "";
      image.src = item.href;
      image.alt = item.querySelector("img")?.alt ?? text;
      caption.textContent = `${text} (${index + 1}/${items.length})`.trim();
    };
    items.forEach(
      (item, position) => item.addEventListener("click", (event) => {
        event.preventDefault();
        show(position);
        dialog.showModal();
        document.body.classList.add("is-locked");
      })
    );
    close.addEventListener("click", () => dialog.close());
    previous.addEventListener("click", () => show(index - 1));
    next.addEventListener("click", () => show(index + 1));
    dialog.addEventListener("keydown", (event) => {
      if (event.key !== "ArrowLeft" && event.key !== "ArrowRight") return;
      event.preventDefault();
      show(index + (event.key === "ArrowLeft" ? -1 : 1));
    });
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) dialog.close();
    });
    dialog.addEventListener("close", () => {
      document.body.classList.remove("is-locked");
      items[index]?.focus();
    });
  }

  // docs/phase-1/prototype/src/ts/map.ts
  function initMap() {
    const map = document.querySelector("[data-map]");
    const place = map?.querySelector("select");
    const frame = map?.querySelector("iframe");
    const bar = map?.querySelector("[data-map-bar]");
    if (!map || !place || !frame || !bar) return;
    bar.hidden = false;
    place.addEventListener("change", () => {
      frame.src = place.value;
      frame.title = `${map.dataset.title ?? ""}: ${place.selectedOptions[0]?.text ?? ""}`;
    });
  }

  // docs/phase-1/prototype/src/ts/mega.ts
  function initMegaMenu() {
    const bar = document.querySelector(".bar");
    const veil = document.querySelector(".veil");
    if (!bar || !veil) return;
    const triggers = [...bar.querySelectorAll("[data-mega]")];
    const panelOf = (button) => document.getElementById(button.getAttribute("aria-controls") ?? "");
    const showPreview = (panel, item) => {
      const image = panel.querySelector(".mega__feature img");
      const title = panel.querySelector(".mega__feature strong");
      if (title) title.textContent = item.textContent?.trim() ?? "";
      if (!image) return;
      image.hidden = !item.dataset.preview;
      if (item.dataset.preview) image.src = item.dataset.preview;
    };
    const close = (returnFocus) => {
      for (const button of triggers) {
        if (button.getAttribute("aria-expanded") !== "true") continue;
        button.setAttribute("aria-expanded", "false");
        const panel = panelOf(button);
        if (panel) panel.hidden = true;
        if (returnFocus) button.focus();
      }
      bar.classList.remove("is-open");
      veil.hidden = true;
    };
    const open = (button) => {
      close(false);
      const panel = panelOf(button);
      if (!panel) return;
      button.setAttribute("aria-expanded", "true");
      panel.hidden = false;
      bar.classList.add("is-open");
      veil.hidden = false;
      const first = panel.querySelector("li a");
      if (first) showPreview(panel, first);
    };
    for (const button of triggers) {
      button.addEventListener("click", () => {
        if (button.getAttribute("aria-expanded") === "true") close(false);
        else open(button);
      });
      const panel = panelOf(button);
      if (!panel) continue;
      for (const item of panel.querySelectorAll("li a")) {
        item.addEventListener("mouseenter", () => showPreview(panel, item));
        item.addEventListener("focus", () => showPreview(panel, item));
        item.addEventListener("click", () => close(false));
      }
    }
    veil.addEventListener("click", () => close(false));
    document.addEventListener("keydown", (event) => {
      if (event.key === "Escape") close(true);
    });
    bar.addEventListener("focusout", (event) => {
      if (event.relatedTarget instanceof Node && !bar.contains(event.relatedTarget)) close(false);
    });
    window.matchMedia("(min-width: 75rem)").addEventListener("change", (event) => {
      if (!event.matches) close(false);
    });
  }

  // docs/phase-1/prototype/src/ts/video.ts
  function initVideos() {
    for (const link of document.querySelectorAll("a[data-youtube]")) {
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

  // docs/phase-1/prototype/src/ts/main.ts
  document.documentElement.classList.add("js");
  initHeader();
  initMegaMenu();
  initDrawer();
  initGalleries();
  initVideos();
  initHome();
  initAnchors();
  initCopy();
  initMap();
  initMotion();
  initCountdowns();
  initBooking();
})();
