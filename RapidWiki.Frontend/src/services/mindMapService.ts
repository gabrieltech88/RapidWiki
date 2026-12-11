import { api } from "@/api/api";
import type { EditableMindMap, MindMapData, MindMapPage, MindMapRevision, PublishedMindMap } from "@/types/MindMap";

const base = "/mapamental";
const path = (id: string) => `${base}/${encodeURIComponent(id)}`;

export async function listMindMaps(
    params: { page: number; search?: string; departamentoId?: string; rascunhos: boolean },
    signal: AbortSignal,
) {
    return (await api.get<MindMapPage>(base, { params, signal })).data;
}

export async function getPublishedMindMap(id: string, signal: AbortSignal) {
    return (await api.get<PublishedMindMap>(path(id), { signal })).data;
}

export async function getEditableMindMap(id: string, signal?: AbortSignal) {
    return (await api.get<EditableMindMap>(`${path(id)}/edicao`, { signal })).data;
}

export async function createMindMap(dados: MindMapData) {
    return (await api.post<EditableMindMap>(base, dados)).data;
}

export async function startMindMapRevision(id: string, versao: number) {
    return (await api.post<EditableMindMap>(`${path(id)}/revisao`, null, { params: { versao } })).data;
}

export async function saveMindMapDraft(id: string, revision: MindMapRevision, dados: MindMapData) {
    return (await api.put<EditableMindMap>(`${path(id)}/revisao`, { ...revision, dados })).data;
}

export async function publishMindMap(id: string, revision: MindMapRevision, sessao?: string) {
    return (await api.post<EditableMindMap>(`${path(id)}/publicacao`, revision, { params: { sessao } })).data;
}

export async function discardMindMapRevision(id: string, { revisaoId, versao }: MindMapRevision, sessao?: string) {
    await api.delete(`${path(id)}/revisao/${encodeURIComponent(revisaoId)}`, { params: { versao, sessao } });
}

export async function deleteMindMap(id: string, versao: number, sessao?: string) {
    await api.delete(path(id), { params: { versao, sessao } });
}

export function getMindMapExport(id: string, format: "pdf" | "svg",
    params: { versao: number; revisaoId?: string; papel?: string; orientacao?: string; fundo?: string },
    signal: AbortSignal,
) {
    return api.get<Blob>(`${path(id)}/${format}`, { responseType: "blob", params, signal });
}
