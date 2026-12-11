using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Ações que um usuário pode executar na GMUD no status atual. Serve para a interface mostrar só os botões
/// válidos; as transições em <see cref="Gmud"/> continuam conferindo tudo de novo.
/// </summary>
/// <param name="PodeValidar">O usuário é validador e pode registrar De acordo ou Não de acordo agora.</param>
/// <param name="PodeAvaliar">O usuário é validador e pode comentar a execução agora.</param>
public sealed record GmudAcoes(
    bool PodeEditar,
    bool PodeExcluir,
    bool PodeEnviar,
    bool PodeCancelar,
    bool PodeValidar,
    bool PodeAprovarEmergencial,
    bool PodeIniciarExecucao,
    bool PodeRegistrarPassos,
    bool PodeRegistrarComunicacoes,
    bool PodeEncerrarExecucao,
    bool PodeAvaliar,
    bool PodeRegistrarOcorrencia,
    bool PodeCriarCorrecao)
{
    public static GmudAcoes Para(Gmud gmud, AtorGmud ator)
    {
        var gestor = ator.PerfilGestor;
        var solicitante = ator.Id == gmud.SolicitanteId;
        var operaExecucao = gmud.PodeOperarExecucao(ator);
        var emExecucao = gmud.Status == StatusGmud.EmExecucao;

        return new GmudAcoes(
            PodeEditar: gestor && gmud.PodeSerEditadaPor(ator.Id),
            PodeExcluir: gestor && gmud.PodeSerExcluidaPor(ator.Id),
            PodeEnviar: gestor && solicitante && gmud.Status == StatusGmud.Rascunho && gmud.Tipo == TipoGmud.Normal,
            PodeCancelar: gestor && solicitante
                && gmud.Status is StatusGmud.Rascunho or StatusGmud.EmValidacao or StatusGmud.Aprovada,
            PodeValidar: gmud.Status == StatusGmud.EmValidacao && gmud.PodeValidar(ator),
            PodeAprovarEmergencial: gmud.PodeAprovarEmergencial(ator),
            PodeIniciarExecucao: operaExecucao
                && (gmud.Tipo == TipoGmud.Normal ? gmud.Status == StatusGmud.Aprovada : gmud.Status == StatusGmud.Rascunho),
            PodeRegistrarPassos: operaExecucao && emExecucao,
            PodeRegistrarComunicacoes: (operaExecucao || solicitante)
                && gmud.Status is StatusGmud.Aprovada or StatusGmud.EmExecucao or StatusGmud.ValidacaoExecucao,
            PodeEncerrarExecucao: operaExecucao && emExecucao,
            PodeAvaliar: gmud.Status == StatusGmud.ValidacaoExecucao && gmud.PodeValidar(ator),
            PodeRegistrarOcorrencia: gmud.AceitaOcorrencias(DateTime.UtcNow),
            PodeCriarCorrecao: gestor && gmud.Status == StatusGmud.Concluida);
    }
}
