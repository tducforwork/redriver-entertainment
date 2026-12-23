// Gọi API tư vấn bằng HTTP client của Backoffice để tự gắn token đăng nhập. Không có thao tác xóa.
import { umbHttpClient } from "@umbraco-cms/backoffice/http-client";

const root = "/umbraco/management/api/v1/redriver/consult";
// Client của Backoffice mặc định ném lỗi và bỏ mất mã trạng thái; tắt đi để phân biệt 400, 403, 404.
const common = { security: [{ scheme: "bearer" as const, type: "http" as const }], throwOnError: false as const };
const json = { "Content-Type": "application/json" };

export interface ConsultRow {
  id: string;
  receivedUtc: string;
  name: string;
  organisation: string | null;
  email: string | null;
  phone: string | null;
  need: string;
  needLabel: string;
  preferredDate: string | null;
  guests: number | null;
  status: string;
  mail: string | null;
}

export interface ConsultList {
  items: ConsultRow[];
  total: number;
  page: number;
  pageSize: number;
  warning: string | null;
}

export interface ConsultDetail {
  id: string;
  receivedUtc: string;
  name: string;
  organisation: string | null;
  email: string | null;
  phone: string | null;
  need: string;
  needLabel: string;
  topic: string | null;
  preferredDate: string | null;
  guests: number | null;
  message: string;
  culture: string;
  source: string | null;
  status: string;
  note: string | null;
  updatedUtc: string | null;
  updatedBy: string | null;
  mail: string | null;
  mailAttempts: number;
  mailError: string | null;
  mailSentUtc: string | null;
}

export interface ConsultFilter {
  from: string;
  to: string;
  need: string;
  status: string;
  emailFailed: boolean;
  search: string;
  page: number;
}

export interface Recipients {
  general: string | null;
  needs: Record<string, string | null>;
  mailConfigured: boolean;
}

export interface Rejected {
  invalid: string[];
}

export interface Reply<T> {
  status: number;
  data: T | null;
}

async function reply<T>(request: Promise<unknown>): Promise<Reply<T>> {
  try {
    const result = (await request) as { response?: Response; data?: unknown; error?: unknown };
    const response = result.response;
    const body = response?.ok ? result.data : result.error;
    return { status: response?.status ?? 0, data: (body as T) ?? null };
  } catch {
    return { status: 0, data: null };
  }
}

export function listRequests(filter: ConsultFilter): Promise<Reply<ConsultList>> {
  const query = new URLSearchParams({ page: String(filter.page), emailFailed: String(filter.emailFailed) });
  for (const key of ["from", "to", "need", "status", "search"] as const) {
    if (filter[key]) query.set(key, filter[key]);
  }
  return reply(umbHttpClient.get({ ...common, url: `${root}/requests?${query}` }));
}

export function getRequest(id: string): Promise<Reply<ConsultDetail>> {
  return reply(umbHttpClient.get({ ...common, url: `${root}/requests/${id}` }));
}

export function setStatus(id: string, status: string, note: string): Promise<Reply<unknown>> {
  return reply(
    umbHttpClient.put({ ...common, url: `${root}/requests/${id}/status`, body: { status, note }, headers: json }),
  );
}

export function resend(id: string): Promise<Reply<unknown>> {
  return reply(umbHttpClient.post({ ...common, url: `${root}/requests/${id}/resend` }));
}

export function getRecipients(): Promise<Reply<Recipients>> {
  return reply(umbHttpClient.get({ ...common, url: `${root}/recipients` }));
}

export function saveRecipients(general: string, needs: Record<string, string>): Promise<Reply<Rejected>> {
  return reply(umbHttpClient.put({ ...common, url: `${root}/recipients`, body: { general, needs }, headers: json }));
}

// Máy chủ gửi thư (chỉ quản trị viên).
const mailRoot = "/umbraco/management/api/v1/redriver/mail-settings";

export type MailSecurity = "Auto" | "StartTls" | "SslOnConnect" | "None";

export interface MailSettings {
  fromBackoffice: boolean;
  host: string | null;
  port: number;
  security: MailSecurity;
  username: string | null;
  hasPassword: boolean;
  passwordUnreadable: boolean;
  fromAddress: string | null;
  fromName: string | null;
  canSend: boolean;
  updatedUtc: string | null;
  updatedBy: string | null;
  userEmail: string | null;
}

export interface MailSettingsInput {
  host: string;
  port: number;
  security: MailSecurity;
  username: string;
  password: string;
  fromAddress: string;
  fromName: string;
}

export function getMailSettings(): Promise<Reply<MailSettings>> {
  return reply(umbHttpClient.get({ ...common, url: mailRoot }));
}

export function saveMailSettings(body: MailSettingsInput): Promise<Reply<{ errors?: Record<string, string> }>> {
  return reply(umbHttpClient.put({ ...common, url: mailRoot, body: { ...body }, headers: json }));
}

export function sendTestMail(to: string): Promise<Reply<{ ok?: boolean; code?: string | null }>> {
  return reply(umbHttpClient.post({ ...common, url: `${mailRoot}/test`, body: { to }, headers: json }));
}
