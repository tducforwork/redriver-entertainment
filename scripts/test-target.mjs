// Chặn công cụ kiểm thử chạy nhầm vào Staging/Production (P10). Chỉ nhận máy phát triển.
const LOCAL_HOSTS = new Set(["localhost", "127.0.0.1", "[::1]"]);

/** Trả URL nếu địa chỉ là máy phát triển; ngược lại ném lỗi. */
export function assertLocalTarget(baseUrl) {
  let url;
  try {
    url = new URL(baseUrl);
  } catch {
    throw new Error("Địa chỉ không hợp lệ; công cụ kiểm thử chỉ chạy với localhost");
  }
  if (!LOCAL_HOSTS.has(url.hostname) || url.username || url.password)
    throw new Error("Địa chỉ không phải localhost; công cụ kiểm thử từ chối chạy");
  return url;
}
