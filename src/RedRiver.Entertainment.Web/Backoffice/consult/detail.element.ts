// Chi tiết một yêu cầu: mọi trường là chữ thuần (không dùng unsafeHTML). Chép có chọn lọc từ redriverco (commit 9a80ed4):
// bỏ xóa và phiên bản, thêm ghi chú xử lý, ngày dự kiến, số khách.
import { UmbElementMixin } from "@umbraco-cms/backoffice/element-api";
import { css, html, LitElement, nothing } from "@umbraco-cms/backoffice/external/lit";
import { getRequest, resend, setStatus, type ConsultDetail, type Reply } from "./api";
import { day, emailColor, emailState, statuses, time } from "./labels";

export class RreConsultDetail extends UmbElementMixin(LitElement) {
  static properties = {
    requestId: { attribute: false },
    detail: { state: true },
    note: { state: true },
    notice: { state: true },
    failure: { state: true },
    busy: { state: true },
  };

  static styles = css`
    :host {
      display: grid;
      gap: var(--uui-size-space-5);
    }
    dl {
      display: grid;
      grid-template-columns: max-content 1fr;
      gap: var(--uui-size-space-3) var(--uui-size-space-5);
      margin: 0;
    }
    dt {
      font-weight: 700;
    }
    dd {
      margin: 0;
      overflow-wrap: anywhere;
    }
    .message {
      white-space: pre-wrap;
    }
    .actions {
      display: flex;
      flex-wrap: wrap;
      gap: var(--uui-size-space-3);
      align-items: center;
    }
    .actions + .actions,
    label + .actions {
      margin-top: var(--uui-size-space-4);
    }
    label {
      display: grid;
      gap: var(--uui-size-space-1);
    }
    .notice {
      border-left: 4px solid var(--uui-color-warning);
    }
  `;

  declare requestId: string;
  declare detail: ConsultDetail | null;
  declare note: string;
  declare notice: string;
  declare failure: string;
  declare busy: boolean;

  constructor() {
    super();
    this.requestId = "";
    this.detail = null;
    this.note = "";
    this.notice = "";
    this.failure = "";
    this.busy = false;
  }

  override connectedCallback() {
    super.connectedCallback();
    void this.load();
  }

  private async load() {
    this.failure = "";
    const result = await getRequest(this.requestId);
    this.detail = result.data;
    if (result.data) this.note = result.data.note ?? "";
    else
      this.failure =
        result.status === 404
          ? "Yêu cầu này không còn."
          : result.status === 403
            ? "Tài khoản này không có quyền xem yêu cầu tư vấn."
            : "Không tải được yêu cầu. Kiểm tra kết nối rồi thử lại.";
  }

  private async act(work: () => Promise<Reply<unknown>>, done: string, missing: string) {
    this.busy = true;
    this.notice = "";
    const result = await work();
    this.notice =
      result.status === 200 ? done : result.status === 404 ? missing : "Thao tác chưa thực hiện được. Thử lại sau.";
    await this.load();
    this.busy = false;
  }

  private change(status: string) {
    const detail = this.detail;
    if (!detail) return;
    void this.act(
      () => setStatus(detail.id, status, this.note),
      "Đã lưu trạng thái và ghi chú.",
      "Yêu cầu này không còn.",
    );
  }

  private send() {
    void this.act(() => resend(this.requestId), "Đã xếp email vào hàng đợi.", "Yêu cầu này chưa có email để gửi lại.");
  }

  private back() {
    this.dispatchEvent(new CustomEvent("rre-back"));
  }

  override render() {
    const detail = this.detail;
    return html`
      <div>
        <uui-button look="secondary" label="Quay lại danh sách" @click=${() => this.back()}></uui-button>
      </div>
      ${this.notice ? html`<uui-box class="notice" role="status">${this.notice}</uui-box>` : nothing}
      ${this.failure ? html`<uui-box role="alert">${this.failure}</uui-box>` : nothing}
      ${detail ? this.renderDetail(detail) : this.failure ? nothing : html`<uui-loader></uui-loader>`}
    `;
  }

  private renderDetail(detail: ConsultDetail) {
    const fields: [string, string | null][] = [
      ["Thời điểm", time(detail.receivedUtc)],
      ["Họ và tên", detail.name],
      ["Công ty/tổ chức", detail.organisation],
      ["Email", detail.email],
      ["Điện thoại", detail.phone],
      ["Nhu cầu", detail.needLabel],
      ["Chủ đề", detail.topic],
      ["Ngày dự kiến", detail.preferredDate ? day(detail.preferredDate) : null],
      ["Số khách", detail.guests === null ? null : String(detail.guests)],
      ["Ngôn ngữ", detail.culture === "en-US" ? "Tiếng Anh" : "Tiếng Việt"],
      ["Trang gửi", detail.source],
      ["Sửa lần cuối", detail.updatedUtc ? `${time(detail.updatedUtc)} — ${detail.updatedBy ?? ""}` : null],
    ];
    return html`
      <uui-box headline="Yêu cầu của khách">
        <dl>
          ${fields.map(
            ([name, value]) =>
              html`<dt>${name}</dt>
                <dd>${value ?? "—"}</dd>`,
          )}
          <dt>Nội dung</dt>
          <dd class="message">${detail.message}</dd>
        </dl>
      </uui-box>
      <uui-box headline="Xử lý">
        <label>
          Ghi chú nội bộ
          <uui-textarea
            label="Ghi chú nội bộ"
            maxlength="1000"
            .value=${this.note}
            @input=${(e: Event) => (this.note = String((e.target as HTMLTextAreaElement).value ?? ""))}
          ></uui-textarea>
        </label>
        <div class="actions">
          <span>Trạng thái: <strong>${statuses[detail.status] ?? detail.status}</strong></span>
          ${Object.entries(statuses).map(
            ([value, name]) =>
              html`<uui-button
                look=${value === detail.status ? "outline" : "secondary"}
                label=${value === detail.status ? `Lưu ghi chú (giữ ${name})` : `Chuyển sang ${name}`}
                ?disabled=${this.busy}
                @click=${() => this.change(value)}
              ></uui-button>`,
          )}
        </div>
      </uui-box>
      <uui-box headline="Email thông báo">
        ${detail.mail === null
          ? html`<p>Yêu cầu này không có email thông báo (chưa có người nhận hoặc là yêu cầu rác).</p>`
          : html`<dl>
              <dt>Tình trạng</dt>
              <dd><uui-tag color=${emailColor(detail.mail)}>${emailState(detail.mail)}</uui-tag></dd>
              <dt>Số lượt gửi</dt>
              <dd>${detail.mailAttempts}</dd>
              <dt>Gửi lúc</dt>
              <dd>${time(detail.mailSentUtc)}</dd>
              <dt>Loại lỗi</dt>
              <dd>${detail.mailError ?? "—"}</dd>
            </dl>`}
        <div class="actions">
          <uui-button
            look="primary"
            label="Gửi lại"
            ?disabled=${this.busy || detail.mail === null}
            @click=${() => this.send()}
          ></uui-button>
          <uui-button
            look="secondary"
            label="Tải lại"
            ?disabled=${this.busy}
            @click=${() => void this.load()}
          ></uui-button>
        </div>
      </uui-box>
    `;
  }
}

customElements.define("rre-consult-detail", RreConsultDetail);
