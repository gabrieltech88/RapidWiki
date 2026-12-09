import { createContext, useContext } from "react";

export interface ToastMessage {
    type: "success" | "error" | "info" | "warning";
    message: string;
}

export const ToastContext = createContext<((toast: ToastMessage) => void) | null>(null);

export function useToast() {
    const notify = useContext(ToastContext);

    if (!notify) {
        throw new Error("useToast deve ser usado dentro de ToastProvider");
    }

    return notify;
}
