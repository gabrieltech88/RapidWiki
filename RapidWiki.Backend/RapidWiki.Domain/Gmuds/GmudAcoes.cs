using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Ações que um usuário pode executar na GMUD no status atual. Serve para a interface mostrar só os botões
/// válidos; as transições em <see cref="Gmud"/> continuam conferindo tudo de novo.
/// </summary>
/// <param name="SetoresParaValidar">Setores em que o usuário pode registrar De acordo ou Não de acordo agora.</param>
/// <param name="SetoresParaAvaliar">Setores em que o usuário pode comentar a execução agora.</param>
public sealed record GmudAcoes(
    bool PodeEditar,
    bool PodeExcluir,
    bool PodeEnviar,
    bool PodeCancelar,
    IReadOnlyList<Guid> SetoresParaValidar,
    bool PodeAprovarEmergencial,
    bool PodeIniciarExecucao,
    bool PodeRegistrarPassos,
    bool PodeRegistrarComunicacoes,
    bool PodeEncerrarExecucao,
    IReadOnlyList<Guid> SetoresParaAvaliar,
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
            SetoresParaValidar: SetoresDoAtor(gmud, ator, StatusGmud.EmValidacao),
            PodeAprovarEmergencial: gmud.PodeAprovarEmergencial(ator),
            PodeIniciarExecucao: operaExecucao
                && (gmud.Tipo == TipoGmud.Normal ? gmud.Status == StatusGmud.Aprovada : gmud.Status == StatusGmud.Rascunho),
            PodeRegistrarPassos: operaExecucao && emExecucao,
            PodeRegistrarComunicacoes: (operaExecucao || solicitante)
                && gmud.Status is StatusGmud.Aprovada or StatusGmud.EmExecucao or StatusGmud.ValidacaoExecucao,
            PodeEncerrarExecucao: operaExecucao && emExecucao,
            SetoresParaAvaliar: SetoresDoAtor(gmud, ator, StatusGmud.ValidacaoExecucao),
            PodeRegistrarOcorrencia: gmud.AceitaOcorrencias(DateTime.UtcNow),
            PodeCriarCorrecao: gestor && gmud.Status == StatusGmud.Concluida);
    }

    private static IReadOnlyList<Guid> SetoresDoAtor(Gmud gmud, AtorGmud ator, StatusGmud status) =>
        gmud.Status == status
            ? gmud.Setores.Where(s => gmud.PodeValidarSetor(ator, s)).Select(s => s.Id).ToList()
            : [];
}
