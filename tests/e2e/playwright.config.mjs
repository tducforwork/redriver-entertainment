// Cấu hình kiểm thử e2e (P10). Chỉ chạy với website development ở localhost.
import { defineConfig } from "@playwright/test";
import { assertLocalTarget } from "../../scripts/test-target.mjs";

const baseURL = assertLocalTarget(process.env.E2E_BASE_URL ?? "https://localhost:44397").origin;

export default defineConfig({
  testDir: ".",
  testMatch: "*.spec.mjs",
  outputDir: "../../artifacts/phase-10/e2e-results",
  reporter: [["list"], ["html", { outputFolder: "../../artifacts/phase-10/e2e-report", open: "never" }]],
  fullyParallel: false,
  workers: 1,
  retries: 0,
  timeout: 60_000,
  use: { baseURL, ignoreHTTPSErrors: true, trace: "retain-on-failure" },
  projects: [
    { name: "chromium", use: { browserName: "chromium", channel: "chrome" } },
    { name: "msedge", use: { browserName: "chromium", channel: "msedge" } },
    { name: "firefox", use: { browserName: "firefox" } },
    { name: "webkit", use: { browserName: "webkit" } },
  ],
});
