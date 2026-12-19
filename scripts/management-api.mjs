// Client Management API của Backoffice cho script phát triển (dựng cây mẫu, kiểm tra quyền).
// Chỉ nói chuyện với https://localhost; không ghi mật khẩu, cookie hay token ra đâu cả.
// Chạy bằng `node --use-system-ca` để tin chứng chỉ HTTPS dev.
import { createHash, randomBytes } from "node:crypto";
import fs from "node:fs";
import path from "node:path";

const apiRoot = "/umbraco/management/api/v1";
const clientId = "umbraco-back-office";

export function assertLocalhost(baseUrl) {
  const url = new URL(baseUrl);
  if (url.protocol !== "https:" || url.hostname !== "localhost" || url.username || url.password)
    throw new Error(`Chỉ được dùng https://localhost:<cổng>, không dùng ${url.protocol}//${url.hostname}`);
  return url;
}

export function readAdminSecrets() {
  const file = path.join(process.env.APPDATA, "Microsoft/UserSecrets/redriver-entertainment-development/secrets.json");
  const secrets = JSON.parse(fs.readFileSync(file, "utf8").replace(/^\uFEFF/, ""));
  return {
    email: secrets["Umbraco:CMS:Unattended:UnattendedUserEmail"],
    password: secrets["Umbraco:CMS:Unattended:UnattendedUserPassword"],
  };
}

export async function connect({ baseUrl, email, password }) {
  const origin = assertLocalhost(baseUrl).origin;
  const cookies = new Map();

  async function send(url, init = {}) {
    const headers = new Headers(init.headers);
    if (cookies.size) headers.set("cookie", [...cookies].map(([name, value]) => `${name}=${value}`).join("; "));
    const response = await fetch(origin + url, { ...init, headers, redirect: "manual" });
    for (const line of response.headers.getSetCookie()) {
      const pair = line.split(";", 1)[0];
      const split = pair.indexOf("=");
      cookies.set(pair.slice(0, split), pair.slice(split + 1));
    }
    return response;
  }

  const login = await send(`${apiRoot}/security/back-office/login`, {
    method: "POST",
    headers: { "content-type": "application/json" },
    body: JSON.stringify({ username: email, password }),
  });
  if (login.status !== 200) throw new Error(`Đăng nhập Backoffice thất bại (HTTP ${login.status})`);

  const verifier = randomBytes(32).toString("base64url");
  const redirectUri = `${origin}/umbraco/oauth_complete`;
  const query = new URLSearchParams({
    client_id: clientId,
    redirect_uri: redirectUri,
    response_type: "code",
    scope: "offline_access",
    state: randomBytes(16).toString("base64url"),
    code_challenge: createHash("sha256").update(verifier).digest("base64url"),
    code_challenge_method: "S256",
  });
  const authorize = await send(`${apiRoot}/security/back-office/authorize?${query}`);
  const code = new URL(authorize.headers.get("location") ?? "/", origin).searchParams.get("code");
  if (!code) throw new Error(`Không lấy được mã ủy quyền (HTTP ${authorize.status})`);

  const token = await send(`${apiRoot}/security/back-office/token`, {
    method: "POST",
    body: new URLSearchParams({
      grant_type: "authorization_code",
      client_id: clientId,
      redirect_uri: redirectUri,
      code,
      code_verifier: verifier,
    }),
  });
  if (token.status !== 200) throw new Error(`Không lấy được token (HTTP ${token.status})`);
  // Token thật nằm trong cookie; phần thân chỉ có giá trị giữ chỗ.
  const bearer = (await token.json()).access_token;

  return {
    async request(method, url, body) {
      const headers = { authorization: `Bearer ${bearer}` };
      const form = body instanceof FormData;
      if (body !== undefined && !form) headers["content-type"] = "application/json";
      const response = await send(apiRoot + url, {
        method,
        headers,
        body: body === undefined || form ? body : JSON.stringify(body),
      });
      const text = await response.text();
      const data = text && response.headers.get("content-type")?.includes("json") ? JSON.parse(text) : text || null;
      return { status: response.status, data, headers: response.headers };
    },
  };
}
