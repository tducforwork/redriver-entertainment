/** Vuốt ngang đủ dài: 1 sang ảnh sau, -1 về ảnh trước; còn lại 0. */
export function swipeStep(dx: number, dy: number): -1 | 0 | 1 {
  if (Math.abs(dx) < 40 || Math.abs(dx) <= Math.abs(dy)) return 0;
  return dx < 0 ? 1 : -1;
}
