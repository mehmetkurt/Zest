import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { defineConfig } from "vitest/config";

const rootDir = dirname(fileURLToPath(import.meta.url));

/** Admin wwwroot/assets — shell admin-core ile yan yana. */
const adminAssets = resolve(rootDir, "../../src/codeislife.Zest.Web.Admin/wwwroot/assets");

export default defineConfig({
  plugins: [react(), tailwindcss()],
  test: {
    environment: "node",
    include: ["src/**/*.test.ts"],
    // C6: focusTrap.dom.test.ts → @vitest-environment happy-dom
  },
  build: {
    // Cross-browser baseline — package.json browserslist ile uyumlu modern ESM
    target: ["es2022", "chrome109", "firefox115", "safari16"],
    outDir: adminAssets,
    emptyOutDir: false,
    // Ayrı manifest — admin-core .vite/manifest.json üzerine yazılmaz
    manifest: "zest-canvas.manifest.json",
    cssCodeSplit: true,
    rollupOptions: {
      input: {
        "zest-canvas": resolve(rootDir, "src/main.tsx"),
        "zest-preview": resolve(rootDir, "src/preview/main.tsx"),
      },
      output: {
        entryFileNames: "[name].js",
        assetFileNames: (info) => {
          const names = info.names ?? [];
          const fromPreview =
            names.some((n) => n.includes("preview")) ||
            info.name?.includes("preview");
          if (names.some((n) => n.endsWith(".css")) || info.name?.endsWith(".css")) {
            return fromPreview ? "zest-preview.css" : "zest-canvas.css";
          }
          return fromPreview
            ? "zest-preview-[name][extname]"
            : "zest-canvas-[name][extname]";
        },
        chunkFileNames: "chunks/[name].js",
      },
    },
  },
});
