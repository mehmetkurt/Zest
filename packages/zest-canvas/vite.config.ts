import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { defineConfig } from "vite";

const rootDir = dirname(fileURLToPath(import.meta.url));

/** Admin wwwroot/assets — shell admin-core ile yan yana. */
const adminAssets = resolve(rootDir, "../../src/codeislife.Zest.Web.Admin/wwwroot/assets");

export default defineConfig({
  plugins: [react(), tailwindcss()],
  build: {
    outDir: adminAssets,
    emptyOutDir: false,
    // Ayrı manifest — admin-core .vite/manifest.json üzerine yazılmaz
    manifest: "zest-canvas.manifest.json",
    cssCodeSplit: false,
    rollupOptions: {
      input: {
        "zest-canvas": resolve(rootDir, "src/main.tsx"),
      },
      output: {
        entryFileNames: "[name].js",
        assetFileNames: (info) => {
          const names = info.names ?? [];
          if (names.some((n) => n.endsWith(".css")) || info.name?.endsWith(".css")) {
            return "zest-canvas.css";
          }
          return "zest-canvas-[name][extname]";
        },
        chunkFileNames: "chunks/[name].js",
      },
    },
  },
});
