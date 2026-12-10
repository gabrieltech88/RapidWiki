import { ViewportPortal } from "@xyflow/react";
import type { MapParticipant } from "@/hooks/useMindMapCollaboration";
import type { MindMapDocument } from "@/types/MindMap";
import styles from "./MindMapCanvas.module.css";

const colors = ["#2563eb", "#b45309", "#a21caf", "#0e7490", "#166534", "#be185d"];
function participantColor(id: string) {
    return colors[[...id].reduce((sum, c) => sum + c.charCodeAt(0), 0) % colors.length];
}
export function MindMapParticipants({ participants, self }: { participants: MapParticipant[]; self: string }) {
    return <div className={styles.participants} aria-label="Participantes conectados">
        {participants.map(person => <span key={person.conexao} title={person.nome}
            style={{ background: participantColor(person.conexao) }} aria-label={person.nome}>
            {person.conexao === self ? "Você" : person.nome.split(/\s+/).slice(0, 2).map(name => name[0]).join("")}
        </span>)}
    </div>;
}

export function MindMapRemoteOverlay({ participants, self, document }: {
    participants: MapParticipant[]; self: string; document: MindMapDocument;
}) {
    const nodes = new Map(document.nos.map(node => [node.id, node]));
    return <ViewportPortal>
        {participants.filter(participant => participant.conexao !== self).map(participant => {
            const color = participantColor(participant.conexao);
            const previews = new Map(participant.previa.map(preview => [preview.id, preview]));
            const indicated = new Set([...participant.selecionados, ...previews.keys(), ...(participant.bloqueio ? [participant.bloqueio] : [])]);
            return <div key={participant.conexao} aria-hidden="true" className={styles.remoteLayer}>
                {participant.cursor && <div className={styles.remoteCursor} style={{
                    transform: `translate(${participant.cursor.x}px,${participant.cursor.y}px)`, color,
                }}><span style={{ background: color }}>{participant.nome}</span></div>}
                {[...indicated].map(id => {
                    const geometry = previews.get(id) ?? nodes.get(id);
                    if (!geometry) return null;
                    return <div key={id} className={styles.remoteElement} data-preview={previews.has(id)} style={{
                        transform: `translate(${geometry.x}px,${geometry.y}px)`, width: geometry.largura, height: geometry.altura,
                        borderColor: color,
                    }}>{participant.bloqueio === id && <span style={{ background: color }}>{participant.nome} editando</span>}</div>;
                })}
            </div>;
        })}
    </ViewportPortal>;
}
