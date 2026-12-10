import { ToastProvider } from "@/components/Toast/ToastProvider";
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";

import App from "./App";

import { AuthProvider } from "@/contexts/AuthProvider";
import { ThemeProvider } from "@/contexts/ThemeProvider";

import "@/styles/global.css";

createRoot(
    document.getElementById("root")!
).render(
    <StrictMode>
        <ThemeProvider>
            <AuthProvider>
                <ToastProvider>
                    <App />
                </ToastProvider>
            </AuthProvider>
        </ThemeProvider>
    </StrictMode>
);