import { useEffect, useRef, useState, type ReactNode } from "react";

import {
    DepartmentFavoritesContext,
    type DepartmentFavorites,
} from "@/contexts/DepartmentFavoritesContext";
import {
    addFavoriteDepartment,
    getFavoriteDepartments,
    removeFavoriteDepartment,
} from "@/services/departmentService";

import type { Department } from "@/types/Department";

export function DepartmentFavoritesProvider({ children }: { children: ReactNode }) {
    const [favorites, setFavorites] = useState<DepartmentFavorites>({ status: "loading" });
    const [loadAttempt, setLoadAttempt] = useState(0);
    const [pendingIds, setPendingIds] = useState<ReadonlySet<string>>(() => new Set());
    const pending = useRef(new Set<string>());

    useEffect(() => {
        const controller = new AbortController();

        getFavoriteDepartments(controller.signal).then(
            (departments) => {
                if (!controller.signal.aborted) {
                    setFavorites({ status: "ready", departments });
                }
            },
            () => {
                if (!controller.signal.aborted) {
                    setFavorites({ status: "error" });
                }
            },
        );

        return () => controller.abort();
    }, [loadAttempt]);

    function reloadFavorites() {
        if (favorites.status === "error") {
            setFavorites({ status: "loading" });
            setLoadAttempt((attempt) => attempt + 1);
        }
    }

    async function toggleFavorite(department: Department) {
        const { id } = department;

        if (favorites.status !== "ready" || pending.current.has(id)) {
            return;
        }

        const isFavorite = favorites.departments.some((item) => item.id === id);
        pending.current.add(id);
        setPendingIds(new Set(pending.current));

        try {
            if (isFavorite) {
                await removeFavoriteDepartment(id);
            } else {
                await addFavoriteDepartment(id);
            }

            setFavorites((current) => {
                if (current.status !== "ready") {
                    return current;
                }

                const departments = isFavorite
                    ? current.departments.filter((item) => item.id !== id)
                    : [...current.departments, department].sort((a, b) =>
                        a.name.localeCompare(b.name, "pt-BR"),
                    );

                return { status: "ready", departments };
            });

            return isFavorite ? "removed" as const : "added" as const;
        } finally {
            pending.current.delete(id);
            setPendingIds(new Set(pending.current));
        }
    }

    return (
        <DepartmentFavoritesContext.Provider value={{ favorites, pendingIds, reloadFavorites, toggleFavorite }}>
            {children}
        </DepartmentFavoritesContext.Provider>
    );
}
