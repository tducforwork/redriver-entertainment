/** Vuốt ngang đủ dài: 1 sang ảnh sau, -1 về ảnh trước; còn lại 0. Đang phóng to thì kéo là cuộn ảnh, không chuyển ảnh. */
export function swipeStep(dx: number, dy: number, scale = 1): -1 | 0 | 1 {
  if (scale > 1 || Math.abs(dx) < 40 || Math.abs(dx) <= Math.abs(dy)) return 0;
  return dx < 0 ? 1 : -1;
}
