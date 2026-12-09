import { useEffect, useRef, useState, useSyncExternalStore } from "react";
import { Menu } from "lucide-react";
import { Outlet } from "react-router";
import clsx from "clsx";

import { Sidebar } from "@/components/Sidebar/Sidebar";
import { ToastProvider } from "@/components/Toast/ToastProvider";
import { DepartmentFavoritesProvider } from "@/contexts/DepartmentFavoritesProvider";
import { useAuth } from "@/hooks/useAuth";

import styles from "./AppLayout.module.css";

const mobileQuery = window.matchMedia("(max-width: 1024px)");

function subscribeToMobileLayout(onChange: () => void) {
    mobileQuery.addEventListener("change", onChange);
    return () => mobileQuery.removeEventListener("change", onChange);
}

function isMobileLayout() {
    return mobileQuery.matches;
}

function MobileNavigation() {
    const dialog = useRef<HTMLDialogElement>(null);
    const [isOpen, setIsOpen] = useState(false);

    useEffect(() => {
        if (!isOpen) {
            return;
        }

        const previousOverflow = document.body.style.overflow;
        document.body.style.overflow = "hidden";

        return () => {
            document.body.style.overflow = previousOverflow;
        };
    }, [isOpen]);

    function closeSidebar() {
        dialog.current?.close();
    }

    return (
        <>
            <header className={styles.mobileHeader}>
                <button
                    type="button"
                    className={styles.menuButton}
                    aria-label="Abrir menu"
                    aria-controls="mobile-navigation"
                    aria-expanded={isOpen}
                    onClick={() => {
                        dialog.current?.showModal();
                        setIsOpen(true);
                    }}
                >
                    <Menu size={20} aria-hidden="true" />
                </button>
                <span className={styles.mobileBrand}>RapidWiki</span>
            </header>

            <dialog
                id="mobile-navigation"
                ref={dialog}
                className={styles.mobileDrawer}
                aria-label="Menu da RapidWiki"
                onClose={() => setIsOpen(false)}
                onClick={(event) => {
                    if (event.target === event.currentTarget) {
                        closeSidebar();
                    }
                }}
            >
                <Sidebar onClose={closeSidebar} />
            </dialog>
        </>
    );
}

function NavigationLayout() {
    const [collapsed, setCollapsed] = useState(false);
    const isMobile = useSyncExternalStore(subscribeToMobileLayout, isMobileLayout);

    return (
        <div className={clsx(styles.layout, !isMobile && collapsed && styles.collapsed)}>
            {isMobile ? (
                <MobileNavigation />
            ) : (
                <Sidebar collapsed={collapsed} onToggleCollapsed={() => setCollapsed((value) => !value)} />
            )}

            <main className={styles.content}>
                <Outlet />
            </main>
        </div>
    );
}

export function AppLayout() {
    const { user } = useAuth();

    return (
        <DepartmentFavoritesProvider key={user?.id}>
            <ToastProvider>
                <NavigationLayout />
            </ToastProvider>
        </DepartmentFavoritesProvider>
    );
}
