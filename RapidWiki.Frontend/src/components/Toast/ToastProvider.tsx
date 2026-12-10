import { CircleAlert, CircleCheck, Info, TriangleAlert, X } from "lucide-react";
import { useCallback, useEffect, useRef, useState, type ReactNode } from "react";
import { createPortal } from "react-dom";

import { ToastContext, type ToastMessage } from "@/contexts/ToastContext";

import styles from "./Toast.module.css";

interface ToastEntry extends ToastMessage {
    id: number;
}

const toastIcons = {
    success: CircleCheck,
    error: CircleAlert,
    info: Info,
    warning: TriangleAlert,
};

function Toast({ toast, remove }: { toast: ToastEntry; remove: (id: number) => void }) {
    const [closing, setClosing] = useState(false);
    const Icon = toastIcons[toast.type];

    useEffect(() => {
        const timeout = window.setTimeout(() => setClosing(true), 4000);
        return () => window.clearTimeout(timeout);
    }, []);

    return (
        <li
            className={styles.toast}
            data-type={toast.type}
            data-closing={closing}
            onAnimationEnd={(event) => {
                if (closing && event.target === event.currentTarget) {
                    remove(toast.id);
                }
            }}
        >
            <Icon className={styles.icon} size={19} aria-hidden="true" />
            <span>{toast.message}</span>
            <button type="button" aria-label="Fechar notificação" onClick={() => setClosing(true)}>
                <X size={16} aria-hidden="true" />
            </button>
        </li>
    );
}

export function ToastProvider({ children }: { children: ReactNode }) {
    const [toasts, setToasts] = useState<ToastEntry[]>([]);
    const nextId = useRef(0);

    const notify = useCallback((toast: ToastMessage) => {
        const id = nextId.current++;
        setToasts((current) =>
            current.some((entry) => entry.type === toast.type && entry.message === toast.message)
                ? current
                : [...current, { ...toast, id }],
        );
    }, []);

    function remove(id: number) {
        setToasts((current) => current.filter((toast) => toast.id !== id));
    }

    return (
        <ToastContext.Provider value={notify}>
            {children}
            {createPortal(
                <ul className={styles.viewport} aria-label="Notificações" aria-live="polite" role="list">
                    {toasts.map((toast) => <Toast key={toast.id} toast={toast} remove={remove} />)}
                </ul>,
                document.body,
            )}
        </ToastContext.Provider>
    );
}
