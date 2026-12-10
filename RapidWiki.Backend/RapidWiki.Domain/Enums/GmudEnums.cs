namespace RapidWiki.Domain.Enums;

public enum StatusGmud
{
    Rascunho,
    AguardandoAprovacao,
    Aprovada,
    EmExecucao,
    Concluida,
    Reprovada,
    Cancelada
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
/// Posição do validador do setor sobre o plano, registrada antes da aprovação do gestor.
/// </summary>
public enum StatusValidacao
{
    Pendente,
    DeAcordo,
    NaoDeAcordo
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
    Aprovador,
    ResponsavelTecnico,
    Validador
}

public enum AcaoGmud
{
    Criada,
    Editada,
    Enviada,
    Aprovada,
    Devolvida,
    Reprovada,
    Cancelada,
    AlteradaAposAprovacao,
    ExecucaoIniciada,
    Concluida,
    ValidacaoRegistrada
}
