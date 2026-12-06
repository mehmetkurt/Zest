import { defineConfig, devices } from "@playwright/test";

/**
 * C6 cross-browser smoke — Desktop Chrome/Firefox/WebKit + iPhone Safari emulation.
 * Gerçek cihaz iOS Safari bu CI/agent ortamında yok; WebKit + iPhone projesi proxy.
 */
export default defineConfig({
  testDir: "./smoke",
  testMatch: "**/*.smoke.spec.ts",
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: [["list"]],
  timeout: 45_000,
  use: {
    baseURL: "http://127.0.0.1:5188",
    trace: "on-first-retry",
  },
  webServer: {
    command: "npx vite --config smoke/vite.smoke.config.ts --host 127.0.0.1",
    url: "http://127.0.0.1:5188",
    reuseExistingServer: !process.env.CI,
    timeout: 60_000,
  },
  projects: [
    { name: "chromium", use: { ...devices["Desktop Chrome"] } },
    { name: "firefox", use: { ...devices["Desktop Firefox"] } },
    { name: "webkit", use: { ...devices["Desktop Safari"] } },
    {
      name: "ios-safari",
      use: { ...devices["iPhone 13"] },
    },
  ],
});
