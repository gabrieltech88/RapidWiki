namespace RapidWiki.Domain.Enums;

/// <summary>
/// Rascunho → Em validação (setores dão De acordo) → Aprovada → Em execução → Validação da execução
/// (setores comentam a execução) → Concluída. A emergencial vai do rascunho direto para a execução.
/// </summary>
public enum StatusGmud
{
    Rascunho,
    EmValidacao,
    Aprovada,
    EmExecucao,
    ValidacaoExecucao,
    Concluida,
    Cancelada
}

public enum PrioridadeGmud
{
    Baixa,
    Media,
    Alta,
    Critica
}

public enum TipoGmud
{
    Normal,
    Emergencial
}

public enum NivelRisco
{
    Baixo,
    Medio,
    Alto
}

public enum TipoImpacto
{
    Indisponivel,
    Degradado,
    SemImpacto
}

public enum TipoPassoGmud
{
    Execucao,
    Rollback
}

public enum StatusPassoGmud
{
    Pendente,
    Feito,
    Pulado,
    Falhou
}

/// <summary>
/// Posição do setor sobre o plano, registrada antes da execução.
/// </summary>
public enum StatusValidacao
{
    Pendente,
    DeAcordo,
    NaoDeAcordo
}

/// <summary>
/// Comentário do setor sobre a execução, registrado depois que ela é encerrada.
/// </summary>
public enum StatusAvaliacao
{
    Pendente,
    SemRessalvas,
    ComRessalvas
}

public enum TipoOcorrencia
{
    Problema,
    ImpactoAcimaDoPrevisto,
    Outro
}

public enum CanalComunicacao
{
    Email,
    Telefone,
    WhatsApp,
    Chamado
}

public enum MomentoComunicacao
{
    Antes,
    Inicio,
    Fim,
    Rollback
}

public enum ResultadoGmud
{
    Sucesso,
    SucessoComRessalvas,
    Revertida
}

/// <summary>
/// Papel de quem executou a ação registrada no histórico.
/// </summary>
public enum PapelGmud
{
    Solicitante,
    Gerente,
    ResponsavelTecnico,
    Validador
}

public enum AcaoGmud
{
    Criada,
    Editada,
    Enviada,
    ValidacaoRegistrada,
    Aprovada,
    Devolvida,
    Cancelada,
    AlteradaAposAprovacao,
    ExecucaoIniciada,
    ExecucaoEncerrada,
    AvaliacaoRegistrada,
    Concluida
}
