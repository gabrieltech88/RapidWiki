import type { MindMapNode } from "@/types/MindMap";
import shapes from "@/lib/mind-map-shapes.json";

export function MindMapShape({ node }: { node: MindMapNode }) {
    const style = node.estilo ?? "arredondado";
    const stroke = node.corBorda ?? (node.tipo === "central" ? "var(--color-primary)" : "var(--color-border-primary)");
    const width = node.aparencia?.espessuraBorda ?? 1.5;
    const fill = node.corFundo ?? (node.tipo === "central" ? "var(--color-primary-soft)" : "var(--color-background-secondary)");
    const dash = node.aparencia?.linhaBorda === "tracejada" ? "6 4" : node.aparencia?.linhaBorda === "pontilhada" ? "2 3" : undefined;
    return (
        <svg viewBox="0 0 100 100" preserveAspectRatio="none" aria-hidden="true">
            <path d={shapes[style].path} fill={fill} stroke={stroke} strokeWidth={width}
                strokeDasharray={dash} vectorEffect="non-scaling-stroke" />
            {style === "cilindro" && <path d={shapes.cilindro.detail} fill="none" stroke={stroke}
                strokeWidth={width} strokeDasharray={dash} vectorEffect="non-scaling-stroke" />}
        </svg>
    );
}
