import type { MindMapConnection, MindMapData, MindMapDocument, MindMapNode } from "@/types/MindMap";

type Entry<T> = { value: T; index: number };
type Delta<T> = {
    id: string;
    before?: Entry<T>;
    after?: Entry<T>;
};

interface Operation {
    document?: { before: Pick<MindMapDocument, "schemaVersion" | "noCentralId">; after: Pick<MindMapDocument, "schemaVersion" | "noCentralId"> };
    nodes: Delta<MindMapNode>[];
    edges: Delta<MindMapConnection>[];
}

export interface MindMapHistory {
    local: MindMapData | null;
    past: Operation[];
    future: Operation[];
    group?: string;
}

const limit = 50;

export const createMindMapHistory = (local: MindMapData | null): MindMapHistory => ({
    local,
    past: [],
    future: [],
});

function keys<T extends object>(a: T, b: T) {
    return [...new Set([...Object.keys(a), ...Object.keys(b)])] as (keyof T)[];
}

export function equalMindMapValue(a: unknown, b: unknown): boolean {
    if ((a ?? null) === (b ?? null)) return true;
    if (!a || !b || typeof a !== "object" || typeof b !== "object") return false;
    const left = a as Record<string, unknown>;
    const right = b as Record<string, unknown>;
    return keys(left, right).every(key => equalMindMapValue(left[key], right[key]));
}

function sameFields<T extends object>(a: T, b: T) {
    return a === b || keys(a, b).every(key => equalMindMapValue(a[key], b[key]));
}

function compare<T extends { id: string }>(before: T[], after: T[]): Delta<T>[] {
    if (before === after) return [];
    const previous = new Map(before.map((value, index) => [value.id, { value, index }]));
    const deltas: Delta<T>[] = [];
    after.forEach((value, index) => {
        const old = previous.get(value.id);
        if (!old || !sameFields(old.value, value)) deltas.push({ id: value.id, before: old, after: { value, index } });
        previous.delete(value.id);
    });
    for (const [id, entry] of previous) deltas.push({ id, before: entry });
    return deltas;
}

function diff(before: MindMapDocument, after: MindMapDocument): Operation {
    return {
        document: before.noCentralId !== after.noCentralId || before.schemaVersion !== after.schemaVersion
            ? { before: { noCentralId: before.noCentralId, schemaVersion: before.schemaVersion },
                after: { noCentralId: after.noCentralId, schemaVersion: after.schemaVersion } }
            : undefined,
        nodes: compare(before.nos, after.nos), edges: compare(before.conexoes, after.conexoes),
    };
}

function empty(operation: Operation) {
    return !operation.document && !operation.nodes.length && !operation.edges.length;
}

export function sameMindMapDraft(a: MindMapData, b: MindMapData) {
    return a.titulo === b.titulo && a.descricao === b.descricao &&
        a.departamentosIds.length === b.departamentosIds.length &&
        a.departamentosIds.every(id => b.departamentosIds.includes(id)) &&
        empty(diff(a.conteudo, b.conteudo)) &&
        a.conteudo.noCentralId === b.conteudo.noCentralId &&
        a.conteudo.schemaVersion === b.conteudo.schemaVersion &&
        a.conteudo.visual?.direcao === b.conteudo.visual?.direcao;
}

function merge<T extends { id: string }>(first: Delta<T>[], second: Delta<T>[]): Delta<T>[] {
    const combined = new Map(first.map(delta => [delta.id, delta]));
    for (const delta of second) {
        const prior = combined.get(delta.id);
        const before = prior ? prior.before : delta.before;
        const after = delta.after;
        if ((!before && !after) || (before && after && sameFields(before.value, after.value))) {
            combined.delete(delta.id);
        } else {
            combined.set(delta.id, { id: delta.id, before, after });
        }
    }
    return [...combined.values()];
}

function apply<T extends { id: string }>(items: T[], deltas: Delta<T>[], reverse: boolean): T[] {
    if (!deltas.length) return items;
    const changes = new Map(deltas.map(({ id, before, after }) =>
        [id, reverse ? { source: after, target: before } : { source: before, target: after }]));
    const next = items.flatMap(item => {
        const change = changes.get(item.id);
        if (!change) return [item];
        const { source, target } = change;
        if (!target) return [];
        if (!source) return [item];

        const modified = { ...item };
        for (const key of keys(source.value, target.value)) {
            if (!equalMindMapValue(source.value[key], target.value[key])) {
                if (key in target.value) modified[key] = target.value[key];
                else delete modified[key];
            }
        }
        return [modified];
    });

    const inserted = [...changes.values()].flatMap(({ source, target }) => !source && target ? [target] : []);
    for (const { value, index } of inserted.sort((a, b) => a.index - b.index)) {
        next.splice(index, 0, value);
    }
    return next;
}

export function recordMindMapEdit(
    state: MindMapHistory,
    update: (document: MindMapDocument) => MindMapDocument,
    group?: string,
): MindMapHistory {
    if (!state.local) return state;
    const before = state.local.conteudo;
    const after = update(before);
    let operation = diff(before, after);
    if (empty(operation)) return state;

    const combining = group !== undefined && group === state.group && state.past.length > 0;
    const past = combining ? state.past.slice(0, -1) : state.past.slice(1 - limit);
    if (combining) {
        const prior = state.past[state.past.length - 1];
        operation = { document: operation.document && prior.document
            ? { before: prior.document.before, after: operation.document.after } : operation.document ?? prior.document,
            nodes: merge(prior.nodes, operation.nodes), edges: merge(prior.edges, operation.edges) };
    }

    if (!empty(operation)) past.push(operation);
    return { local: { ...state.local, conteudo: after }, past, future: [], group: empty(operation) ? undefined : group };
}

export function canReplayMindMapEdit(state: MindMapHistory, reverse: boolean) {
    const from = reverse ? state.past : state.future;
    const op = from[from.length - 1];
    if (!op || !state.local) return false;
    const { conteudo } = state.local;
    function safe<T extends { id: string }>(entities: T[], changes: Delta<T>[]) {
        const byId = new Map(entities.map(entity => [entity.id, entity]));
        return changes.every(({ id, before, after }) => {
            const source = reverse ? after : before;
            const target = reverse ? before : after;
            const existing = byId.get(id);
            if (!source || !existing) return !source && !existing;
            if (!target) return sameFields(source.value, existing);
            return keys(source.value, target.value).every(key => equalMindMapValue(source.value[key], target.value[key]) ||
                equalMindMapValue(source.value[key], existing[key]));
        });
    }
    const root = reverse ? op.document?.after.noCentralId : op.document?.before.noCentralId;
    if (root !== undefined && conteudo.noCentralId !== root) return false;
    if (!safe(conteudo.nos, op.nodes) || !safe(conteudo.conexoes, op.edges)) return false;
    const replay = replayMindMapEdit(state, reverse).local!.conteudo;
    const ids = new Set(replay.nos.map(node => node.id));
    return !replay.conexoes.some(edge => (edge.origemId && !ids.has(edge.origemId)) ||
        (edge.destinoId && !ids.has(edge.destinoId)));
}

export function replayMindMapEdit(state: MindMapHistory, reverse: boolean): MindMapHistory {
    const from = reverse ? state.past : state.future;
    const operation = from[from.length - 1];
    if (!state.local || !operation) return state;

    const document = state.local.conteudo;
    return {
        local: {
            ...state.local,
            conteudo: {
                ...document,
                ...(reverse ? operation.document?.before : operation.document?.after),
                schemaVersion: Math.max(document.schemaVersion, (reverse ? operation.document?.before : operation.document?.after)?.schemaVersion ?? 1) as 1 | 2,
                nos: apply(document.nos, operation.nodes, reverse),
                conexoes: apply(document.conexoes, operation.edges, reverse),
            },
        },
        past: reverse ? from.slice(0, -1) : [...state.past, operation],
        future: reverse ? [...state.future, operation] : from.slice(0, -1),
    };
}
