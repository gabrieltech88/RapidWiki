import { equalMindMapValue } from "@/lib/mind-map-history";
import type { MindMapConnection, MindMapData, MindMapNode } from "@/types/MindMap";

type Fields = Record<string, unknown>;
type Collection = "nos" | "conexoes" | "dados" | "documento";
export interface MapChange { colecao: Collection; id: string; antes: Fields | null; depois: Fields | null }
export interface MapOperation { id: string; versaoEsperada: number; tipo: "editar" | "desfazer" | "refazer"; alteracoes: MapChange[] }
export interface MapProjection {
    id: string;
    versaoAnterior: number;
    versao: number;
    alteracoes: { colecao: Collection; id: string; valor: Fields | null }[];
}

const emptyId = "00000000-0000-0000-0000-000000000000";
const metadata = ({ titulo, descricao, departamentosIds }: MindMapData) => ({ titulo, descricao, departamentosIds });
const docFields = ({ conteudo }: MindMapData) => ({ noCentralId: conteudo.noCentralId, schemaVersion: conteudo.schemaVersion });

function fieldChanges(colecao: Collection, id: string, before: Fields, after: Fields): MapChange[] {
    const keys = [...new Set([...Object.keys(before), ...Object.keys(after)])]
        .filter(field => field !== "id" && !equalMindMapValue(before[field], after[field]));
    if (!keys.length) return [];
    return [{ colecao, id,
        antes: Object.fromEntries(keys.map(key => [key, before[key] ?? null])),
        depois: Object.fromEntries(keys.map(key => [key, after[key] ?? null])),
    }];
}

function entityChanges(colecao: "nos" | "conexoes", before: (MindMapNode | MindMapConnection)[], after: (MindMapNode | MindMapConnection)[]) {
    const prior = new Map(before.map(entity => [entity.id, entity]));
    const changes = after.flatMap(entity => {
        const existing = prior.get(entity.id);
        prior.delete(entity.id);
        return existing ? fieldChanges(colecao, entity.id, { ...existing }, { ...entity })
            : [{ colecao, id: entity.id, antes: null, depois: { ...entity } }];
    });
    for (const [id, entity] of prior) changes.push({ colecao, id, antes: { ...entity }, depois: null });
    return changes;
}

export function diffMapData(before: MindMapData, after: MindMapData): MapChange[] {
    return [
        ...fieldChanges("dados", emptyId, metadata(before), metadata(after)),
        ...fieldChanges("documento", emptyId, docFields(before), docFields(after)),
        ...entityChanges("nos", before.conteudo.nos, after.conteudo.nos),
        ...entityChanges("conexoes", before.conteudo.conexoes, after.conteudo.conexoes),
    ];
}

export function applyProjection(before: MindMapData, event: MapProjection): MindMapData {
    const next = { ...before, conteudo: { ...before.conteudo } };
    for (const change of event.alteracoes) {
        if (change.colecao === "dados") Object.assign(next, change.valor);
        else if (change.colecao === "documento") Object.assign(next.conteudo, change.valor);
        else if (change.colecao === "nos") next.conteudo.nos = project(next.conteudo.nos, change.id, change.valor);
        else next.conteudo.conexoes = project(next.conteudo.conexoes, change.id, change.valor);
    }
    return next;
}

function project<T extends MindMapNode | MindMapConnection>(items: T[], id: string, value: Fields | null): T[] {
    if (!value) return items.filter(item => item.id !== id);
    const item = value as unknown as T;
    return items.some(current => current.id === id) ? items.map(current => current.id === id ? item : current) : [...items, item];
}

export function rebaseMapData(next: MindMapData, changes: MapChange[]): MindMapData | null {
    const result = { ...next, conteudo: { ...next.conteudo } };
    for (const change of changes) {
        if (change.colecao === "dados" || change.colecao === "documento") {
            const current = change.colecao === "dados" ? metadata(result) : docFields(result);
            if (!matches(current, change.antes)) return null;
            Object.assign(change.colecao === "dados" ? result : result.conteudo, change.depois);
        } else if (change.colecao === "nos") {
            const patched = rebaseEntities(result.conteudo.nos, change);
            if (!patched) return null;
            result.conteudo.nos = patched;
        } else {
            const patched = rebaseEntities(result.conteudo.conexoes, change);
            if (!patched) return null;
            result.conteudo.conexoes = patched;
        }
    }

    const ids = new Set(result.conteudo.nos.map(node => node.id));
    return result.conteudo.conexoes.some(edge => (edge.origemId && !ids.has(edge.origemId)) ||
        (edge.destinoId && !ids.has(edge.destinoId))) ? null : result;
}

function matches(value: Fields, condition: Fields | null) {
    return condition !== null && Object.entries(condition).every(([key, expected]) => equalMindMapValue(value[key], expected));
}

function rebaseEntities<T extends MindMapNode | MindMapConnection>(items: T[], change: MapChange): T[] | null {
    const existing = items.find(item => item.id === change.id);
    if (!change.antes) return existing ? null : project(items, change.id, change.depois);
    if (!existing) return null;
    if (!change.depois && !equalMindMapValue(existing, change.antes)) return null;
    if (!matches({ ...existing }, change.antes)) return null;
    return project(items, change.id, change.depois && { ...existing, ...change.depois });
}
