import { Dialog } from "@base-ui/react/dialog";
import { ArrowDown, ArrowLeft, ArrowUp, Plus, Trash2, X } from "lucide-react";
import { useCallback, useEffect, useRef, useState, type FormEvent, type ReactNode } from "react";
import { Link, Navigate, useBlocker, useNavigate, useParams, useSearchParams } from "react-router";

import { useToast } from "@/contexts/ToastContext";
import { useAuth } from "@/hooks/useAuth";
import { CANAL, deInputLocal, MOMENTO, opcoes, paraInputLocal, PRIORIDADE, RISCO, TIPO_GMUD, TIPO_IMPACTO } from "@/lib/gmud";
import { getDepartmentsForProcedure } from "@/services/departmentService";
import { createGmud, getAmbientesGmud, getGmud, getUsuariosGmud, GmudApiError, updateGmud } from "@/services/gmudService";
import type { Department } from "@/types/Department";
import type {
    CanalComunicacao,
    GmudDetalhe,
    GmudFormulario,
    GmudReferencia,
    GmudRegra,
    MomentoComunicacao,
    NivelRisco,
    PrioridadeGmud,
    TipoGmud,
    TipoImpacto,
    UsuarioResumo,
} from "@/types/Gmud";

import styles from "./Gmud.module.css";
import { Carregando, RegrasLista } from "./GmudParts";

const TITULO_MAXIMO = 120;
const PROTOCOLO_MAXIMO = 50;

let proximaChave = 0;
const novaChave = () => `item-${++proximaChave}`;

interface SetorForm {
    chave: string;
    departamentoId: string;
    tipoImpacto: TipoImpacto;
    descricao: string;
}

interface PassoForm {
    chave: string;
    descricao: string;
    responsavel: string;
}

interface ComunicacaoForm {
    chave: string;
    parte: string;
    contato: string;
    canal: CanalComunicacao | "";
    momento: MomentoComunicacao | "";
}

/** Estado editável: datas no formato do input datetime-local e números como texto. */
interface FormState {
    titulo: string;
    tipo: TipoGmud;
    prioridade: PrioridadeGmud;
    oQueSeraFeito: string;
    justificativa: string;
    riscoNaoImplementacao: string;
    protocolosIxc: string[];
    ambientesAfetados: string[];
    haveraIndisponibilidade: boolean;
    duracaoIndisponibilidadeMinutos: string;
    impactaClientes: boolean;
    quantidadeClientes: string;
    risco: NivelRisco;
    mitigacao: string;
    inicioPrevisto: string;
    fimPrevisto: string;
    deadline: string;
    pontoNaoRetorno: string;
    precisaBackup: boolean;
    backupResponsavel: string;
    backupEm: string;
    criterioRollback: string;
    tempoRollbackMinutos: string;
    responsavelTecnicoId: string;
    setores: SetorForm[];
    passosExecucao: PassoForm[];
    passosRollback: PassoForm[];
    comunicacoes: ComunicacaoForm[];
}

const VAZIO: FormState = {
    titulo: "",
    tipo: "Normal",
    prioridade: "Media",
    oQueSeraFeito: "",
    justificativa: "",
    riscoNaoImplementacao: "",
    protocolosIxc: [],
    ambientesAfetados: [],
    haveraIndisponibilidade: false,
    duracaoIndisponibilidadeMinutos: "",
    impactaClientes: false,
    quantidadeClientes: "",
    risco: "Baixo",
    mitigacao: "",
    inicioPrevisto: "",
    fimPrevisto: "",
    deadline: "",
    pontoNaoRetorno: "",
    precisaBackup: false,
    backupResponsavel: "",
    backupEm: "",
    criterioRollback: "",
    tempoRollbackMinutos: "",
    responsavelTecnicoId: "",
    setores: [],
    passosExecucao: [],
    passosRollback: [],
    comunicacoes: [],
};

const texto = (valor: number | null) => (valor === null ? "" : String(valor));

function numero(valor: string): number | null {
    if (!valor.trim()) {
        return null;
    }

    const convertido = Number(valor);
    return Number.isFinite(convertido) ? Math.trunc(convertido) : null;
}

function setoresDe(gmud: GmudDetalhe): SetorForm[] {
    return gmud.setores.map((setor) => ({
        chave: novaChave(),
        departamentoId: setor.departamento.id,
        tipoImpacto: setor.tipoImpacto,
        descricao: setor.descricao,
    }));
}

function comunicacoesDe(gmud: GmudDetalhe): ComunicacaoForm[] {
    return gmud.comunicacoes.map((comunicacao) => ({
        chave: novaChave(),
        parte: comunicacao.parte,
        contato: comunicacao.contato,
        canal: comunicacao.canal ?? "",
        momento: comunicacao.momento ?? "",
    }));
}

function deDetalhe(gmud: GmudDetalhe): FormState {
    const passos = (lista: GmudDetalhe["passosExecucao"]) =>
        lista.map((passo) => ({ chave: novaChave(), descricao: passo.descricao, responsavel: passo.responsavel }));

    return {
        titulo: gmud.titulo,
        tipo: gmud.tipo,
        prioridade: gmud.prioridade,
        oQueSeraFeito: gmud.oQueSeraFeito,
        justificativa: gmud.justificativa,
        riscoNaoImplementacao: gmud.riscoNaoImplementacao,
        protocolosIxc: gmud.protocolosIxc,
        ambientesAfetados: gmud.ambientesAfetados,
        haveraIndisponibilidade: gmud.haveraIndisponibilidade,
        duracaoIndisponibilidadeMinutos: texto(gmud.duracaoIndisponibilidadeMinutos),
        impactaClientes: gmud.impactaClientes,
        quantidadeClientes: texto(gmud.quantidadeClientes),
        risco: gmud.risco,
        mitigacao: gmud.mitigacao,
        inicioPrevisto: paraInputLocal(gmud.inicioPrevisto),
        fimPrevisto: paraInputLocal(gmud.fimPrevisto),
        deadline: paraInputLocal(gmud.deadline),
        pontoNaoRetorno: paraInputLocal(gmud.pontoNaoRetorno),
        precisaBackup: gmud.precisaBackup,
        backupResponsavel: gmud.backupResponsavel,
        backupEm: paraInputLocal(gmud.backupEm),
        criterioRollback: gmud.criterioRollback,
        tempoRollbackMinutos: texto(gmud.tempoRollbackMinutos),
        responsavelTecnicoId: gmud.responsavelTecnico?.id ?? "",
        setores: setoresDe(gmud),
        passosExecucao: passos(gmud.passosExecucao),
        passosRollback: passos(gmud.passosRollback),
        comunicacoes: comunicacoesDe(gmud),
    };
}

/** Correção: parte dos setores, ambientes, protocolos, pessoas e comunicação da GMUD original; o plano é novo. */
function deOrigem(origem: GmudDetalhe): FormState {
    return {
        ...VAZIO,
        titulo: `Correção: ${origem.titulo}`.slice(0, TITULO_MAXIMO),
        prioridade: origem.prioridade,
        protocolosIxc: origem.protocolosIxc,
        ambientesAfetados: origem.ambientesAfetados,
        haveraIndisponibilidade: origem.haveraIndisponibilidade,
        duracaoIndisponibilidadeMinutos: texto(origem.duracaoIndisponibilidadeMinutos),
        impactaClientes: origem.impactaClientes,
        quantidadeClientes: texto(origem.quantidadeClientes),
        risco: origem.risco,
        responsavelTecnicoId: origem.responsavelTecnico?.id ?? "",
        setores: setoresDe(origem),
        comunicacoes: comunicacoesDe(origem),
    };
}

function paraFormulario(form: FormState): GmudFormulario {
    return {
        titulo: form.titulo.trim(),
        tipo: form.tipo,
        prioridade: form.prioridade,
        oQueSeraFeito: form.oQueSeraFeito,
        justificativa: form.justificativa,
        riscoNaoImplementacao: form.riscoNaoImplementacao,
        protocolosIxc: form.protocolosIxc,
        ambientesAfetados: form.ambientesAfetados,
        haveraIndisponibilidade: form.haveraIndisponibilidade,
        duracaoIndisponibilidadeMinutos: form.haveraIndisponibilidade ? numero(form.duracaoIndisponibilidadeMinutos) : null,
        impactaClientes: form.impactaClientes,
        quantidadeClientes: form.impactaClientes ? numero(form.quantidadeClientes) : null,
        risco: form.risco,
        mitigacao: form.mitigacao,
        inicioPrevisto: deInputLocal(form.inicioPrevisto),
        fimPrevisto: deInputLocal(form.fimPrevisto),
        deadline: deInputLocal(form.deadline),
        pontoNaoRetorno: deInputLocal(form.pontoNaoRetorno),
        precisaBackup: form.precisaBackup,
        backupResponsavel: form.precisaBackup ? form.backupResponsavel : "",
        backupEm: form.precisaBackup ? deInputLocal(form.backupEm) : null,
        criterioRollback: form.criterioRollback,
        tempoRollbackMinutos: numero(form.tempoRollbackMinutos),
        responsavelTecnicoId: form.responsavelTecnicoId || null,
        setores: form.setores.map(({ departamentoId, tipoImpacto, descricao }) => ({ departamentoId, tipoImpacto, descricao })),
        passosExecucao: form.passosExecucao.map(({ descricao, responsavel }) => ({ descricao, responsavel })),
        passosRollback: form.passosRollback.map(({ descricao, responsavel }) => ({ descricao, responsavel })),
        comunicacoes: form.comunicacoes.map(({ parte, contato, canal, momento }) => ({
            parte,
            contato,
            canal: canal || null,
            momento: momento || null,
        })),
    };
}

function Secao({ titulo, dica, children }: { titulo: string; dica?: string; children: ReactNode }) {
    return (
        <section className={styles.section}>
            <h2>{titulo}</h2>
            {dica && <p className={styles.sectionHint}>{dica}</p>}
            <div className={styles.sectionBody}>{children}</div>
        </section>
    );
}

/** Lista com inclusão, exclusão e reordenação de itens. */
function ListaRepetivel<T extends { chave: string }>({ itens, rotulo, vazio, onChange, criar, renderizar }: {
    itens: T[];
    rotulo: string;
    vazio: string;
    onChange: (itens: T[]) => void;
    criar: () => T;
    renderizar: (item: T, alterar: (parcial: Partial<T>) => void, indice: number) => ReactNode;
}) {
    function mover(indice: number, destino: number) {
        const copia = [...itens];
        const [item] = copia.splice(indice, 1);
        copia.splice(destino, 0, item);
        onChange(copia);
    }

    return (
        <div className={styles.repeatList}>
            {itens.length === 0 && <p className={styles.sectionHint}>{vazio}</p>}

            {itens.map((item, indice) => (
                <div key={item.chave} className={styles.repeatItem}>
                    <span className={styles.repeatIndex}>{indice + 1}</span>
                    <div className={styles.repeatFields}>
                        {renderizar(
                            item,
                            (parcial) => onChange(itens.map((atual) => (atual.chave === item.chave ? { ...atual, ...parcial } : atual))),
                            indice,
                        )}
                    </div>
                    <div className={styles.repeatControls}>
                        <button
                            type="button"
                            className={styles.iconButton}
                            disabled={indice === 0}
                            onClick={() => mover(indice, indice - 1)}
                            aria-label={`Mover ${rotulo} ${indice + 1} para cima`}
                        >
                            <ArrowUp size={14} aria-hidden="true" />
                        </button>
                        <button
                            type="button"
                            className={styles.iconButton}
                            disabled={indice === itens.length - 1}
                            onClick={() => mover(indice, indice + 1)}
                            aria-label={`Mover ${rotulo} ${indice + 1} para baixo`}
                        >
                            <ArrowDown size={14} aria-hidden="true" />
                        </button>
                        <button
                            type="button"
                            className={styles.iconButton}
                            onClick={() => onChange(itens.filter((atual) => atual.chave !== item.chave))}
                            aria-label={`Remover ${rotulo} ${indice + 1}`}
                        >
                            <Trash2 size={14} aria-hidden="true" />
                        </button>
                    </div>
                </div>
            ))}

            <button type="button" className={`${styles.button} ${styles.addButton}`} onClick={() => onChange([...itens, criar()])}>
                <Plus size={14} aria-hidden="true" /> Adicionar {rotulo}
            </button>
        </div>
    );
}

/** Protocolos IXC: digita o número e confirma com Enter ou Adicionar. */
function Protocolos({ valores, onChange }: { valores: string[]; onChange: (valores: string[]) => void }) {
    const [novo, setNovo] = useState("");

    function adicionar() {
        const numeroProtocolo = novo.trim();

        if (numeroProtocolo && !valores.some((valor) => valor.toLowerCase() === numeroProtocolo.toLowerCase())) {
            onChange([...valores, numeroProtocolo]);
        }

        setNovo("");
    }

    return (
        <div className={styles.field}>
            <label htmlFor="protocoloIxc">Protocolos IXC</label>
            <div className={styles.inlineAdd}>
                <input
                    id="protocoloIxc"
                    value={novo}
                    maxLength={PROTOCOLO_MAXIMO}
                    onChange={(event) => setNovo(event.target.value)}
                    onKeyDown={(event) => {
                        if (event.key === "Enter") {
                            event.preventDefault();
                            adicionar();
                        }
                    }}
                    placeholder="Número do protocolo"
                />
                <button type="button" className={styles.button} onClick={adicionar} disabled={!novo.trim()}>
                    <Plus size={14} aria-hidden="true" /> Adicionar
                </button>
            </div>
            {valores.length > 0 ? (
                <ul className={styles.chips} aria-label="Protocolos IXC incluídos">
                    {valores.map((valor) => (
                        <li key={valor} className={styles.chip}>
                            {valor}
                            <button
                                type="button"
                                onClick={() => onChange(valores.filter((atual) => atual !== valor))}
                                aria-label={`Remover protocolo ${valor}`}
                            >
                                <X size={12} aria-hidden="true" />
                            </button>
                        </li>
                    ))}
                </ul>
            ) : (
                <span className={styles.fieldHint}>Opcional. Inclua quantos protocolos forem necessários.</span>
            )}
        </div>
    );
}

function Passos({ itens, rotulo, onChange }: { itens: PassoForm[]; rotulo: string; onChange: (itens: PassoForm[]) => void }) {
    return (
        <ListaRepetivel
            itens={itens}
            rotulo={rotulo}
            vazio="Nenhum passo incluído."
            onChange={onChange}
            criar={() => ({ chave: novaChave(), descricao: "", responsavel: "" })}
            renderizar={(passo, alterar, indice) => (
                <div className={styles.gridStep}>
                    <div className={styles.field}>
                        <label htmlFor={`${passo.chave}-descricao`}>Descrição</label>
                        <input
                            id={`${passo.chave}-descricao`}
                            value={passo.descricao}
                            onChange={(event) => alterar({ descricao: event.target.value })}
                            placeholder={indice === 0 ? "Ex.: Salvar a configuração atual" : undefined}
                        />
                    </div>
                    <div className={styles.field}>
                        <label htmlFor={`${passo.chave}-responsavel`}>Responsável</label>
                        <input
                            id={`${passo.chave}-responsavel`}
                            value={passo.responsavel}
                            onChange={(event) => alterar({ responsavel: event.target.value })}
                            placeholder="Pessoa, equipe ou terceiro"
                        />
                    </div>
                </div>
            )}
        />
    );
}

type Carga =
    | { tipo: "erro"; mensagem: string }
    | { tipo: "pronto"; form: FormState; gmud?: GmudDetalhe; origem?: GmudReferencia };

export function GmudForm() {
    const { gmudId } = useParams();
    const [searchParams] = useSearchParams();
    const origemId = gmudId ? null : searchParams.get("origem");
    const navigate = useNavigate();
    const notify = useToast();
    const { hasRole } = useAuth();
    const canWrite = hasRole("Admin") || hasRole("Editor");

    const chaveCarga = `${gmudId ?? "nova"}|${origemId ?? ""}`;
    const [carga, setCarga] = useState<{ chave: string; resultado: Carga }>();
    const [usuarios, setUsuarios] = useState<UsuarioResumo[]>([]);
    const [departamentos, setDepartamentos] = useState<Department[]>([]);
    const [ambientes, setAmbientes] = useState<string[]>([]);
    const [form, setForm] = useState<FormState>(VAZIO);
    const [salvo, setSalvo] = useState<string>("");
    const [salvando, setSalvando] = useState(false);
    const [erro, setErro] = useState("");
    const [regras, setRegras] = useState<GmudRegra[]>([]);
    const navegandoAposSalvar = useRef(false);
    const continuarRef = useRef<HTMLButtonElement>(null);

    const resultado = carga?.chave === chaveCarga ? carga.resultado : undefined;
    const gmud = resultado?.tipo === "pronto" ? resultado.gmud : undefined;
    const origem = resultado?.tipo === "pronto" ? resultado.origem : undefined;
    const alterado = resultado?.tipo === "pronto" && JSON.stringify(form) !== salvo;

    const deveBloquear = useCallback(() => alterado && !navegandoAposSalvar.current, [alterado]);
    const blocker = useBlocker(deveBloquear);

    useEffect(() => {
        if (!alterado) {
            return;
        }

        function confirmarSaida(event: BeforeUnloadEvent) {
            if (!navegandoAposSalvar.current) {
                event.preventDefault();
                event.returnValue = true;
            }
        }

        window.addEventListener("beforeunload", confirmarSaida);
        return () => window.removeEventListener("beforeunload", confirmarSaida);
    }, [alterado]);

    useEffect(() => {
        if (!canWrite) {
            return;
        }

        const controller = new AbortController();

        async function carregar(): Promise<Carga> {
            const [listaUsuarios, listaDepartamentos, listaAmbientes, detalhe, detalheOrigem] = await Promise.all([
                getUsuariosGmud(controller.signal),
                getDepartmentsForProcedure(controller.signal),
                getAmbientesGmud(controller.signal),
                gmudId ? getGmud(gmudId, controller.signal) : Promise.resolve(undefined),
                origemId ? getGmud(origemId, controller.signal) : Promise.resolve(undefined),
            ]);

            setUsuarios(listaUsuarios);
            setDepartamentos(listaDepartamentos);
            setAmbientes(listaAmbientes);

            if (detalhe) {
                return { tipo: "pronto", form: deDetalhe(detalhe), gmud: detalhe };
            }

            if (detalheOrigem) {
                if (detalheOrigem.status !== "Concluida") {
                    return { tipo: "erro", mensagem: "Só uma GMUD concluída pode receber uma GMUD de correção." };
                }

                return {
                    tipo: "pronto",
                    form: deOrigem(detalheOrigem),
                    origem: { id: detalheOrigem.id, codigo: detalheOrigem.codigo, titulo: detalheOrigem.titulo, status: detalheOrigem.status },
                };
            }

            return { tipo: "pronto", form: VAZIO };
        }

        carregar()
            .then((resultadoCarga) => {
                if (resultadoCarga.tipo === "pronto") {
                    setForm(resultadoCarga.form);
                    setSalvo(origemId ? JSON.stringify(VAZIO) : JSON.stringify(resultadoCarga.form));
                }

                setErro("");
                setRegras([]);
                setCarga({ chave: chaveCarga, resultado: resultadoCarga });
            })
            .catch((error: Error) => {
                if (!controller.signal.aborted) {
                    setCarga({ chave: chaveCarga, resultado: { tipo: "erro", mensagem: error.message } });
                }
            });

        return () => controller.abort();
    }, [canWrite, gmudId, origemId, chaveCarga]);

    function alterar<K extends keyof FormState>(campo: K, valor: FormState[K]) {
        setForm((atual) => ({ ...atual, [campo]: valor }));
    }

    async function salvar(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if (salvando) {
            return;
        }

        if (!form.titulo.trim()) {
            setErro("Informe o título da GMUD.");
            return;
        }

        setSalvando(true);
        setErro("");
        setRegras([]);

        try {
            const dados = paraFormulario(form);
            let id = gmudId;

            if (gmudId) {
                await updateGmud(gmudId, dados);
            } else {
                id = await createGmud(dados, origem?.id);
            }

            setSalvo(JSON.stringify(form));
            notify({ type: "success", message: gmudId ? "GMUD salva." : "GMUD criada como rascunho." });
            navegandoAposSalvar.current = true;

            try {
                navigate(`/gmuds/${id}`);
            } finally {
                navegandoAposSalvar.current = false;
            }
        } catch (error) {
            const apiError = error instanceof GmudApiError ? error : null;
            setErro(apiError?.message ?? "Não foi possível salvar a GMUD.");
            setRegras(apiError?.regras ?? []);
        } finally {
            setSalvando(false);
        }
    }

    if (!canWrite) {
        return <Navigate to={gmudId ? `/gmuds/${gmudId}` : "/gmuds"} replace />;
    }

    if (!resultado) {
        return <Carregando />;
    }

    if (resultado.tipo === "erro") {
        return (
            <div className={styles.page}>
                <Link to="/gmuds" className={styles.back}>
                    <ArrowLeft size={15} aria-hidden="true" /> GMUDs
                </Link>
                <div className={styles.empty}>
                    <p>{resultado.mensagem}</p>
                </div>
            </div>
        );
    }

    if (gmud && !gmud.acoes.podeEditar) {
        return <Navigate to={`/gmuds/${gmud.id}`} replace />;
    }

    const voltarPara = gmud ? `/gmuds/${gmud.id}` : origem ? `/gmuds/${origem.id}` : "/gmuds";
    const editandoAprovada = gmud?.status === "Aprovada";
    const opcoesUsuarios = usuarios.map((usuario) => (
        <option key={usuario.id} value={usuario.id}>{usuario.nome}</option>
    ));

    return (
        <div className={styles.page}>
            <Dialog.Root
                open={blocker.state === "blocked"}
                onOpenChange={(aberto) => {
                    if (!aberto && blocker.state === "blocked") blocker.reset();
                }}
            >
                <Dialog.Portal>
                    <Dialog.Backdrop className={styles.backdrop} />
                    <Dialog.Popup className={styles.dialog} initialFocus={continuarRef}>
                        <Dialog.Title>Descartar alterações?</Dialog.Title>
                        <Dialog.Description className={styles.dialogDescription}>
                            As alterações feitas nesta GMUD desde o último salvamento serão perdidas.
                        </Dialog.Description>
                        <div className={styles.dialogActions}>
                            <Dialog.Close ref={continuarRef} className={styles.button}>Continuar editando</Dialog.Close>
                            <button type="button" className={styles.dangerButton} onClick={() => blocker.proceed?.()}>
                                Descartar alterações
                            </button>
                        </div>
                    </Dialog.Popup>
                </Dialog.Portal>
            </Dialog.Root>

            <Link to={voltarPara} className={styles.back}>
                <ArrowLeft size={15} aria-hidden="true" /> Voltar
            </Link>

            <header className={styles.header}>
                <div>
                    <div className={styles.title}>
                        <h1>{gmud ? "Editar GMUD" : origem ? "GMUD de correção" : "Nova GMUD"}</h1>
                    </div>
                    <p className={styles.subtitle}>
                        {gmud?.codigo && <span className={styles.code}>{gmud.codigo} · </span>}
                        Salve como rascunho quantas vezes precisar. O envio para validação fica na página da GMUD, que mostra
                        o que ainda falta preencher.
                    </p>
                </div>
            </header>

            {origem && (
                <div className={`${styles.alert} ${styles.alertInfo} ${styles.alertSpaced}`}>
                    <p>
                        Corrige a <Link to={`/gmuds/${origem.id}`}><strong>{origem.codigo ?? "GMUD"}</strong></Link> — {origem.titulo}.
                        Setores, ambientes, protocolos, responsável técnico e comunicação foram copiados da original; revise e descreva o novo plano.
                    </p>
                </div>
            )}

            {editandoAprovada && (
                <div className={`${styles.alert} ${styles.alertInfo} ${styles.alertSpaced}`}>
                    <p>
                        Esta GMUD já está aprovada. Ao salvar, ela volta para validação e todos os setores precisam dar o De acordo de novo.
                    </p>
                </div>
            )}

            <form className={styles.form} onSubmit={salvar} inert={salvando} noValidate>
                <Secao titulo="Identificação">
                    <div className={styles.field}>
                        <label htmlFor="titulo">Título</label>
                        <input
                            id="titulo"
                            value={form.titulo}
                            maxLength={TITULO_MAXIMO}
                            onChange={(event) => alterar("titulo", event.target.value)}
                            placeholder="Ex.: Troca do roteador de borda do POP Centro"
                            required
                        />
                        <span className={styles.fieldHint}>{form.titulo.length}/{TITULO_MAXIMO}</span>
                    </div>
                    <div className={styles.grid2}>
                        <div className={styles.field}>
                            <label htmlFor="tipo">Tipo</label>
                            <select
                                id="tipo"
                                value={form.tipo}
                                disabled={Boolean(gmud && gmud.status !== "Rascunho")}
                                onChange={(event) => alterar("tipo", event.target.value as TipoGmud)}
                            >
                                {opcoes(TIPO_GMUD).map((opcao) => (
                                    <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                ))}
                            </select>
                            <span className={styles.fieldHint}>
                                {form.tipo === "Emergencial"
                                    ? "Executada sem validação prévia; os setores comentam depois e um gerente aprova."
                                    : "Os setores impactados dão De acordo antes da execução."}
                            </span>
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="prioridade">Prioridade</label>
                            <select
                                id="prioridade"
                                value={form.prioridade}
                                onChange={(event) => alterar("prioridade", event.target.value as PrioridadeGmud)}
                            >
                                {opcoes(PRIORIDADE).map((opcao) => (
                                    <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                ))}
                            </select>
                        </div>
                    </div>
                    <Protocolos valores={form.protocolosIxc} onChange={(valores) => alterar("protocolosIxc", valores)} />
                </Secao>

                <Secao titulo="Descrição">
                    <div className={styles.field}>
                        <label htmlFor="oQueSeraFeito">O que será feito</label>
                        <textarea id="oQueSeraFeito" rows={3} value={form.oQueSeraFeito} onChange={(event) => alterar("oQueSeraFeito", event.target.value)} />
                    </div>
                    <div className={styles.field}>
                        <label htmlFor="justificativa">Justificativa</label>
                        <textarea id="justificativa" rows={3} value={form.justificativa} onChange={(event) => alterar("justificativa", event.target.value)} />
                    </div>
                    <fieldset className={styles.fieldset}>
                        <legend className={styles.fieldLabel}>Ambientes afetados</legend>
                        <div className={styles.checkGrid}>
                            {ambientes.map((ambiente) => (
                                <label key={ambiente} className={styles.check}>
                                    <input
                                        type="checkbox"
                                        checked={form.ambientesAfetados.includes(ambiente)}
                                        onChange={(event) =>
                                            alterar(
                                                "ambientesAfetados",
                                                event.target.checked
                                                    ? ambientes.filter((item) => item === ambiente || form.ambientesAfetados.includes(item))
                                                    : form.ambientesAfetados.filter((item) => item !== ambiente),
                                            )
                                        }
                                    />
                                    {ambiente}
                                </label>
                            ))}
                        </div>
                        <span className={styles.fieldHint}>Marque pelo menos um.</span>
                    </fieldset>
                </Secao>

                <Secao
                    titulo="Impacto"
                    dica="Inclua cada setor afetado. Um Editor ou Admin vinculado ao setor dá o De acordo por ele; o solicitante e o responsável técnico não validam esta GMUD."
                >
                    <div className={styles.grid2}>
                        <div className={styles.field}>
                            <label className={styles.check}>
                                <input
                                    type="checkbox"
                                    checked={form.haveraIndisponibilidade}
                                    onChange={(event) => alterar("haveraIndisponibilidade", event.target.checked)}
                                />
                                Haverá indisponibilidade
                            </label>
                            {form.haveraIndisponibilidade && (
                                <>
                                    <label htmlFor="duracao">Duração estimada (minutos)</label>
                                    <input
                                        id="duracao"
                                        type="number"
                                        min={1}
                                        inputMode="numeric"
                                        value={form.duracaoIndisponibilidadeMinutos}
                                        onChange={(event) => alterar("duracaoIndisponibilidadeMinutos", event.target.value)}
                                    />
                                </>
                            )}
                        </div>
                        <div className={styles.field}>
                            <label className={styles.check}>
                                <input
                                    type="checkbox"
                                    checked={form.impactaClientes}
                                    onChange={(event) => alterar("impactaClientes", event.target.checked)}
                                />
                                Impacta clientes
                            </label>
                            {form.impactaClientes && (
                                <>
                                    <label htmlFor="clientes">Quantidade estimada de clientes</label>
                                    <input
                                        id="clientes"
                                        type="number"
                                        min={1}
                                        inputMode="numeric"
                                        value={form.quantidadeClientes}
                                        onChange={(event) => alterar("quantidadeClientes", event.target.value)}
                                    />
                                </>
                            )}
                        </div>
                    </div>

                    <span className={styles.fieldLabel}>Setores impactados</span>
                    <ListaRepetivel
                        itens={form.setores}
                        rotulo="setor"
                        vazio="Nenhum setor incluído."
                        onChange={(setores) => alterar("setores", setores)}
                        criar={(): SetorForm => ({ chave: novaChave(), departamentoId: "", tipoImpacto: "Degradado", descricao: "" })}
                        renderizar={(setor, alterarSetor) => (
                            <>
                                <div className={styles.grid2}>
                                    <div className={styles.field}>
                                        <label htmlFor={`${setor.chave}-departamento`}>Setor</label>
                                        <select
                                            id={`${setor.chave}-departamento`}
                                            value={setor.departamentoId}
                                            onChange={(event) => alterarSetor({ departamentoId: event.target.value })}
                                        >
                                            <option value="">Selecione</option>
                                            {departamentos.map((departamento) => (
                                                <option key={departamento.id} value={departamento.id}>{departamento.name}</option>
                                            ))}
                                        </select>
                                    </div>
                                    <div className={styles.field}>
                                        <label htmlFor={`${setor.chave}-impacto`}>Impacto</label>
                                        <select
                                            id={`${setor.chave}-impacto`}
                                            value={setor.tipoImpacto}
                                            onChange={(event) => alterarSetor({ tipoImpacto: event.target.value as TipoImpacto })}
                                        >
                                            {opcoes(TIPO_IMPACTO).map((opcao) => (
                                                <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                            ))}
                                        </select>
                                    </div>
                                </div>
                                <div className={styles.field}>
                                    <label htmlFor={`${setor.chave}-descricao`}>Como o setor é afetado</label>
                                    <input
                                        id={`${setor.chave}-descricao`}
                                        value={setor.descricao}
                                        onChange={(event) => alterarSetor({ descricao: event.target.value })}
                                        placeholder="Ex.: Sistema de atendimento lento por até 10 minutos"
                                    />
                                </div>
                            </>
                        )}
                    />
                </Secao>

                <Secao titulo="Responsável técnico" dica="Quem executa a mudança. Ele e os Editores ou Admins dos setores impactados registram a execução no sistema.">
                    <div className={`${styles.field} ${styles.narrow}`}>
                        <label htmlFor="responsavel">Responsável técnico</label>
                        <select id="responsavel" value={form.responsavelTecnicoId} onChange={(event) => alterar("responsavelTecnicoId", event.target.value)}>
                            <option value="">Selecione</option>
                            {opcoesUsuarios}
                        </select>
                    </div>
                </Secao>

                <Secao titulo="Risco">
                    <div className={styles.gridSideMain}>
                        <div className={styles.field}>
                            <label htmlFor="risco">Nível de risco</label>
                            <select id="risco" value={form.risco} onChange={(event) => alterar("risco", event.target.value as NivelRisco)}>
                                {opcoes(RISCO).map((opcao) => (
                                    <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                ))}
                            </select>
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="mitigacao">Mitigação</label>
                            <textarea id="mitigacao" rows={2} value={form.mitigacao} onChange={(event) => alterar("mitigacao", event.target.value)} />
                            <span className={styles.fieldHint}>Obrigatória para risco médio ou alto.</span>
                        </div>
                    </div>
                    <div className={styles.field}>
                        <label htmlFor="riscoNaoImplementacao">Risco da não implementação</label>
                        <textarea
                            id="riscoNaoImplementacao"
                            rows={2}
                            value={form.riscoNaoImplementacao}
                            onChange={(event) => alterar("riscoNaoImplementacao", event.target.value)}
                            placeholder="O que pode acontecer se a mudança não for feita"
                        />
                    </div>
                </Secao>

                <Secao titulo="Janela" dica="Horários no seu fuso. O deadline é o limite para tudo estar de volta, inclusive após rollback.">
                    <div className={styles.grid4}>
                        <div className={styles.field}>
                            <label htmlFor="inicio">Início previsto</label>
                            <input id="inicio" type="datetime-local" value={form.inicioPrevisto} onChange={(event) => alterar("inicioPrevisto", event.target.value)} />
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="fim">Fim previsto</label>
                            <input id="fim" type="datetime-local" value={form.fimPrevisto} onChange={(event) => alterar("fimPrevisto", event.target.value)} />
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="deadline">Deadline</label>
                            <input id="deadline" type="datetime-local" value={form.deadline} onChange={(event) => alterar("deadline", event.target.value)} />
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="pnr">Ponto de não retorno</label>
                            <input id="pnr" type="datetime-local" value={form.pontoNaoRetorno} onChange={(event) => alterar("pontoNaoRetorno", event.target.value)} />
                        </div>
                    </div>

                    <label className={styles.check}>
                        <input type="checkbox" checked={form.precisaBackup} onChange={(event) => alterar("precisaBackup", event.target.checked)} />
                        Precisa de backup antes da mudança
                    </label>

                    {form.precisaBackup && (
                        <div className={styles.grid2}>
                            <div className={styles.field}>
                                <label htmlFor="backupResponsavel">Responsável pelo backup</label>
                                <input id="backupResponsavel" value={form.backupResponsavel} onChange={(event) => alterar("backupResponsavel", event.target.value)} />
                            </div>
                            <div className={styles.field}>
                                <label htmlFor="backupEm">Backup em</label>
                                <input id="backupEm" type="datetime-local" value={form.backupEm} onChange={(event) => alterar("backupEm", event.target.value)} />
                            </div>
                        </div>
                    )}
                </Secao>

                <Secao titulo="Plano de execução" dica="Passos na ordem em que serão executados.">
                    <Passos itens={form.passosExecucao} rotulo="passo" onChange={(passos) => alterar("passosExecucao", passos)} />
                </Secao>

                <Secao titulo="Rollback" dica="Obrigatório para risco médio ou alto: critério, tempo e pelo menos um passo.">
                    <div className={styles.gridMainSide}>
                        <div className={styles.field}>
                            <label htmlFor="criterio">Critério de acionamento</label>
                            <textarea id="criterio" rows={2} value={form.criterioRollback} onChange={(event) => alterar("criterioRollback", event.target.value)} />
                        </div>
                        <div className={styles.field}>
                            <label htmlFor="tempoRollback">Tempo estimado (minutos)</label>
                            <input
                                id="tempoRollback"
                                type="number"
                                min={1}
                                inputMode="numeric"
                                value={form.tempoRollbackMinutos}
                                onChange={(event) => alterar("tempoRollbackMinutos", event.target.value)}
                            />
                        </div>
                    </div>
                    <span className={styles.fieldLabel}>Passos de rollback</span>
                    <Passos itens={form.passosRollback} rotulo="passo de rollback" onChange={(passos) => alterar("passosRollback", passos)} />
                </Secao>

                <Secao titulo="Comunicação" dica="Quem precisa ser avisado e quando. Se a mudança impacta clientes, inclua pelo menos uma comunicação.">
                    <ListaRepetivel
                        itens={form.comunicacoes}
                        rotulo="comunicação"
                        vazio="Nenhuma comunicação incluída."
                        onChange={(comunicacoes) => alterar("comunicacoes", comunicacoes)}
                        criar={(): ComunicacaoForm => ({ chave: novaChave(), parte: "", contato: "", canal: "", momento: "" })}
                        renderizar={(comunicacao, alterarComunicacao) => (
                            <div className={styles.grid4}>
                                <div className={styles.field}>
                                    <label htmlFor={`${comunicacao.chave}-parte`}>Parte</label>
                                    <input
                                        id={`${comunicacao.chave}-parte`}
                                        value={comunicacao.parte}
                                        onChange={(event) => alterarComunicacao({ parte: event.target.value })}
                                        placeholder="Ex.: Clientes, Diretoria"
                                    />
                                </div>
                                <div className={styles.field}>
                                    <label htmlFor={`${comunicacao.chave}-contato`}>Contato</label>
                                    <input
                                        id={`${comunicacao.chave}-contato`}
                                        value={comunicacao.contato}
                                        onChange={(event) => alterarComunicacao({ contato: event.target.value })}
                                    />
                                </div>
                                <div className={styles.field}>
                                    <label htmlFor={`${comunicacao.chave}-canal`}>Canal</label>
                                    <select
                                        id={`${comunicacao.chave}-canal`}
                                        value={comunicacao.canal}
                                        onChange={(event) => alterarComunicacao({ canal: event.target.value as CanalComunicacao | "" })}
                                    >
                                        <option value="">Selecione</option>
                                        {opcoes(CANAL).map((opcao) => (
                                            <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                        ))}
                                    </select>
                                </div>
                                <div className={styles.field}>
                                    <label htmlFor={`${comunicacao.chave}-momento`}>Momento</label>
                                    <select
                                        id={`${comunicacao.chave}-momento`}
                                        value={comunicacao.momento}
                                        onChange={(event) => alterarComunicacao({ momento: event.target.value as MomentoComunicacao | "" })}
                                    >
                                        <option value="">Selecione</option>
                                        {opcoes(MOMENTO).map((opcao) => (
                                            <option key={opcao.value} value={opcao.value}>{opcao.label}</option>
                                        ))}
                                    </select>
                                </div>
                            </div>
                        )}
                    />
                </Secao>

                {(erro || regras.length > 0) && (
                    <div className={`${styles.alert} ${styles.alertDanger}`} role="alert">
                        <p>{erro}</p>
                        {regras.length > 0 && <RegrasLista regras={regras.filter((regra) => regra.situacao !== "Ok")} />}
                    </div>
                )}

                <div className={styles.formFooter}>
                    <p>{alterado ? "Alterações não salvas." : "Nenhuma alteração pendente."}</p>
                    <Link to={voltarPara} className={styles.button}>Cancelar</Link>
                    <button type="submit" className={styles.primaryButton} disabled={salvando}>
                        {salvando ? "Salvando…" : editandoAprovada ? "Salvar e reenviar para aprovação" : "Salvar"}
                    </button>
                </div>
            </form>
        </div>
    );
}
