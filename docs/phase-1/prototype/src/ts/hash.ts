// Neo có ký tự % sai thì dùng nguyên chuỗi thay vì ném lỗi.
export function hashId(hash: string): string {
  const raw = hash.slice(1);
  try {
    return decodeURIComponent(raw);
  } catch {
    return raw;
  }
}
