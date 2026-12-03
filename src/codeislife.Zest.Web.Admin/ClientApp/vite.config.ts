import tailwindcss from "@tailwindcss/vite";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { defineConfig } from "vite";

const rootDir = dirname(fileURLToPath(import.meta.url));

export default defineConfig({
  plugins: [tailwindcss()],
  build: {
    outDir: resolve(rootDir, "../wwwroot/assets"),
    // false: packages/zest-canvas çıktısını silme
    emptyOutDir: false,
    manifest: true,
    rollupOptions: {
      input: {
        "admin-core": resolve(rootDir, "src/admin-core.ts"),
      },
      output: {
        entryFileNames: "[name].js",
        assetFileNames: "[name][extname]",
        chunkFileNames: "chunks/[name].js",
      },
    },
  },
});
