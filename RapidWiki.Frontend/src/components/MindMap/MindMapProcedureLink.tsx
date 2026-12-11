import { ExternalLink, FileText } from "lucide-react";
import { useCallback, useEffect, useState } from "react";

import { useToast } from "@/contexts/ToastContext";
import { useMindMapQuery } from "@/hooks/useMindMapQuery";
import { getProcedureById } from "@/services/procedureService";

import { MindMapProcedurePicker } from "./MindMapProcedurePicker";
import styles from "./MindMapProcedurePicker.module.css";

export function MindMapProcedureLink({ procedureId, onChange }: {
    procedureId?: string | null;
    onChange?: (id: string | null) => void;
}) {
    const [picking, setPicking] = useState(false);
    const notify = useToast();
    const load = useCallback(async (signal: AbortSignal) => {
        if (!procedureId) return null;
        const procedure = await getProcedureById(procedureId, signal);
        return procedure.status === "Publicado" ? procedure : null;
    }, [procedureId]);
    const procedure = useMindMapQuery(load, "Não foi possível consultar o procedimento vinculado.");
    const unavailable = Boolean(procedureId && !procedure.loading && !procedure.data);

    useEffect(() => {
        if (unavailable) notify({ type: "warning", message: procedure.error ?? "O procedimento vinculado está indisponível." });
    }, [unavailable, procedure.error, notify]);

    if (!procedureId && !onChange) return null;

    return (
        <section className={styles.linkSection} aria-label="Procedimento vinculado">
            {procedureId && procedure.loading && <p role="status">Consultando procedimento…</p>}
            {unavailable && <p role="status">Procedimento indisponível.</p>}
            {procedure.data && (
                <a href={`/procedures/${encodeURIComponent(procedure.data.id)}`} target="_blank" rel="noopener noreferrer"
                    className={styles.procedureLink} aria-label={`Abrir ${procedure.data.title} em nova aba`}>
                    <FileText size={16} aria-hidden="true" />
                    <span>{procedure.data.title}</span>
                    <ExternalLink size={14} aria-hidden="true" />
                </a>
            )}
            {onChange && <div className={styles.linkActions}>
                <button type="button" onClick={() => setPicking(true)}>
                    {procedureId ? "Substituir procedimento" : "Vincular procedimento"}
                </button>
                {procedure.data && <button type="button" onClick={() => onChange(null)}>Remover vínculo</button>}
            </div>}
            {picking && onChange && <MindMapProcedurePicker selectedId={procedureId}
                onDismiss={() => setPicking(false)} onSelect={id => {
                    onChange(id);
                    setPicking(false);
                }} />}
        </section>
    );
}
