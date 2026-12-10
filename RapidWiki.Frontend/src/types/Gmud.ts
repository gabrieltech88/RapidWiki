// Tipos da GMUD. Os campos seguem os nomes do contrato da API (app/v1/gmud), porque o módulo inteiro
// usa o vocabulário do processo (setor, validador, rollback) e a tradução não acrescentaria nada.
// Datas chegam em ISO 8601 UTC (sufixo Z) e são enviadas em ISO 8601 com fuso.

export type StatusGmud =
    | "Rascunho"
    | "EmValidacao"
    | "Aprovada"
    | "EmExecucao"
    | "ValidacaoExecucao"
    | "Concluida"
    | "Cancelada";

export type TipoGmud = "Normal" | "Emergencial";
export type PrioridadeGmud = "Baixa" | "Media" | "Alta" | "Critica";
export type NivelRisco = "Baixo" | "Medio" | "Alto";
export type TipoImpacto = "Indisponivel" | "Degradado" | "SemImpacto";
export type StatusPassoGmud = "Pendente" | "Feito" | "Pulado" | "Falhou";
export type StatusValidacao = "Pendente" | "DeAcordo" | "NaoDeAcordo";
export type StatusAvaliacao = "Pendente" | "SemRessalvas" | "ComRessalvas";
export type TipoOcorrencia = "Problema" | "ImpactoAcimaDoPrevisto" | "Outro";
export type CanalComunicacao = "Email" | "Telefone" | "WhatsApp" | "Chamado";
export type MomentoComunicacao = "Antes" | "Inicio" | "Fim" | "Rollback";
export type ResultadoGmud = "Sucesso" | "SucessoComRessalvas" | "Revertida";
export type PapelGmud = "Solicitante" | "Gerente" | "ResponsavelTecnico" | "Validador";
export type SituacaoRegra = "Ok" | "Erro" | "Alerta" | "NaoAplicavel";

export type AcaoGmud =
    | "Criada"
    | "Editada"
    | "Enviada"
    | "ValidacaoRegistrada"
    | "Aprovada"
    | "Devolvida"
    | "Cancelada"
    | "AlteradaAposAprovacao"
    | "ExecucaoIniciada"
    | "ExecucaoEncerrada"
    | "AvaliacaoRegistrada"
    | "Concluida";

export interface UsuarioResumo {
    id: string;
    nome: string;
}

export interface DepartamentoResumo {
    id: string;
    nome: string;
}

export interface GmudRegra {
    codigo: string;
    etapa: string;
    descricao: string;
    situacao: SituacaoRegra;
    mensagem: string | null;
}

export interface GmudListItem {
    id: string;
    codigo: string | null;
    titulo: string;
    tipo: TipoGmud;
    prioridade: PrioridadeGmud;
    status: StatusGmud;
    risco: NivelRisco;
    inicioPrevisto: string | null;
    fimPrevisto: string | null;
    impactaClientes: boolean;
    quantidadeClientes: number | null;
    aprovacaoPendente: boolean;
    solicitante: UsuarioResumo;
    responsavelTecnico: UsuarioResumo | null;
    setores: DepartamentoResumo[];
    quantidadeOcorrencias: number;
    atualizadoEm: string;
}

export interface GmudPagina {
    items: GmudListItem[];
    page: number;
    pageSize: number;
    totalItems: number;
    totalPages: number;
}

export interface GmudFiltros {
    page: number;
    search?: string;
    status?: StatusGmud;
    tipo?: TipoGmud;
    departamentoId?: string;
    de?: string;
    ate?: string;
}

export interface GmudSetor {
    id: string;
    departamento: DepartamentoResumo;
    tipoImpacto: TipoImpacto;
    descricao: string;
    validador: UsuarioResumo | null;
    statusValidacao: StatusValidacao;
    observacaoValidacao: string | null;
    validadoEm: string | null;
    avaliador: UsuarioResumo | null;
    statusAvaliacao: StatusAvaliacao;
    comentarioAvaliacao: string | null;
    avaliadoEm: string | null;
}

export interface GmudPasso {
    id: string;
    ordem: number;
    descricao: string;
    responsavel: string;
    status: StatusPassoGmud;
    executadoEm: string | null;
    executadoPor: UsuarioResumo | null;
}

export interface GmudComunicacao {
    id: string;
    ordem: number;
    parte: string;
    contato: string;
    canal: CanalComunicacao | null;
    momento: MomentoComunicacao | null;
    enviada: boolean;
    enviadaEm: string | null;
    enviadaPor: UsuarioResumo | null;
}

export interface GmudHistorico {
    id: string;
    acao: AcaoGmud;
    papel: PapelGmud;
    statusAnterior: StatusGmud | null;
    statusNovo: StatusGmud;
    comentario: string | null;
    data: string;
    usuario: UsuarioResumo;
}

export interface GmudOcorrencia {
    id: string;
    tipo: TipoOcorrencia;
    descricao: string;
    departamento: DepartamentoResumo | null;
    registradaPor: UsuarioResumo;
    registradaEm: string;
}

export interface GmudReferencia {
    id: string;
    codigo: string | null;
    titulo: string;
    status: StatusGmud;
}

export interface GmudAcoes {
    podeEditar: boolean;
    podeExcluir: boolean;
    podeEnviar: boolean;
    podeCancelar: boolean;
    setoresParaValidar: string[];
    podeAprovarEmergencial: boolean;
    podeIniciarExecucao: boolean;
    podeRegistrarPassos: boolean;
    podeRegistrarComunicacoes: boolean;
    podeEncerrarExecucao: boolean;
    setoresParaAvaliar: string[];
    podeRegistrarOcorrencia: boolean;
    podeCriarCorrecao: boolean;
}

export interface GmudDetalhe {
    id: string;
    codigo: string | null;
    titulo: string;
    tipo: TipoGmud;
    prioridade: PrioridadeGmud;
    status: StatusGmud;
    solicitante: UsuarioResumo;
    oQueSeraFeito: string;
    justificativa: string;
    riscoNaoImplementacao: string;
    protocolosIxc: string[];
    ambientesAfetados: string[];
    haveraIndisponibilidade: boolean;
    duracaoIndisponibilidadeMinutos: number | null;
    impactaClientes: boolean;
    quantidadeClientes: number | null;
    risco: NivelRisco;
    mitigacao: string;
    inicioPrevisto: string | null;
    fimPrevisto: string | null;
    deadline: string | null;
    pontoNaoRetorno: string | null;
    precisaBackup: boolean;
    backupResponsavel: string;
    backupEm: string | null;
    criterioRollback: string;
    tempoRollbackMinutos: number | null;
    responsavelTecnico: UsuarioResumo | null;
    aprovador: UsuarioResumo | null;
    aprovadoEm: string | null;
    parecerAprovacao: string | null;
    aprovacaoPendente: boolean;
    inicioReal: string | null;
    fimReal: string | null;
    resultado: ResultadoGmud | null;
    observacoesEncerramento: string;
    concluidaEm: string | null;
    ocorrenciasAte: string | null;
    gmudOrigem: GmudReferencia | null;
    correcoes: GmudReferencia[];
    criadoEm: string;
    atualizadoEm: string;
    setores: GmudSetor[];
    passosExecucao: GmudPasso[];
    passosRollback: GmudPasso[];
    comunicacoes: GmudComunicacao[];
    historico: GmudHistorico[];
    ocorrencias: GmudOcorrencia[];
    regrasEnvio: GmudRegra[];
    regrasValidacao: GmudRegra[];
    regrasEncerramento: GmudRegra[];
    regrasConclusao: GmudRegra[];
    acoes: GmudAcoes;
}

export interface DadosSetorImpactado {
    departamentoId: string;
    tipoImpacto: TipoImpacto;
    descricao: string;
}

export interface DadosPasso {
    descricao: string;
    responsavel: string;
}

export interface DadosComunicacao {
    parte: string;
    contato: string;
    canal: CanalComunicacao | null;
    momento: MomentoComunicacao | null;
}

/** Corpo de create_gmud e update_gmud. */
export interface GmudFormulario {
    titulo: string;
    tipo: TipoGmud;
    prioridade: PrioridadeGmud;
    oQueSeraFeito: string;
    justificativa: string;
    riscoNaoImplementacao: string;
    protocolosIxc: string[];
    ambientesAfetados: string[];
    haveraIndisponibilidade: boolean;
    duracaoIndisponibilidadeMinutos: number | null;
    impactaClientes: boolean;
    quantidadeClientes: number | null;
    risco: NivelRisco;
    mitigacao: string;
    inicioPrevisto: string | null;
    fimPrevisto: string | null;
    deadline: string | null;
    pontoNaoRetorno: string | null;
    precisaBackup: boolean;
    backupResponsavel: string;
    backupEm: string | null;
    criterioRollback: string;
    tempoRollbackMinutos: number | null;
    responsavelTecnicoId: string | null;
    setores: DadosSetorImpactado[];
    passosExecucao: DadosPasso[];
    passosRollback: DadosPasso[];
    comunicacoes: DadosComunicacao[];
}
