// Danh sách yêu cầu tư vấn; dữ liệu khách chỉ chèn dạng chữ thuần. Chép có chọn lọc từ redriverco (commit 9a80ed4).
import { UmbElementMixin } from "@umbraco-cms/backoffice/element-api";
import { css, html, LitElement, nothing } from "@umbraco-cms/backoffice/external/lit";
import { listRequests, type ConsultFilter, type ConsultList } from "./api";
import "./detail.element";
import { day, emailColor, emailState, needs, statuses, time, warnings } from "./labels";

const empty: ConsultFilter = { from: "", to: "", need: "", status: "", emailFailed: false, search: "", page: 1 };

const options = (all: string, entries: [string, string][], current: string) =>
  [["", all], ...entries].map(([value, name]) => ({ value, name, selected: value === current }));

export class RreConsultDashboard extends UmbElementMixin(LitElement) {
  static properties = {
    filter: { state: true },
    list: { state: true },
    loading: { state: true },
    failure: { state: true },
    selected: { state: true },
  };

  static styles = css`
    :host {
      display: block;
      padding: var(--uui-size-layout-1);
    }
    .filters {
      display: flex;
      flex-wrap: wrap;
      gap: var(--uui-size-space-4);
      align-items: end;
      margin-bottom: var(--uui-size-space-5);
    }
    .filters label {
      display: grid;
      gap: var(--uui-size-space-1);
    }
    .warning {
      display: block;
      margin-bottom: var(--uui-size-space-5);
      border-left: 4px solid var(--uui-color-warning);
    }
    uui-pagination {
      display: block;
      margin-top: var(--uui-size-space-5);
    }
    .state {
      padding: var(--uui-size-space-5) 0;
    }
  `;

  declare filter: ConsultFilter;
  declare list: ConsultList | null;
  declare loading: boolean;
  declare failure: string;
  declare selected: string;

  private run = 0;

  constructor() {
    super();
    this.filter = { ...empty };
    this.list = null;
    this.loading = true;
    this.failure = "";
    this.selected = "";
  }

  override connectedCallback() {
    super.connectedCallback();
    void this.load();
  }

  private async load() {
    const run = ++this.run;
    this.loading = true;
    this.failure = "";
    const result = await listRequests(this.filter);
    // Kết quả của bộ lọc cũ về muộn thì bỏ.
    if (run !== this.run) return;
    this.loading = false;
    this.list = result.data;
    if (!result.data) {
      this.failure =
        result.status === 403
          ? "Tài khoản này không có quyền xem yêu cầu tư vấn."
          : "Không tải được danh sách. Kiểm tra kết nối rồi bấm “Tải lại”.";
      return;
    }
    // Xóa hết dòng của trang cuối thì lùi về trang còn dữ liệu.
    const pages = Math.max(1, Math.ceil(result.data.total / result.data.pageSize));
    if (this.filter.page > pages) this.change({ page: pages });
  }

  private change(part: Partial<ConsultFilter>) {
    this.filter = { ...this.filter, page: 1, ...part };
    void this.load();
  }

  private value(event: Event): string {
    return String((event.target as HTMLInputElement).value ?? "");
  }

  private back() {
    this.selected = "";
    void this.load();
  }

  override render() {
    if (this.selected) {
      return html`<rre-consult-detail .requestId=${this.selected} @rre-back=${() => this.back()}></rre-consult-detail>`;
    }
    const warning = this.list?.warning;
    return html`
      ${warning ? html`<uui-box class="warning" role="status">${warnings[warning] ?? warning}</uui-box>` : nothing}
      <uui-box headline="Yêu cầu tư vấn"> ${this.renderFilters()} ${this.renderRows()} </uui-box>
    `;
  }

  private renderFilters() {
    const filter = this.filter;
    return html`<div class="filters">
      <label>
        Từ ngày
        <uui-input
          type="date"
          label="Từ ngày"
          .value=${filter.from}
          @change=${(e: Event) => this.change({ from: this.value(e) })}
        ></uui-input>
      </label>
      <label>
        Đến ngày
        <uui-input
          type="date"
          label="Đến ngày"
          .value=${filter.to}
          @change=${(e: Event) => this.change({ to: this.value(e) })}
        ></uui-input>
      </label>
      <label>
        Nhu cầu
        <uui-select
          label="Nhu cầu"
          .options=${options("Tất cả", needs, filter.need)}
          @change=${(e: Event) => this.change({ need: this.value(e) })}
        ></uui-select>
      </label>
      <label>
        Trạng thái
        <uui-select
          label="Trạng thái"
          .options=${options("Tất cả", Object.entries(statuses), filter.status)}
          @change=${(e: Event) => this.change({ status: this.value(e) })}
        ></uui-select>
      </label>
      <label>
        Tìm theo tên, email, điện thoại
        <uui-input
          label="Tìm theo tên, email, điện thoại"
          maxlength="100"
          .value=${filter.search}
          @change=${(e: Event) => this.change({ search: this.value(e) })}
        ></uui-input>
      </label>
      <uui-toggle
        label="Email lỗi"
        ?checked=${filter.emailFailed}
        @change=${(e: Event) => this.change({ emailFailed: (e.target as HTMLInputElement).checked })}
      ></uui-toggle>
      <uui-button look="secondary" label="Xóa bộ lọc" @click=${() => this.change({ ...empty })}></uui-button>
      <uui-button look="secondary" label="Tải lại" @click=${() => void this.load()}></uui-button>
    </div>`;
  }

  private renderRows() {
    if (this.loading) return html`<div class="state" role="status"><uui-loader></uui-loader> Đang tải…</div>`;
    if (this.failure) return html`<div class="state" role="alert">${this.failure}</div>`;
    const list = this.list;
    if (!list || list.total === 0)
      return html`<div class="state" role="status">Không có yêu cầu nào khớp bộ lọc.</div>`;
    const pages = Math.ceil(list.total / list.pageSize);
    return html`
      <p>${list.total} yêu cầu, mới nhất trước.</p>
      <uui-table aria-label="Yêu cầu tư vấn">
        <uui-table-head>
          <uui-table-head-cell>Thời điểm</uui-table-head-cell>
          <uui-table-head-cell>Họ và tên</uui-table-head-cell>
          <uui-table-head-cell>Nhu cầu</uui-table-head-cell>
          <uui-table-head-cell>Ngày dự kiến</uui-table-head-cell>
          <uui-table-head-cell>Số khách</uui-table-head-cell>
          <uui-table-head-cell>Trạng thái</uui-table-head-cell>
          <uui-table-head-cell>Email</uui-table-head-cell>
        </uui-table-head>
        ${list.items.map(
          (row) =>
            html`<uui-table-row>
              <uui-table-cell>${time(row.receivedUtc)}</uui-table-cell>
              <uui-table-cell>
                <uui-button
                  look="placeholder"
                  compact
                  label="Xem yêu cầu của ${row.name}"
                  @click=${() => (this.selected = row.id)}
                  >${row.name}</uui-button
                >
              </uui-table-cell>
              <uui-table-cell>${row.needLabel}</uui-table-cell>
              <uui-table-cell>${day(row.preferredDate)}</uui-table-cell>
              <uui-table-cell>${row.guests ?? "—"}</uui-table-cell>
              <uui-table-cell>${statuses[row.status] ?? row.status}</uui-table-cell>
              <uui-table-cell><uui-tag color=${emailColor(row.mail)}>${emailState(row.mail)}</uui-tag></uui-table-cell>
            </uui-table-row>`,
        )}
      </uui-table>
      ${pages > 1
        ? html`<uui-pagination
            .current=${list.page}
            .total=${pages}
            @change=${(e: Event) => this.change({ page: (e.target as unknown as { current: number }).current })}
          ></uui-pagination>`
        : nothing}
    `;
  }
}

customElements.define("rre-consult-dashboard", RreConsultDashboard);
