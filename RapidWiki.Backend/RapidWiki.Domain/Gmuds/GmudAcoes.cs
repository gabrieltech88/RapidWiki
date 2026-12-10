using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Ações que um usuário pode executar na GMUD no status atual. Serve para a interface mostrar só os botões
/// válidos; as transições em <see cref="Gmud"/> continuam conferindo tudo de novo.
/// </summary>
/// <param name="PerfilGestor">Usuário com perfil Editor ou Admin.</param>
public sealed record GmudAcoes(
    bool PodeEditar,
    bool PodeExcluir,
    bool PodeEnviar,
    bool PodeAprovar,
    bool PodeDevolverOuReprovar,
    bool PodeCancelar,
    bool PodeIniciarExecucao,
    bool PodeRegistrarPassos,
    bool PodeRegistrarComunicacoes,
    IReadOnlyList<Guid> SetoresParaValidar,
    bool PodeConcluir,
    bool PodeRegistrarOcorrencia,
    bool PodeCriarCorrecao)
{
    public static GmudAcoes Para(Gmud gmud, Guid usuarioId, bool perfilGestor)
    {
        var solicitante = usuarioId == gmud.SolicitanteId;
        var operaExecucao = gmud.PodeOperarExecucao(usuarioId);
        var emExecucao = gmud.Status == StatusGmud.EmExecucao;

        return new GmudAcoes(
            PodeEditar: perfilGestor && gmud.PodeSerEditadaPor(usuarioId),
            PodeExcluir: perfilGestor && gmud.PodeSerExcluidaPor(usuarioId),
            PodeEnviar: perfilGestor && solicitante && gmud.Status == StatusGmud.Rascunho && gmud.Tipo == TipoGmud.Normal,
            PodeAprovar: perfilGestor && !solicitante && (gmud.Status == StatusGmud.AguardandoAprovacao || gmud.AprovacaoPendente),
            PodeDevolverOuReprovar: perfilGestor && !solicitante && gmud.Status == StatusGmud.AguardandoAprovacao,
            PodeCancelar: perfilGestor && solicitante
                && gmud.Status is StatusGmud.Rascunho or StatusGmud.AguardandoAprovacao or StatusGmud.Aprovada,
            PodeIniciarExecucao: operaExecucao
                && (gmud.Tipo == TipoGmud.Normal ? gmud.Status == StatusGmud.Aprovada : gmud.Status == StatusGmud.Rascunho),
            PodeRegistrarPassos: operaExecucao && emExecucao,
            PodeRegistrarComunicacoes: (operaExecucao || solicitante)
                && gmud.Status is StatusGmud.Aprovada or StatusGmud.EmExecucao,
            SetoresParaValidar: gmud.AceitaValidacao
                ? gmud.Setores.Where(s => s.ValidadorId == usuarioId).Select(s => s.Id).ToList()
                : [],
            PodeConcluir: operaExecucao && emExecucao,
            PodeRegistrarOcorrencia: gmud.AceitaOcorrencias(DateTime.UtcNow),
            PodeCriarCorrecao: perfilGestor && gmud.Status == StatusGmud.Concluida);
    }
}
