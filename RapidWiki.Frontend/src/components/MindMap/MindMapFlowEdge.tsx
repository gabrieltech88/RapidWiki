import { BaseEdge, EdgeLabelRenderer, getBezierPath, getStraightPath, getSmoothStepPath, Position,
    useReactFlow, type EdgeProps } from "@xyflow/react";
import { memo, useContext, useEffect, useRef, useState, type PointerEvent } from "react";
import { canvasCoordinate } from "@/lib/mind-map-document";
import type { CanvasPoint, MindMapConnection, MindMapPort } from "@/types/MindMap";
import { MindMapCanvasActions } from "./MindMapCanvasActions";
import { closestPort, getMindMapPort, type FlowMindMapNode, type FlowMindMapEdge } from "./mindMapFlow";
import styles from "./MindMapCanvas.module.css";

type Grip = "origem" | "destino" | "trajeto";
const sides = { topo: Position.Top, base: Position.Bottom, esquerda: Position.Left, direita: Position.Right };
const normals = { [Position.Top]: [0, -1], [Position.Bottom]: [0, 1], [Position.Left]: [-1, 0], [Position.Right]: [1, 0] };
const gripNames = { origem: "Mover origem", destino: "Mover destino", trajeto: "Mover ponto do trajeto" };
const clamp = ({ x, y }: CanvasPoint) => ({ x: canvasCoordinate(x), y: canvasCoordinate(y) });

function getPath(props: EdgeProps<FlowMindMapEdge>, route: MindMapConnection["trajeto"], guide?: CanvasPoint | null) {
    if (route === "reto") return getStraightPath(props);
    if (!guide) return route === "ortogonal" || route === "suave"
        ? getSmoothStepPath({ ...props, borderRadius: route === "ortogonal" ? 0 : 12 })
        : getBezierPath(props);

    const { sourceX, sourceY, targetX, targetY, sourcePosition, targetPosition } = props;
    const { x, y } = guide;
    if (!route || route === "curvo") {
        const cx = 2 * x - (sourceX + targetX) / 2;
        const cy = 2 * y - (sourceY + targetY) / 2;
        return [`M${sourceX},${sourceY} Q${cx},${cy} ${targetX},${targetY}`, x, y] as const;
    }
    const [sx, sy] = normals[sourcePosition];
    const [tx, ty] = normals[targetPosition];
    const start = { x: sourceX + sx * 20, y: sourceY + sy * 20 };
    const end = { x: targetX + tx * 20, y: targetY + ty * 20 };
    const points = [{ x: sourceX, y: sourceY }, start, sx ? { x, y: start.y } : { x: start.x, y },
        guide, tx ? { x, y: end.y } : { x: end.x, y }, end, { x: targetX, y: targetY }]
        .filter((point, index, all) => index === 0 || point.x !== all[index - 1].x || point.y !== all[index - 1].y);
    const corner = (from: CanvasPoint, to: CanvasPoint) => {
        const factor = Math.min(0.5, 12 / Math.hypot(to.x - from.x, to.y - from.y));
        return `${from.x + (to.x - from.x) * factor},${from.y + (to.y - from.y) * factor}`;
    };
    const path = points.map((point, index) => {
        if (!index) return `M${point.x},${point.y}`;
        if (route === "ortogonal" || index === points.length - 1) return `L${point.x},${point.y}`;
        return `L${corner(point, points[index - 1])} Q${point.x},${point.y} ${corner(point, points[index + 1])}`;
    }).join(" ");
    return [path, x, y] as const;
}

interface Destination extends CanvasPoint {
    node?: string;
    port?: MindMapPort;
    blocked?: boolean;
}

export const MindMapFlowEdge = memo(function MindMapFlowEdge(props: EdgeProps<FlowMindMapEdge>) {
    const { id, data, selected, markerStart, markerEnd } = props;
    const connection = data?.connection;
    const branch = connection?.tipo === "ramificacao";
    const { updateEdge, lease, locked, preview: sendPreview, onConflict } = useContext(MindMapCanvasActions);
    const { screenToFlowPosition, getNode, getEdges } = useReactFlow<FlowMindMapNode, FlowMindMapEdge>();
    const [drag, setDrag] = useState<{ grip: Grip; point: Destination } | null>(null);
    const capture = useRef<{ grip: Grip; start: CanvasPoint; pointer: number; element: HTMLButtonElement;
        original: MindMapConnection; canceled?: boolean } | null>(null);
    const frame = useRef(0);
    const highlight = useRef<Element>(null);
    const editable = Boolean(updateEdge && selected && connection && !locked.has(id));

    useEffect(() => () => {
        cancelAnimationFrame(frame.current);
        highlight.current?.removeAttribute("data-map-target");
        if (capture.current) {
            sendPreview?.([]);
            lease?.(null);
        }
    }, [lease, sendPreview]);

    function clear(keepCapture = false) {
        const held = capture.current;
        if (!held) return;
        if (keepCapture) held.canceled = true;
        else {
            capture.current = null;
            if (held.element.hasPointerCapture(held.pointer)) held.element.releasePointerCapture(held.pointer);
        }
        cancelAnimationFrame(frame.current);
        highlight.current?.removeAttribute("data-map-target");
        highlight.current = null;
        setDrag(null);
        sendPreview?.([]);
        lease?.(null);
    }

    function validBranchOrigin(node: string) {
        const type = getNode(node)?.data.node.tipo;
        if (type !== "central" && type !== "secundario") return false;
        const parents = new Map(getEdges().filter(edge => edge.data?.connection.tipo === "ramificacao")
            .map(edge => [edge.target, edge.source]));
        for (let parent: string | undefined = node; parent; parent = parents.get(parent)) {
            if (parent === connection?.destinoId) return false;
        }
        return true;
    }

    function destination(grip: Grip, root: Element, x: number, y: number): Destination {
        const position = screenToFlowPosition({ x, y }, { snapToGrid: false });
        if (grip === "trajeto") return position;
        const hit = window.document.elementFromPoint(x, y);
        const node = hit?.closest<HTMLElement>(".react-flow__node[data-id]");
        if (!node || !root.contains(node)) {
            const empty = hit && root.contains(hit) && !hit.closest(".react-flow__controls, .react-flow__node, [data-edge-grip]");
            return { ...position, blocked: !empty || branch };
        }
        const nodeId = node.dataset.id!;
        const other = grip === "origem" ? connection?.destinoId : connection?.origemId;
        const portElement = hit?.closest<HTMLElement>("[data-map-port][data-editable=true]") ?? closestPort(node, x, y);
        const port = getMindMapPort(portElement?.dataset.mapPort ?? null);
        if (!portElement || !port || nodeId === other || locked.has(nodeId) ||
            (branch && (grip === "destino" ? nodeId !== connection?.destinoId : !validBranchOrigin(nodeId)))) {
            return { ...position, blocked: true };
        }

        const bounds = portElement.getBoundingClientRect();
        const point = screenToFlowPosition({ x: bounds.x + bounds.width / 2, y: bounds.y + bounds.height / 2 }, { snapToGrid: false });
        highlight.current = portElement;
        portElement.dataset.mapTarget = "true";
        return { ...point, node: nodeId, port };
    }

    function start(event: PointerEvent<HTMLButtonElement>, grip: Grip) {
        if (!editable || !connection || event.button !== 0 || capture.current) return;
        event.preventDefault();
        event.stopPropagation();
        const element = event.currentTarget;
        element.focus({ preventScroll: true });
        element.setPointerCapture(event.pointerId);
        capture.current = { element, grip, pointer: event.pointerId, original: connection,
            start: { x: event.clientX, y: event.clientY } };
        lease?.(id);
    }

    function move(event: PointerEvent<HTMLButtonElement>) {
        const held = capture.current;
        if (!held || held.canceled || held.pointer !== event.pointerId) return;
        const { clientX: x, clientY: y } = event;
        const root = held.element.closest(".react-flow");
        if (!root) return;
        cancelAnimationFrame(frame.current);
        frame.current = requestAnimationFrame(() => {
            highlight.current?.removeAttribute("data-map-target");
            highlight.current = null;
            const point = destination(held.grip, root, x, y);
            setDrag({ grip: held.grip, point });
            sendPreview?.([{ id, ...clamp(point), largura: 16, altura: 16 }]);
        });
    }

    function finish(event: PointerEvent<HTMLButtonElement>) {
        const held = capture.current;
        if (!held || held.pointer !== event.pointerId) return;
        const { clientX: x, clientY: y } = event;
        const root = held.element.closest(".react-flow");
        const moved = Math.hypot(x - held.start.x, y - held.start.y) > 3;
        highlight.current?.removeAttribute("data-map-target");
        highlight.current = null;
        const point = root && moved && editable && !held.canceled ? destination(held.grip, root, x, y) : null;
        clear();
        if (!point || point.blocked || !connection) return;
        const fields = held.grip === "origem" ? ["origemId", "pontoOrigem", "origemLivre"] as const
            : held.grip === "destino" ? ["destinoId", "pontoDestino", "destinoLivre"] as const : ["pontoTrajeto"] as const;
        if (fields.some(field => JSON.stringify(connection[field]) !== JSON.stringify(held.original[field]))) {
            onConflict?.();
            return;
        }
        if (held.grip === "trajeto") updateEdge?.(id, { pontoTrajeto: clamp(point) });
        else if (held.grip === "origem") updateEdge?.(id, {
            origemId: point.node ?? null, pontoOrigem: point.port ?? null, origemLivre: point.node ? null : clamp(point),
        });
        else updateEdge?.(id, {
            destinoId: point.node ?? null, pontoDestino: point.port ?? null, destinoLivre: point.node ? null : clamp(point),
        });
    }

    const preview = { ...props };
    if (drag?.grip === "origem") {
        preview.sourceX = drag.point.x;
        preview.sourceY = drag.point.y;
        if (drag.point.port) preview.sourcePosition = sides[drag.point.port];
    } else if (drag?.grip === "destino") {
        preview.targetX = drag.point.x;
        preview.targetY = drag.point.y;
        if (drag.point.port) preview.targetPosition = sides[drag.point.port];
    }
    const route = connection?.trajeto;
    const [path, labelX, labelY] = getPath(preview, route, drag?.grip === "trajeto" ? drag.point : connection?.pontoTrajeto);
    const dash = connection?.linha === "pontilhada" ? "2 5"
        : connection?.linha === "tracejada" || (!branch && !connection?.linha) ? "6 5" : undefined;
    const grips = {
        origem: { x: preview.sourceX, y: preview.sourceY },
        destino: { x: preview.targetX, y: preview.targetY },
        trajeto: { x: labelX, y: labelY },
    };

    return <>
        <BaseEdge id={id} path={path} labelX={labelX} labelY={labelY} interactionWidth={24}
            label={connection?.rotulo} labelShowBg labelStyle={{ fill: "var(--color-text-primary)", fontSize: 12 }}
            labelBgStyle={{ fill: "var(--color-background-secondary)" }} markerStart={markerStart} markerEnd={markerEnd}
            style={{
                stroke: selected ? "var(--color-primary)" : (connection?.cor ?? (branch ? "var(--map-edge)" : "var(--map-cross-edge)")),
                strokeWidth: (connection?.espessura ?? (branch ? 2 : 1.5)) + (selected ? 1 : 0),
                strokeDasharray: dash,
                filter: data?.remoteSelected && !selected ? "drop-shadow(0 0 4px var(--color-primary))" : undefined,
                opacity: selected ? Math.max(.48, connection?.opacidade ?? 1) : connection?.opacidade ?? 1,
            }} />
        {(editable || drag) && <EdgeLabelRenderer>
            {(Object.keys(grips) as Grip[]).filter(grip => grip !== "trajeto" || route !== "reto").map(grip => {
                const point = grips[grip];
                return <button key={grip} type="button" className={`${styles.edgeGrip} nodrag nopan`}
                    data-edge-grip={grip} data-dragging={drag?.grip === grip} aria-label={gripNames[grip]} title={gripNames[grip]}
                    style={{ transform: `translate(${point.x}px, ${point.y}px) translate(-50%, -50%)` }}
                    onPointerDown={event => start(event, grip)} onPointerMove={move} onPointerUp={finish}
                    onPointerCancel={() => clear()} onLostPointerCapture={() => clear()}
                    onKeyDown={event => {
                        if (event.key === "Escape" && capture.current) {
                            event.preventDefault();
                            event.stopPropagation();
                            clear(true);
                        }
                    }} />;
            })}
        </EdgeLabelRenderer>}
    </>;
});
