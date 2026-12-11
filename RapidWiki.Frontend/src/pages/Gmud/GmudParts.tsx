import clsx from "clsx";
import { AlertTriangle, CheckCircle2, CircleSlash, LoaderCircle, XCircle } from "lucide-react";

import { PRIORIDADE, RISCO, STATUS_GMUD } from "@/lib/gmud";
import type { GmudRegra, NivelRisco, PrioridadeGmud, StatusGmud, TipoGmud } from "@/types/Gmud";

import styles from "./Gmud.module.css";

const TOM_STATUS: Record<StatusGmud, string | undefined> = {
    Rascunho: undefined,
    EmValidacao: styles.toneWarning,
    Aprovada: styles.toneInfo,
    EmExecucao: styles.toneSpecial,
    ValidacaoExecucao: styles.toneWarning,
    Concluida: styles.toneSuccess,
    Cancelada: undefined,
};

const TOM_RISCO: Record<NivelRisco, string | undefined> = {
    Baixo: undefined,
    Medio: styles.toneWarning,
    Alto: styles.toneDanger,
};

const TOM_PRIORIDADE: Record<PrioridadeGmud, string | undefined> = {
    Baixa: undefined,
    Media: undefined,
    Alta: styles.toneWarning,
    Critica: styles.toneDanger,
};

export function StatusBadge({ status }: { status: StatusGmud }) {
    return <span className={clsx(styles.badge, TOM_STATUS[status])}>{STATUS_GMUD[status]}</span>;
}

export function GmudBadges({ status, tipo, prioridade, risco, aprovacaoPendente }: {
    status: StatusGmud;
    tipo: TipoGmud;
    prioridade: PrioridadeGmud;
    risco: NivelRisco;
    aprovacaoPendente: boolean;
}) {
    return (
        <span className={styles.badges}>
            <StatusBadge status={status} />
            {tipo === "Emergencial" && <span className={clsx(styles.badge, styles.toneDanger)}>Emergencial</span>}
            {aprovacaoPendente && <span className={clsx(styles.badge, styles.toneWarning)}>Aguardando gerente</span>}
            <span className={clsx(styles.badge, TOM_PRIORIDADE[prioridade])}>Prioridade {PRIORIDADE[prioridade].toLowerCase()}</span>
            <span className={clsx(styles.badge, TOM_RISCO[risco])}>Risco {RISCO[risco].toLowerCase()}</span>
        </span>
    );
}

export function Carregando() {
    return (
        <div className={styles.loading} role="status" aria-label="Carregando">
            <LoaderCircle size={22} className={styles.spin} aria-hidden="true" />
        </div>
    );
}

function IconeRegra({ situacao }: { situacao: GmudRegra["situacao"] }) {
    switch (situacao) {
        case "Ok":
            return <CheckCircle2 size={16} className={styles.iconOk} aria-label="Atendida" />;
        case "Erro":
            return <XCircle size={16} className={styles.iconErro} aria-label="Pendente" />;
        case "Alerta":
            return <AlertTriangle size={16} className={styles.iconAlerta} aria-label="Alerta" />;
        default:
            return <CircleSlash size={16} className={styles.iconNa} aria-label="Não se aplica" />;
    }
}

/** Lista de regras avaliadas pela API, com o que falta corrigir. */
export function RegrasLista({ regras }: { regras: GmudRegra[] }) {
    return (
        <ul className={styles.rules}>
            {regras.map((regra) => (
                <li key={regra.codigo} className={styles.rule}>
                    <IconeRegra situacao={regra.situacao} />
                    <span className={styles.ruleCode}>{regra.codigo}</span>
                    <span className={styles.ruleText}>
                        <strong>{regra.descricao}</strong>
                        {regra.mensagem && regra.situacao !== "Ok" && <span>{regra.mensagem}</span>}
                    </span>
                </li>
            ))}
        </ul>
    );
}
