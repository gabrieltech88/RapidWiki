import ELK, { type ElkNode } from "elkjs/lib/elk-api.js";
import workerUrl from "elkjs/lib/elk-worker.min.js?url";

import { mindMapLimits } from "@/lib/mind-map-document";
import type { MindMapDocument } from "@/types/MindMap";

export type MindMapLayout = "horizontal" | "vertical" | "bilateral";
type Position = { x: number; y: number };

function bilateralBranches(document: MindMapDocument) {
    const children = new Map(document.nos.map(node => [node.id, [] as string[]]));
    const heights = new Map(document.nos.map(node => [node.id, node.altura]));
    for (const edge of document.conexoes) {
        if (edge.tipo === "ramificacao") children.get(edge.origemId!)?.push(edge.destinoId!);
    }

    function subtree(id: string): string[] {
        return [id, ...(children.get(id) ?? []).flatMap(subtree)];
    }

    const branches = (children.get(document.noCentralId!) ?? []).map(id => {
        const ids = subtree(id);
        return { ids, weight: ids.reduce((total, nodeId) => total + (heights.get(nodeId) ?? 0) + 48, 0) };
    }).sort((a, b) => b.weight - a.weight);

    const right = { ids: new Set([document.noCentralId!]), weight: 0 };
    const left = { ids: new Set([document.noCentralId!]), weight: 0 };
    for (const branch of branches) {
        const side = right.weight <= left.weight ? right : left;
        side.weight += branch.weight;
        branch.ids.forEach(id => side.ids.add(id));
    }
    return { right: right.ids, left: left.ids };
}

export async function layoutMindMap(document: MindMapDocument, mode: MindMapLayout, signal: AbortSignal): Promise<MindMapDocument> {
    if (!document.noCentralId) return document;
    const hierarchy = document.nos.filter(node => node.tipo === "central" || node.tipo === "secundario");
    const organized = await layoutHierarchy({ ...document, nos: hierarchy }, mode, signal);
    const byId = new Map(organized.nos.map(node => [node.id, node]));
    return { ...document, nos: document.nos.map(node => byId.get(node.id) ?? node) };
}

async function layoutHierarchy(document: MindMapDocument, mode: MindMapLayout, signal: AbortSignal): Promise<MindMapDocument> {
    const root = document.nos.find(node => node.id === document.noCentralId);
    if (!root) throw new Error("Nó central indisponível.");
    if (document.nos.length === 1) return document;
    signal.throwIfAborted();

    const { id: rootId, x: rootX, y: rootY } = root;
    const worker = new Worker(workerUrl);
    const elk = new ELK({ workerFactory: () => worker });
    const failure = new Promise<never>((_, reject) => {
        worker.addEventListener("error", () => reject(new Error("Falha no processamento do layout.")), { once: true });
        signal.addEventListener("abort", () => reject(signal.reason), { once: true });
    });

    async function calculate(direction: "RIGHT" | "LEFT" | "DOWN", ids?: Set<string>) {
        const included = (id: string) => ids === undefined || ids.has(id);
        const graph: ElkNode & { children: ElkNode[] } = {
            id: "layout",
            layoutOptions: {
                "elk.algorithm": "layered",
                "elk.direction": direction,
                "elk.spacing.nodeNode": "48",
                "elk.layered.spacing.nodeNodeBetweenLayers": "92",
                "elk.layered.considerModelOrder.strategy": "NODES_AND_EDGES",
            },
            children: document.nos.filter(node => included(node.id))
                .map(node => ({ id: node.id, width: node.largura, height: node.altura })),
            edges: document.conexoes
                .filter(edge => edge.tipo === "ramificacao" && !!edge.origemId && !!edge.destinoId && included(edge.origemId) && included(edge.destinoId))
                .map(edge => ({ id: edge.id, sources: [edge.origemId!], targets: [edge.destinoId!] })),
        };

        const result = await elk.layout(graph);
        const center = result.children?.find(node => node.id === rootId);
        if (center?.x === undefined || center.y === undefined) throw new Error("Layout sem nó central.");
        const offset = { x: rootX - center.x, y: rootY - center.y };
        return (result.children ?? []).map(({ id, x, y }) => {
            if (!Number.isFinite(x) || !Number.isFinite(y) || x === undefined || y === undefined) {
                throw new Error("Posição inválida no layout.");
            }
            return [id, { x: Math.round(x + offset.x), y: Math.round(y + offset.y) }] as const;
        });
    }

    try {
        let positions: Map<string, Position>;
        if (mode === "bilateral") {
            const { left, right } = bilateralBranches(document);
            const sides = await Promise.race([Promise.all([calculate("RIGHT", right), calculate("LEFT", left)]), failure]);
            positions = new Map(sides.flat());
        } else {
            positions = new Map(await Promise.race([calculate(mode === "horizontal" ? "RIGHT" : "DOWN"), failure]));
        }
        const nodes = document.nos.map(node => {
            const position = positions.get(node.id);
            if (!position) throw new Error("Layout incompleto.");
            return { ...node, ...position };
        });

        const max = mindMapLimits.position;
        const minX = Math.min(...nodes.map(node => node.x));
        const maxX = Math.max(...nodes.map(node => node.x));
        const minY = Math.min(...nodes.map(node => node.y));
        const maxY = Math.max(...nodes.map(node => node.y));
        if (maxX - minX > 2 * max || maxY - minY > 2 * max) throw new Error("Layout excede os limites do mapa.");
        const dx = minX < -max ? -max - minX : maxX > max ? max - maxX : 0;
        const dy = minY < -max ? -max - minY : maxY > max ? max - maxY : 0;
        return { ...document, nos: nodes.map(node => ({ ...node, x: node.x + dx, y: node.y + dy })) };
    } finally {
        elk.terminateWorker();
    }
}
