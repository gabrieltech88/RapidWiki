import { MarkerType, type Edge, type Node, type NodeChange } from "@xyflow/react";

import { canvasCoordinate, mindMapLimits, mindMapPorts } from "@/lib/mind-map-document";
import type { MindMapConnection, MindMapDocument, MindMapNode } from "@/types/MindMap";

export type FlowMindMapNode = Node<{ node: MindMapNode; editable: boolean; anchor?: boolean }, "mindMapNode">;
export type FlowMindMapEdge = Edge<{ connection: MindMapConnection; remoteSelected?: boolean }, "mindMapEdge">;
export interface FlowSelection { nodes: Set<string>; edges: Set<string> }
export const emptySelection = (): FlowSelection => ({ nodes: new Set(), edges: new Set() });

export const getMindMapPort = (port: string | null) => mindMapPorts.find(value => value === port);
export const anchorId = (id: string, side: "origem" | "destino") => `anchor/${id}/${side}`;

export function toFlowNodes(document: MindMapDocument, selection: FlowSelection, editable: boolean): FlowMindMapNode[] {
    const elements: FlowMindMapNode[] = document.nos.map(node => ({
        id: node.id, type: "mindMapNode", data: { node, editable },
        ariaLabel: node.texto || node.tipo,
        position: { x: node.x, y: node.y }, width: node.largura, height: node.altura,
        zIndex: (node.ordem ?? 0) + 1000001,
        selected: selection.nodes.has(node.id),
    }));
    for (const connection of document.conexoes) {
        for (const side of ["origem", "destino"] as const) {
            const point = side === "origem" ? connection.origemLivre : connection.destinoLivre;
            if (!point) continue;
            const id = anchorId(connection.id, side);
            elements.push({
                id, type: "mindMapNode", position: point, origin: [.5, .5], width: 1, height: 1,
                draggable: false, selectable: false, focusable: false, connectable: false,
                data: { anchor: true, editable: false, node: { id, tipo: "forma", texto: "", ...point, largura: 1, altura: 1 } },
            });
        }
    }
    return elements;
}

export function toFlowEdges(document: MindMapDocument, selection: FlowSelection, remote?: Set<string>): FlowMindMapEdge[] {
    return document.conexoes.map(connection => {
        const marker = { type: MarkerType.ArrowClosed, color: connection.cor ?? "var(--map-edge)" };
        return {
            id: connection.id,
            source: connection.origemId ?? anchorId(connection.id, "origem"),
            target: connection.destinoId ?? anchorId(connection.id, "destino"),
            type: "mindMapEdge",
            zIndex: (connection.ordem ?? -1) + 1000001,
            sourceHandle: connection.pontoOrigem ?? "direita",
            targetHandle: connection.pontoDestino ?? "esquerda",
            data: { connection, remoteSelected: remote?.has(connection.id) },
            selected: selection.edges.has(connection.id),
            reconnectable: false,
            ariaLabel: connection.rotulo ?? (connection.tipo === "ramificacao" ? "Ramificação" : "Conexão personalizada"),
            markerEnd: (connection.setaFinal ?? (connection.marcador === "seta" || connection.marcador === "setaDupla")) ? marker : undefined,
            markerStart: (connection.setaInicial ?? (connection.marcador === "setaDupla")) ? marker : undefined,
        };
    });
}

const clampSize = (value: number) => Math.round(Math.max(mindMapLimits.minSize, Math.min(mindMapLimits.maxSize, value)));

export function applyMindMapGeometry(document: MindMapDocument, changes: NodeChange<FlowMindMapNode>[]) {
    if (!changes.length) return document;
    const patches = new Map<string, Partial<MindMapNode>>();
    for (const change of changes) {
        if (change.type === "position" && change.position) {
            patches.set(change.id, { ...patches.get(change.id),
                x: canvasCoordinate(change.position.x), y: canvasCoordinate(change.position.y) });
        }
        if (change.type === "dimensions" && change.setAttributes && change.dimensions) {
            const patch = { ...patches.get(change.id) };
            if (change.setAttributes !== "height") patch.largura = clampSize(change.dimensions.width);
            if (change.setAttributes !== "width") patch.altura = clampSize(change.dimensions.height);
            patches.set(change.id, patch);
        }
    }
    let changed = false;
    const nos = document.nos.map(node => {
        const patch = patches.get(node.id);
        if (!patch || Object.entries(patch).every(([key, value]) => node[key as keyof MindMapNode] === value)) return node;
        changed = true;
        return { ...node, ...patch };
    });
    return changed ? { ...document, nos } : document;
}

export function closestPort(element: Element, x: number, y: number) {
    let nearest: HTMLElement | undefined;
    let distance = Infinity;
    for (const candidate of element.querySelectorAll<HTMLElement>("[data-map-port][data-editable=true]")) {
        const rect = candidate.getBoundingClientRect();
        const next = Math.hypot(x - rect.x - rect.width / 2, y - rect.y - rect.height / 2);
        if (next < distance) {
            nearest = candidate;
            distance = next;
        }
    }
    return nearest;
}
