import react from "@vitejs/plugin-react";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { defineConfig } from "vite";

const rootDir = dirname(fileURLToPath(import.meta.url));

/** C6 smoke — izole Vite sunucusu (Admin host gerekmez). */
export default defineConfig({
  root: rootDir,
  plugins: [react()],
  server: {
    port: 5188,
    strictPort: true,
  },
  resolve: {
    alias: {
      "@canvas": resolve(rootDir, "../src"),
    },
  },
});
