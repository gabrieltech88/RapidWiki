using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Rótulos em português usados nas mensagens do domínio.
/// </summary>
public static class GmudTextos
{
    public static string Status(StatusGmud status) => status switch
    {
        StatusGmud.Rascunho => "Rascunho",
        StatusGmud.AguardandoAprovacao => "Aguardando aprovação",
        StatusGmud.Aprovada => "Aprovada",
        StatusGmud.EmExecucao => "Em execução",
        StatusGmud.Concluida => "Concluída",
        StatusGmud.Reprovada => "Reprovada",
        StatusGmud.Cancelada => "Cancelada",
        _ => status.ToString()
    };
}
