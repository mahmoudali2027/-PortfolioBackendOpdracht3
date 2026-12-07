import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],

  server: {
    proxy: {
      "/api": {
        target: "http://localhost:5258",
        changeOrigin: true
      },

      "/identity": {
        target: "http://localhost:5258",
        changeOrigin: true
      },

      "/auth": {
        target: "http://localhost:5258",
        changeOrigin: true
      }
    }
  }
});