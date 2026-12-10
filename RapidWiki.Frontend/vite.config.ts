import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import path from "path";

export default defineConfig({
    plugins: [react()],
    optimizeDeps: { include: ["elkjs/lib/elk-api.js"] },
    resolve: {
        alias: {
            "@": path.resolve(__dirname, "./src"),
        },
    },
});

