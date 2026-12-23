// Tab "Gửi thư (SMTP)", chỉ quản trị viên: máy chủ gửi thư và gửi thư thử. Mật khẩu chỉ gửi lên, không bao giờ nhận về.
// Chép có chọn lọc từ redriverco (Backoffice/consult/mail-settings.element.ts, commit 9a80ed4): chỉ phần SMTP.
import { UmbElementMixin } from "@umbraco-cms/backoffice/element-api";
import { css, html, LitElement, nothing, type TemplateResult } from "@umbraco-cms/backoffice/external/lit";
import {
  getMailSettings,
  saveMailSettings,
  sendTestMail,
  type MailSecurity,
  type MailSettings,
  type MailSettingsInput,
} from "./api";
import { time } from "./labels";

const securities: [MailSecurity, string][] = [
  ["StartTls", "STARTTLS (thường dùng cổng 587)"],
  ["SslOnConnect", "SSL/TLS (thường dùng cổng 465)"],
  ["Auto", "Tự động"],
  ["None", "Không mã hóa (không khuyến nghị)"],
];

const testErrors: Record<string, string> = {
  auth: "Sai tài khoản hoặc mật khẩu. Với Gmail: bật xác minh 2 bước và dùng mật khẩu ứng dụng 16 ký tự, không dùng mật khẩu đăng nhập.",
  "auth-required": "Máy chủ yêu cầu đăng nhập: nhập tài khoản và mật khẩu.",
  "auth-unsupported":
    "Máy chủ không cho đăng nhập trên kết nối này: chọn STARTTLS hoặc SSL/TLS, hoặc bỏ trống tài khoản nếu máy chủ không cần đăng nhập.",
  tls: "Không bắt tay mã hóa được: kiểm tra kiểu mã hóa khớp với cổng (587 → STARTTLS, 465 → SSL/TLS).",
  connect:
    "Không kết nối được máy chủ SMTP: kiểm tra tên máy chủ, cổng, và máy chủ web có được kết nối ra cổng đó không.",
  sender: "Máy chủ SMTP từ chối địa chỉ gửi. Với Gmail, địa chỉ gửi phải là chính tài khoản Gmail.",
  recipient: "Máy chủ SMTP từ chối địa chỉ nhận.",
  rejected: "Máy chủ SMTP từ chối thư. Kiểm tra tài khoản và giới hạn gửi.",
  protocol: "Máy chủ SMTP trả lời không đúng giao thức: kiểm tra cổng và kiểu mã hóa.",
  "not-configured": "Chưa đủ cấu hình để gửi: cần máy chủ, cổng, địa chỉ gửi (và mật khẩu nếu có tài khoản).",
  rate: "Gửi thử quá nhiều lần. Đợi một phút rồi thử lại.",
};

export class RreMailSettings extends UmbElementMixin(LitElement) {
  static properties = {
    view: { state: true },
    form: { state: true },
    errors: { state: true },
    dirty: { state: true },
    busy: { state: true },
    notice: { state: true },
    failure: { state: true },
    testTo: { state: true },
    testResult: { state: true },
  };

  static styles = css`
    :host {
      display: block;
      max-width: 60rem;
      padding: var(--uui-size-layout-1);
    }
    uui-box {
      margin-bottom: var(--uui-size-space-5);
    }
    .grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(16rem, 1fr));
      gap: var(--uui-size-space-5);
    }
    label {
      display: grid;
      align-content: start;
      gap: var(--uui-size-space-1);
      font-weight: 600;
    }
    small,
    .hint,
    .error {
      margin: 0;
      font-weight: 400;
    }
    small,
    .hint {
      color: var(--uui-color-text-alt);
    }
    .error {
      color: var(--uui-color-danger);
    }
    uui-input,
    uui-select {
      width: 100%;
    }
    .row {
      display: flex;
      flex-wrap: wrap;
      gap: var(--uui-size-space-4);
      align-items: center;
      margin-top: var(--uui-size-space-5);
    }
    .row uui-input {
      width: 20rem;
      max-width: 100%;
    }
    .status {
      border-left: 4px solid var(--uui-color-warning);
    }
    .status.ok {
      border-left-color: var(--uui-color-positive);
    }
  `;

  declare view: MailSettings | null;
  declare form: MailSettingsInput;
  declare errors: Record<string, string>;
  declare dirty: boolean;
  declare busy: boolean;
  declare notice: string;
  declare failure: string;
  declare testTo: string;
  declare testResult: { ok: boolean; text: string } | null;

  constructor() {
    super();
    this.view = null;
    this.form = {
      host: "",
      port: 587,
      security: "StartTls",
      username: "",
      password: "",
      fromAddress: "",
      fromName: "",
    };
    this.errors = {};
    this.dirty = false;
    this.busy = false;
    this.notice = "";
    this.failure = "";
    this.testTo = "";
    this.testResult = null;
  }

  override connectedCallback() {
    super.connectedCallback();
    void this.load();
  }

  private async load() {
    this.busy = true;
    const result = await getMailSettings();
    this.busy = false;
    const view = result.data;
    if (result.status !== 200 || !view) {
      this.failure =
        result.status === 403
          ? "Chỉ quản trị viên được xem và sửa máy chủ gửi thư."
          : "Không tải được cấu hình. Kiểm tra kết nối rồi tải lại trang.";
      return;
    }
    this.failure = "";
    this.view = view;
    this.form = {
      host: view.host ?? "",
      port: view.port,
      security: view.security,
      username: view.username ?? "",
      password: "",
      fromAddress: view.fromAddress ?? "",
      fromName: view.fromName ?? "",
    };
    this.testTo ||= view.userEmail ?? "";
    this.dirty = false;
    this.errors = {};
    this.notice = "";
  }

  private set(part: Partial<MailSettingsInput>) {
    this.form = { ...this.form, ...part };
    this.dirty = true;
    this.notice = "";
    this.testResult = null;
  }

  private async save(event: Event) {
    event.preventDefault();
    this.busy = true;
    const result = await saveMailSettings(this.form);
    this.busy = false;
    if (result.status === 200) {
      await this.load();
      this.notice = "Đã lưu. Gửi một thư thử để kiểm tra.";
      return;
    }
    this.errors = result.data?.errors ?? {};
    this.notice =
      result.status === 400 ? "Chưa lưu: sửa các ô báo lỗi." : "Chưa lưu được. Kiểm tra kết nối rồi thử lại.";
  }

  private async test() {
    this.busy = true;
    this.testResult = null;
    const result = await sendTestMail(this.testTo);
    this.busy = false;
    if (result.status === 200 && result.data?.ok) {
      this.testResult = { ok: true, text: `Đã gửi thư thử tới ${this.testTo}. Kiểm tra hộp thư, cả mục Spam.` };
      return;
    }
    const text =
      result.status === 400
        ? "Nhập email nhận thư thử hợp lệ."
        : result.status !== 200
          ? "Không gọi được máy chủ. Kiểm tra kết nối rồi thử lại."
          : (testErrors[result.data?.code ?? ""] ?? "Gửi thử lỗi không xác định. Kiểm tra lại cấu hình.");
    this.testResult = { ok: false, text };
  }

  private field(
    name: "host" | "port" | "username" | "password" | "fromAddress" | "fromName",
    label: string,
    hint: string,
    type: "text" | "number" | "password" = "text",
  ): TemplateResult {
    const change = (event: Event) => {
      const value = String((event.target as HTMLInputElement).value ?? "");
      this.set(name === "port" ? { port: Number(value) || 0 } : { [name]: value });
    };
    return html`<label>
      ${label}
      <uui-input
        label=${label}
        type=${type}
        autocomplete=${type === "password" ? "new-password" : "off"}
        .value=${String(this.form[name])}
        @input=${change}
      ></uui-input>
      ${this.errors[name] ? html`<span class="error" role="alert">${this.errors[name]}</span>` : nothing}
      ${hint ? html`<small>${hint}</small>` : nothing}
    </label>`;
  }

  override render() {
    if (this.failure) return html`<uui-box><p class="error" role="alert">${this.failure}</p></uui-box>`;
    if (!this.view) return html`<uui-loader></uui-loader>`;
    return html`${this.renderStatus(this.view)} ${this.renderForm(this.view)} ${this.renderTest()}`;
  }

  private renderStatus(view: MailSettings) {
    const source = view.fromBackoffice
      ? `Lưu lần cuối ${time(view.updatedUtc)}${view.updatedBy ? ` bởi ${view.updatedBy}` : ""}.`
      : "Đang dùng cấu hình đặt sẵn trên máy chủ. Lưu ở đây thì website dùng cấu hình này thay thế.";
    return html`<uui-box class="status ${view.canSend ? "ok" : ""}">
      <uui-tag color=${view.canSend ? "positive" : "warning"}
        >${view.canSend ? "Đủ cấu hình" : "Chưa đủ cấu hình"}</uui-tag
      >
      ${source}
      ${view.passwordUnreadable
        ? html`<p class="error" role="alert">
            Mật khẩu đã lưu không đọc được nữa vì khóa mã hóa trên máy chủ đã đổi. Nhập lại mật khẩu rồi lưu.
          </p>`
        : nothing}
    </uui-box>`;
  }

  private renderForm(view: MailSettings) {
    return html`<uui-box headline="Máy chủ gửi thư (SMTP)">
      <uui-button
        slot="header-actions"
        look="secondary"
        compact
        label="Điền nhanh Gmail"
        @click=${() => this.set({ host: "smtp.gmail.com", port: 587, security: "StartTls" })}
      ></uui-button>
      <form @submit=${(event: Event) => void this.save(event)}>
        <div class="grid">
          ${this.field("host", "Máy chủ SMTP", "Ví dụ smtp.gmail.com")} ${this.field("port", "Cổng", "", "number")}
          <label>
            Mã hóa
            <uui-select
              label="Mã hóa"
              .options=${securities.map(([value, name]) => ({ value, name, selected: value === this.form.security }))}
              @change=${(event: Event) =>
                this.set({ security: (event.target as HTMLSelectElement).value as MailSecurity })}
            ></uui-select>
            ${this.errors["security"]
              ? html`<span class="error" role="alert">${this.errors["security"]}</span>`
              : nothing}
          </label>
          ${this.field(
            "username",
            "Tài khoản",
            "Thường là email dùng để gửi. Để trống nếu máy chủ không cần đăng nhập.",
          )}
          ${this.field(
            "password",
            "Mật khẩu",
            view.hasPassword
              ? "Đã lưu. Để trống nếu giữ nguyên; đổi máy chủ hoặc tài khoản thì phải nhập lại."
              : "Gmail: dùng mật khẩu ứng dụng 16 ký tự, cần bật xác minh 2 bước.",
            "password",
          )}
          ${this.field("fromAddress", "Địa chỉ gửi", "Gmail: chính tài khoản Gmail ở trên.")}
          ${this.field("fromName", "Tên người gửi", "Tên người nhận thấy ở ô “Từ”.")}
        </div>
        <div class="row">
          <uui-button type="submit" look="primary" label="Lưu" ?disabled=${this.busy || !this.dirty}></uui-button>
          <uui-button
            look="secondary"
            label="Hoàn tác"
            ?disabled=${this.busy || !this.dirty}
            @click=${() => void this.load()}
          ></uui-button>
          <span role="status">${this.notice}</span>
        </div>
      </form>
    </uui-box>`;
  }

  private renderTest() {
    return html`<uui-box headline="Gửi thư thử">
      <p class="hint">
        ${this.dirty ? "Có thay đổi chưa lưu: lưu trước rồi gửi thử." : "Gửi bằng cấu hình đã lưu."} Người nhận thư tư
        vấn đặt ở tab “Người nhận”.
      </p>
      <div class="row">
        <uui-input
          label="Email nhận thư thử"
          placeholder="Email nhận thư thử"
          .value=${this.testTo}
          @input=${(event: Event) => (this.testTo = String((event.target as HTMLInputElement).value ?? "").trim())}
        ></uui-input>
        <uui-button
          look="secondary"
          label="Gửi thư thử"
          ?disabled=${this.busy || this.dirty || !this.testTo}
          @click=${() => void this.test()}
        ></uui-button>
      </div>
      <p class=${this.testResult?.ok ? "" : "error"} role="status">${this.testResult?.text ?? ""}</p>
    </uui-box>`;
  }
}

customElements.define("rre-mail-settings", RreMailSettings);
