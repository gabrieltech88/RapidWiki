import { createContext } from "react";

import type { Department } from "@/types/Department";

export type DepartmentFavorites =
    | { status: "loading" | "error" }
    | { status: "ready"; departments: Department[] };

interface DepartmentFavoritesContextValue {
    favorites: DepartmentFavorites;
    pendingIds: ReadonlySet<string>;
    reloadFavorites: () => void;
    toggleFavorite: (department: Department) => Promise<"added" | "removed" | undefined>;
}

export const DepartmentFavoritesContext =
    createContext<DepartmentFavoritesContextValue | undefined>(undefined);
