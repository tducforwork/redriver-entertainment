// Người nhận email tư vấn: một hộp thư chung và một ô riêng cho mỗi nhu cầu (để trống thì dùng hộp thư chung).
// Địa chỉ sai bị máy chủ từ chối cả lượt lưu và được liệt kê ở đây; không hiện mật khẩu hay cấu hình SMTP.
import { UmbElementMixin } from "@umbraco-cms/backoffice/element-api";
import { css, html, LitElement, nothing } from "@umbraco-cms/backoffice/external/lit";
import { getRecipients, saveRecipients, type Recipients } from "./api";
import { needs } from "./labels";

export class RreConsultRecipients extends UmbElementMixin(LitElement) {
  static properties = {
    general: { state: true },
    perNeed: { state: true },
    mailConfigured: { state: true },
    loading: { state: true },
    busy: { state: true },
    notice: { state: true },
    invalid: { state: true },
  };

  static styles = css`
    :host {
      display: block;
      padding: var(--uui-size-layout-1);
    }
    form {
      display: grid;
      gap: var(--uui-size-space-5);
      max-width: 40rem;
    }
    label {
      display: grid;
      gap: var(--uui-size-space-1);
    }
    .hint {
      margin: 0;
      color: var(--uui-color-text-alt);
    }
    .error {
      border-left: 4px solid var(--uui-color-danger);
    }
    .ok {
      border-left: 4px solid var(--uui-color-positive);
    }
    .warning {
      margin-bottom: var(--uui-size-space-5);
      border-left: 4px solid var(--uui-color-warning);
    }
  `;

  declare general: string;
  declare perNeed: Record<string, string>;
  declare mailConfigured: boolean;
  declare loading: boolean;
  declare busy: boolean;
  declare notice: string;
  declare invalid: string[];

  constructor() {
    super();
    this.general = "";
    this.perNeed = {};
    this.mailConfigured = true;
    this.loading = true;
    this.busy = false;
    this.notice = "";
    this.invalid = [];
  }

  override connectedCallback() {
    super.connectedCallback();
    void this.load();
  }

  private async load() {
    this.loading = true;
    const result = await getRecipients();
    this.loading = false;
    const data: Recipients | null = result.data;
    if (!data) {
      this.notice =
        result.status === 403 ? "Tài khoản này không có quyền xem người nhận." : "Không tải được cấu hình người nhận.";
      return;
    }
    this.general = data.general ?? "";
    this.perNeed = Object.fromEntries(needs.map(([code]) => [code, data.needs[code] ?? ""]));
    this.mailConfigured = data.mailConfigured;
  }

  private async save(event: Event) {
    event.preventDefault();
    this.busy = true;
    this.notice = "";
    this.invalid = [];
    const result = await saveRecipients(this.general, this.perNeed);
    this.busy = false;
    if (result.status === 200) {
      this.notice = "Đã lưu người nhận.";
    } else if (result.status === 400) {
      this.invalid = result.data?.invalid ?? [];
      this.notice =
        this.invalid.length > 0
          ? "Chưa lưu: có địa chỉ email không hợp lệ."
          : "Chưa lưu: danh sách quá dài (tối đa 1000 ký tự mỗi ô).";
    } else {
      this.notice = "Chưa lưu được. Thử lại sau.";
    }
  }

  private input(code: string | null, event: Event) {
    const value = String((event.target as HTMLInputElement).value ?? "");
    if (code === null) this.general = value;
    else this.perNeed = { ...this.perNeed, [code]: value };
  }

  override render() {
    if (this.loading) return html`<uui-loader></uui-loader>`;
    const failed = this.invalid.length > 0 || this.notice.startsWith("Chưa") || this.notice.startsWith("Không");
    return html`
      ${this.mailConfigured
        ? nothing
        : html`<uui-box class="warning" role="status"
            >Máy chủ chưa cấu hình gửi email (SMTP). Người nhận vẫn lưu được; email gửi khi máy chủ được cấu
            hình.</uui-box
          >`}
      <uui-box headline="Người nhận email tư vấn">
        <form @submit=${(e: Event) => void this.save(e)}>
          <p class="hint">Nhiều địa chỉ ngăn cách bằng dấu chấm phẩy hoặc dấu phẩy.</p>
          <label>
            Hộp thư chung (bắt buộc để nhận email)
            <uui-input
              label="Hộp thư chung"
              maxlength="1000"
              .value=${this.general}
              @input=${(e: Event) => this.input(null, e)}
            ></uui-input>
          </label>
          ${needs.map(
            ([code, name]) =>
              html`<label>
                ${name}
                <uui-input
                  label=${name}
                  maxlength="1000"
                  placeholder="Để trống: dùng hộp thư chung"
                  .value=${this.perNeed[code] ?? ""}
                  @input=${(e: Event) => this.input(code, e)}
                ></uui-input>
              </label>`,
          )}
          ${this.notice
            ? html`<uui-box class=${failed ? "error" : "ok"} role=${failed ? "alert" : "status"}
                >${this.notice}
                ${this.invalid.length > 0
                  ? html`<ul>
                      ${this.invalid.map((address) => html`<li>${address}</li>`)}
                    </ul>`
                  : nothing}</uui-box
              >`
            : nothing}
          <div>
            <uui-button type="submit" look="primary" label="Lưu" ?disabled=${this.busy}></uui-button>
          </div>
        </form>
      </uui-box>
    `;
  }
}

customElements.define("rre-consult-recipients", RreConsultRecipients);
