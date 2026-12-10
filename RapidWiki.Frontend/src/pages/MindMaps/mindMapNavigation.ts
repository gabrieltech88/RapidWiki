export function mindMapCatalog(departmentId: string) {
    return `/departments/${encodeURIComponent(departmentId)}/mind-maps`;
}

export function mindMapOrigin(departmentId?: string | null, drafts = false) {
    const search = new URLSearchParams();
    if (departmentId) search.set("department", departmentId);
    if (drafts) search.set("from", "drafts");
    return search.size ? `?${search}` : "";
}

export function mindMapBack(search: URLSearchParams, departmentId?: string) {
    const origin = search.get("department") ?? departmentId;
    if (search.get("from") === "drafts") {
        return origin ? `${mindMapCatalog(origin)}?status=rascunhos` : "/drafts/mind-maps";
    }
    return origin ? mindMapCatalog(origin) : "/departments";
}
