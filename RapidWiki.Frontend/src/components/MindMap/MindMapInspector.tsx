import { X } from "lucide-react";
import { NodeProperties } from "./MindMapProperties";
import { MindMapProcedureLink } from "./MindMapProcedureLink";

import type { MindMapNode } from "@/types/MindMap";
import styles from "./MindMapCanvas.module.css";

export function MindMapInspector({ node, edit, onUpdate, onEndGroup, onClose, inline, editText, onLease, actions }: {
    node: MindMapNode;
    edit: boolean;
    onUpdate: (update: Partial<MindMapNode>, group?: string) => void;
    onEndGroup: (group: string) => void;
    onLease: (active: boolean) => void;
    onClose: () => void;
    inline: boolean;
    editText: () => void;
    actions?: React.ReactNode;
}) {
    const colors = [
        { key: "corFundo", label: "Fundo", fallback: "#ffffff" },
        { key: "corTexto", label: "Texto", fallback: "#18181b" },
        { key: "corBorda", label: "Borda", fallback: "#2563eb" },
    ] as const;
    return (
        <aside className={styles.inspector} aria-label="Detalhes do nó">
            <div className={styles.inspectorHeader}>
                <h2>{({ central: "Nó central", secundario: "Nó secundário", forma: "Forma", texto: "Texto livre", nota: "Nota adesiva" })[node.tipo]}</h2>
                <button type="button" className={styles.iconButton} onClick={onClose} aria-label="Fechar detalhes"><X size={16} /></button>
            </div>
            {edit ? <>
                <button type="button" className={styles.textButton} disabled={inline} onClick={editText}>Editar texto</button>
                <div className={styles.colors}>
                    {colors.map(({ key, label, fallback }) => (
                        <label key={key}>{label}
                            <input type="color" value={node[key] ?? fallback}
                                onPointerDown={() => onEndGroup(`${node.id}:${key}`)}
                                onBlur={() => onEndGroup(`${node.id}:${key}`)}
                                onChange={event => onUpdate({ [key]: event.target.value }, `${node.id}:${key}`)} />
                        </label>
                    ))}
                </div>
                {(node.corFundo || node.corTexto || node.corBorda) && (
                    <button type="button" className={styles.textButton} onClick={() => onUpdate({ corFundo: null, corTexto: null, corBorda: null })}>
                        Restaurar cores do tema
                    </button>
                )}
                <NodeProperties node={node} update={onUpdate} />
                <details className={styles.fineProperties}>
                    <summary>Descrição</summary>
                    <label>
                        <textarea aria-label="Descrição" rows={2} maxLength={2000} value={node.descricao ?? ""}
                            onFocus={() => onLease(true)} onBlur={() => { onEndGroup(`${node.id}:descricao`); onLease(false); }}
                            onChange={event => onUpdate({ descricao: event.target.value || null }, `${node.id}:descricao`)} />
                    </label>
                </details>
            </> : <>
                <p className={styles.inspectorText}>{node.texto}</p>
                {node.descricao && <p className={styles.inspectorText}>{node.descricao}</p>}
            </>}
            <MindMapProcedureLink procedureId={node.procedimentoId}
                onChange={edit && node.tipo !== "texto" && node.tipo !== "nota" ? id => onUpdate({ procedimentoId: id }) : undefined} />
            {edit && actions}
        </aside>
    );
}
