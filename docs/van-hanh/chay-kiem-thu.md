# Chạy kiểm thử e2e, hiệu năng và truy cập (máy phát triển)

**Task:** P10. Chỉ chạy với website **development ở localhost**; mọi công cụ gọi `assertLocalTarget`
(`scripts/test-target.mjs`) và từ chối địa chỉ khác. Không chạy với Staging/Production.

## Chuẩn bị

1. Dùng SDK đúng phiên bản: `. ./scripts/Initialize-Environment.ps1` (PowerShell).
2. Dựng bản Release và chạy website (cấu hình `rrent` trong `.claude/launch.json`, hoặc
   `dotnet run --project src/RedRiver.Entertainment.Web -c Release --no-build --no-launch-profile --urls "https://localhost:44397;http://localhost:5180"` với `ASPNETCORE_ENVIRONMENT=Development`).
3. Một lần: `npx playwright install chromium firefox webkit` (tải khoảng vài trăm MB mỗi trình duyệt, ngoài Git).
   Chrome và Edge dùng bản đã cài trên máy (kênh `chrome`, `msedge`).

## Lệnh

| Lệnh                      | Việc                                                          | Kết quả lưu ở                   |
| ------------------------- | ------------------------------------------------------------- | ------------------------------- |
| `npm run test:e2e`        | Playwright, mọi trình duyệt; `--project=chromium` để chạy một | `artifacts/phase-10/e2e-*`      |
| `npm run perf:lighthouse` | Lighthouse mobile 3 lần mỗi trang, lấy trung vị               | `artifacts/phase-10/lighthouse` |
| `npm run check:a11y`      | Quét axe-core WCAG 2.2 AA trên trang chính                    | `artifacts/phase-10/a11y`       |

Đặt `E2E_BASE_URL` nếu website chạy ở cổng khác (vẫn phải là localhost). Các lệnh này **không** nằm trong
`npm run check` vì cần website đang chạy; `npm run check` chỉ chạy test thuần của script.

## Lưu ý

- Số đo hiệu năng phụ thuộc máy; biên bản ghi cấu hình máy và phiên bản trình duyệt. Số đo ở development không dùng làm số
  production.
- WebKit của Playwright **không phải Safari**; Safari/iPhone thật nằm trong `docs/phase-10/danh-sach-thu-tay.md`.
- Không ghi họ tên, điện thoại, email của người thật vào dữ liệu thử; không đưa kết quả trong `artifacts/` vào Git.
