import { Handle, NodeResizer, Position, useKeyPress, useUpdateNodeInternals, type NodeProps } from "@xyflow/react";
import { memo, useContext, useEffect, useLayoutEffect, useRef, useState } from "react";
import { FileText } from "lucide-react";

import { mindMapLimits, mindMapPorts, shapePort } from "@/lib/mind-map-document";
import type { FlowMindMapNode } from "./mindMapFlow";
import { MindMapCanvasActions } from "./MindMapCanvasActions";
import { MindMapShape } from "./MindMapShape";
import styles from "./MindMapCanvas.module.css";

const positions = { topo: Position.Top, direita: Position.Right, base: Position.Bottom, esquerda: Position.Left };
const textAlign = { esquerda: "left", centro: "center", direita: "right" } as const;

export const MindMapFlowNode = memo(function MindMapFlowNode({ data: { node, editable, anchor }, selected, isConnectable }: NodeProps<FlowMindMapNode>) {
    if (anchor) return <div className={styles.freeAnchor} data-editable={editable} aria-hidden={!editable}>
        {(["esquerda", "direita"] as const).map(id => <Handle key={id} id={id} type="source" position={positions[id]}
            className={styles.anchorHandle} isConnectable={false} />)}
    </div>;

    return <ShapeNode node={node} editable={editable} selected={selected} connectable={isConnectable} />;
});

function InlineText({ node, style, onFinish }: {
    node: FlowMindMapNode["data"]["node"];
    style: React.CSSProperties;
    onFinish: (id: string, text?: string, original?: string) => void;
}) {
    const [text, setText] = useState(node.texto);
    const input = useRef<HTMLTextAreaElement>(null);
    const canceled = useRef(false);
    const { onTextPending } = useContext(MindMapCanvasActions);
    const [original] = useState(node.texto);

    useLayoutEffect(() => {
        input.current?.focus({ preventScroll: true });
        input.current?.setSelectionRange(0, original.length);
    }, [original]);

    const pending = text !== original;
    useEffect(() => {
        onTextPending?.(pending);
        return () => onTextPending?.(false);
    }, [pending, onTextPending]);

    return <textarea ref={input} className={`${styles.inlineText} nodrag nopan nowheel`} style={style}
        aria-label="Editar texto do elemento" value={text} maxLength={4000} spellCheck={false}
        onChange={event => setText(event.target.value)} onDoubleClick={event => event.stopPropagation()}
        onBlur={() => onFinish(node.id, canceled.current ? undefined : text, original)}
        onKeyDown={event => {
            if (event.key === "Escape" || (event.key === "Enter" && (event.ctrlKey || event.metaKey) && !event.nativeEvent.isComposing)) {
                event.preventDefault();
                event.stopPropagation();
                canceled.current = event.key === "Escape";
                event.currentTarget.blur();
            }
        }} />;
}

function ShapeResizer({ fixed }: { fixed: boolean }) {
    const proportional = useKeyPress("Shift");
    return <NodeResizer isVisible keepAspectRatio={proportional || fixed}
        minWidth={mindMapLimits.minSize} minHeight={mindMapLimits.minSize}
        maxWidth={mindMapLimits.maxSize} maxHeight={mindMapLimits.maxSize} />;
}

const ShapeNode = memo(function ShapeNode({ node, editable, selected, connectable }: {
    node: FlowMindMapNode["data"]["node"]; editable: boolean; selected: boolean; connectable: boolean;
}) {
    const { textId, finishText } = useContext(MindMapCanvasActions);
    const inline = textId === node.id;
    const refreshHandles = useUpdateNodeInternals();
    useLayoutEffect(() => { refreshHandles(node.id); }, [node.id, node.estilo, refreshHandles]);
    const appearance = node.aparencia;
    const textStyle = {
        textAlign: textAlign[appearance?.alinhamento ?? "centro"], fontSize: appearance?.fonte ?? undefined,
        fontWeight: appearance?.negrito == null ? undefined : appearance.negrito ? 750 : 400,
        fontStyle: appearance?.italico ? "italic" : undefined,
        textDecoration: appearance?.sublinhado ? "underline" : undefined,
    };
    return (
        <div className={styles.node} data-central={node.tipo === "central"} data-shape={node.estilo ?? "arredondado"}
            data-kind={node.tipo} data-inline={inline} style={{ color: node.corTexto ?? undefined }}>
            {editable && selected && !inline && <ShapeResizer fixed={node.estilo === "circulo" || node.estilo === "quadrado"} />}
            <div className={styles.nodeContent} style={{ opacity: appearance?.opacidade ?? 1 }}>
                {node.tipo !== "texto" && <MindMapShape node={node} />}
                {!inline && <span className={styles.nodeText} style={textStyle}>
                    {node.procedimentoId && <FileText size={14} className={styles.nodeLinkIcon} aria-label="Procedimento vinculado" />}
                    {node.texto}
                </span>}
            </div>
            {inline && <InlineText node={node} style={textStyle} onFinish={finishText} />}
            {mindMapPorts.map(port => (
                <Handle key={port} type="source" id={port} position={positions[port]}
                    style={shapePort(node.estilo, port)}
                    isConnectable={connectable && editable && !inline} className={styles.handle}
                    data-map-port={port} data-editable={editable && !inline} />
            ))}
        </div>
    );
});
