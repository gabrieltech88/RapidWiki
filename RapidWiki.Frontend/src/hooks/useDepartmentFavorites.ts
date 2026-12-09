import { useContext } from "react";

import { DepartmentFavoritesContext } from "@/contexts/DepartmentFavoritesContext";

export function useDepartmentFavorites() {
    const context = useContext(DepartmentFavoritesContext);

    if (!context) {
        throw new Error("useDepartmentFavorites must be used inside DepartmentFavoritesProvider");
    }

    return context;
}
