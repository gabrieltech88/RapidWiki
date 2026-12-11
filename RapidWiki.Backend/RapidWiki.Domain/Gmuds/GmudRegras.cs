using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Regras da GMUD, uma função por regra. Os códigos E (envio), V (validação), A (aprovação da emergencial),
/// F (encerramento da execução) e C (conclusão) aparecem no painel de regras e no guia docs/gmud.md.
/// </summary>
public static class GmudRegras
{
    public static IReadOnlyList<RegraResultado> Envio(Gmud gmud) =>
    [
        E01CamposObrigatorios(gmud),
        E02Validadores(gmud),
        E03IndisponibilidadeEClientes(gmud),
        E04Janela(gmud),
        E05Backup(gmud),
        E06PassosDeExecucao(gmud),
        E07ResponsavelTecnico(gmud),
        E08Comunicacoes(gmud)
    ];

    public static IReadOnlyList<RegraResultado> Encerramento(Gmud gmud) =>
    [
        F01DadosDoEncerramento(gmud),
        F02StatusDosPassos(gmud),
        F03ComunicacoesEnviadas(gmud)
    ];

    public static IReadOnlyList<RegraResultado> Validacao(Gmud gmud) =>
    [
        V01ValidadoresDeAcordo(gmud)
    ];

    public static IReadOnlyList<RegraResultado> Conclusao(Gmud gmud) =>
    [
        C01ValidadoresAvaliaram(gmud),
        C02AprovacaoEmergencial(gmud)
    ];

    public static RegraResultado E01CamposObrigatorios(Gmud gmud)
    {
        const string descricao = "Campos obrigatórios preenchidos";
        var faltando = new List<string>();

        if (Vazio(gmud.Titulo)) faltando.Add("título");
        if (Vazio(gmud.OQueSeraFeito)) faltando.Add("o que será feito");
        if (Vazio(gmud.Justificativa)) faltando.Add("justificativa");
        if (Vazio(gmud.RiscoExecucao)) faltando.Add("risco da execução");
        if (Vazio(gmud.RiscoNaoImplementacao)) faltando.Add("risco da não implementação");
        if (gmud.AmbientesAfetados.Count == 0) faltando.Add("ambiente afetado");

        return faltando.Count == 0
            ? Ok("E01", EtapaRegra.Envio, descricao)
            : Erro("E01", EtapaRegra.Envio, descricao, $"Preencha: {string.Join(", ", faltando)}.");
    }

    public static RegraResultado E02Validadores(Gmud gmud)
    {
        const string descricao = "Pelo menos um validador, que não seja o solicitante, o responsável técnico nem um executor";

        if (gmud.Validadores.Count == 0)
        {
            return Erro("E02", EtapaRegra.Envio, descricao, "Aponte pelo menos um validador.");
        }

        var problemas = new List<string>();

        if (gmud.Validadores.Any(v => v.UsuarioId == gmud.SolicitanteId))
        {
            problemas.Add("o solicitante não valida a própria GMUD");
        }

        if (gmud.Validadores.Any(v => v.UsuarioId == gmud.ResponsavelTecnicoId))
        {
            problemas.Add("o responsável técnico não valida a GMUD que executa");
        }

        if (gmud.Validadores.Any(v => gmud.Executores.Any(e => e.UsuarioId == v.UsuarioId)))
        {
            problemas.Add("um executor não valida a GMUD que executa");
        }

        return problemas.Count == 0
            ? Ok("E02", EtapaRegra.Envio, descricao)
            : Erro("E02", EtapaRegra.Envio, descricao, Frase(problemas));
    }

    public static RegraResultado E03IndisponibilidadeEClientes(Gmud gmud)
    {
        const string descricao = "Indisponibilidade com duração em blocos de 30 minutos e possível impacto em clientes com quantidade";

        if (!gmud.HaveraIndisponibilidade && !gmud.ImpactaClientes)
        {
            return NaoAplicavel("E03", EtapaRegra.Envio, descricao);
        }

        var problemas = new List<string>();

        if (gmud.HaveraIndisponibilidade && gmud.DuracaoIndisponibilidadeMinutos is not > 0)
        {
            problemas.Add("informe a duração estimada da indisponibilidade");
        }
        else if (gmud.HaveraIndisponibilidade && gmud.DuracaoIndisponibilidadeMinutos % Gmud.BlocoIndisponibilidadeMinutos != 0)
        {
            problemas.Add("informe a duração da indisponibilidade em blocos de 30 minutos");
        }

        if (gmud.ImpactaClientes && gmud.QuantidadeClientes is not > 0)
        {
            problemas.Add("informe a quantidade estimada de clientes impactados");
        }

        return problemas.Count == 0
            ? Ok("E03", EtapaRegra.Envio, descricao)
            : Erro("E03", EtapaRegra.Envio, descricao, Frase(problemas));
    }

    public static RegraResultado E04Janela(Gmud gmud)
    {
        const string descricao = "Início < fim ≤ deadline; data alternativa depois do início";

        if (gmud.InicioPrevisto is null || gmud.FimPrevisto is null || gmud.Deadline is null)
        {
            return Erro("E04", EtapaRegra.Envio, descricao, "Preencha início previsto, fim previsto e deadline da janela.");
        }

        if (gmud.InicioPrevisto >= gmud.FimPrevisto)
        {
            return Erro("E04", EtapaRegra.Envio, descricao, "O fim previsto precisa ser depois do início.");
        }

        if (gmud.FimPrevisto > gmud.Deadline)
        {
            return Erro("E04", EtapaRegra.Envio, descricao, "O deadline não pode ser antes do fim previsto.");
        }

        if (gmud.DataAlternativa is not null && gmud.DataAlternativa <= gmud.InicioPrevisto)
        {
            return Erro("E04", EtapaRegra.Envio, descricao, "A data alternativa precisa ser depois do início previsto.");
        }

        return Ok("E04", EtapaRegra.Envio, descricao);
    }

    public static RegraResultado E05Backup(Gmud gmud)
    {
        const string descricao = "Backup de dados com responsável e feito antes do início";

        if (!gmud.PrecisaBackup)
        {
            return NaoAplicavel("E05", EtapaRegra.Envio, descricao);
        }

        if (Vazio(gmud.BackupResponsavel) || gmud.BackupEm is null)
        {
            return Erro("E05", EtapaRegra.Envio, descricao, "Informe o responsável e a data/hora do backup.");
        }

        if (gmud.InicioPrevisto is not null && gmud.BackupEm >= gmud.InicioPrevisto)
        {
            return Erro("E05", EtapaRegra.Envio, descricao, "O backup precisa ser feito antes do início da janela.");
        }

        return Ok("E05", EtapaRegra.Envio, descricao);
    }

    public static RegraResultado E06PassosDeExecucao(Gmud gmud)
    {
        const string descricao = "Pelo menos um passo de execução, com descrição e responsável";
        var passos = gmud.PassosExecucao.ToList();

        if (passos.Count == 0)
        {
            return Erro("E06", EtapaRegra.Envio, descricao, "Inclua pelo menos um passo no plano de execução.");
        }

        if (passos.Any(PassoIncompleto))
        {
            return Erro("E06", EtapaRegra.Envio, descricao, "Todo passo de execução precisa de descrição e responsável.");
        }

        return Ok("E06", EtapaRegra.Envio, descricao);
    }

    public static RegraResultado E07ResponsavelTecnico(Gmud gmud)
    {
        const string descricao = "Responsável técnico definido";

        return gmud.ResponsavelTecnicoId is null
            ? Erro("E07", EtapaRegra.Envio, descricao, "Defina o responsável técnico.")
            : Ok("E07", EtapaRegra.Envio, descricao);
    }

    public static RegraResultado E08Comunicacoes(Gmud gmud)
    {
        const string descricao = "Partes a comunicar com canal e momento";

        if (gmud.Comunicacoes.Any(c => Vazio(c.Parte) || c.Canal is null || c.Momento is null))
        {
            return Erro("E08", EtapaRegra.Envio, descricao, "Toda comunicação precisa de parte, canal e momento.");
        }

        if (gmud.ImpactaClientes && gmud.Comunicacoes.Count == 0)
        {
            return Erro("E08", EtapaRegra.Envio, descricao, "A GMUD pode impactar clientes: registre pelo menos uma comunicação.");
        }

        return gmud.Comunicacoes.Count == 0
            ? NaoAplicavel("E08", EtapaRegra.Envio, descricao)
            : Ok("E08", EtapaRegra.Envio, descricao);
    }

    public static RegraResultado V01ValidadoresDeAcordo(Gmud gmud)
    {
        const string descricao = "Todos os validadores De acordo";
        var pendentes = gmud.Validadores.Where(v => v.StatusValidacao != StatusValidacao.DeAcordo).ToList();
        var total = gmud.Validadores.Count;

        return pendentes.Count == 0
            ? Ok("V01", EtapaRegra.Validacao, descricao)
            : Erro("V01", EtapaRegra.Validacao, descricao,
                $"{total - pendentes.Count} de {total} validadores De acordo. Aguardando: {Nomes(pendentes)}.");
    }

    public static RegraResultado A01AprovadorDiferenteDoSolicitante(Gmud gmud, Guid aprovadorId)
    {
        const string descricao = "Solicitante não aprova a própria GMUD emergencial";

        return aprovadorId == gmud.SolicitanteId
            ? Erro("A01", EtapaRegra.Aprovacao, descricao, "O solicitante não pode aprovar a própria GMUD.")
            : Ok("A01", EtapaRegra.Aprovacao, descricao);
    }

    public static RegraResultado F01DadosDoEncerramento(Gmud gmud)
    {
        const string descricao = "Fim real e resultado; observações se o resultado não for Sucesso";

        if (gmud.FimReal is null || gmud.Resultado is null)
        {
            return Erro("F01", EtapaRegra.Encerramento, descricao, "Informe o fim real e o resultado.");
        }

        if (gmud.InicioReal is not null && gmud.FimReal < gmud.InicioReal)
        {
            return Erro("F01", EtapaRegra.Encerramento, descricao, "O fim real não pode ser antes do início real.");
        }

        if (gmud.Resultado != ResultadoGmud.Sucesso && Vazio(gmud.ObservacoesEncerramento))
        {
            return Erro("F01", EtapaRegra.Encerramento, descricao,
                "Registre as observações e lições aprendidas quando o resultado não for Sucesso.");
        }

        return Ok("F01", EtapaRegra.Encerramento, descricao);
    }

    public static RegraResultado F02StatusDosPassos(Gmud gmud)
    {
        const string descricao = "Todo passo de execução com status";

        if (gmud.PassosExecucao.Any(p => p.Status == StatusPassoGmud.Pendente))
        {
            return Erro("F02", EtapaRegra.Encerramento, descricao, "Registre o status de todos os passos de execução.");
        }

        return Ok("F02", EtapaRegra.Encerramento, descricao);
    }

    public static RegraResultado F03ComunicacoesEnviadas(Gmud gmud)
    {
        const string descricao = "Comunicações previstas marcadas como enviadas";

        var previstas = gmud.Comunicacoes
            .Where(c => c.Momento != MomentoComunicacao.Rollback || gmud.Resultado == ResultadoGmud.Revertida)
            .ToList();

        if (previstas.Count == 0)
        {
            return NaoAplicavel("F03", EtapaRegra.Encerramento, descricao);
        }

        return previstas.Any(c => !c.Enviada)
            ? Alerta("F03", EtapaRegra.Encerramento, descricao, "Há comunicações previstas ainda não marcadas como enviadas.")
            : Ok("F03", EtapaRegra.Encerramento, descricao);
    }

    public static RegraResultado C01ValidadoresAvaliaram(Gmud gmud)
    {
        const string descricao = "Todos os validadores comentaram a execução";
        var pendentes = gmud.Validadores.Where(v => v.StatusAvaliacao == StatusAvaliacao.Pendente).ToList();
        var total = gmud.Validadores.Count;

        return pendentes.Count == 0
            ? Ok("C01", EtapaRegra.Conclusao, descricao)
            : Erro("C01", EtapaRegra.Conclusao, descricao,
                $"{total - pendentes.Count} de {total} validadores comentaram a execução. Aguardando: {Nomes(pendentes)}.");
    }

    public static RegraResultado C02AprovacaoEmergencial(Gmud gmud)
    {
        const string descricao = "GMUD emergencial aprovada por um gerente";

        if (gmud.Tipo != TipoGmud.Emergencial)
        {
            return NaoAplicavel("C02", EtapaRegra.Conclusao, descricao);
        }

        return gmud.AprovadorId is null
            ? Erro("C02", EtapaRegra.Conclusao, descricao, "Aguardando a aprovação posterior de um gerente.")
            : Ok("C02", EtapaRegra.Conclusao, descricao);
    }

    private static bool PassoIncompleto(GmudPasso passo) => Vazio(passo.Descricao) || Vazio(passo.Responsavel);

    /// <summary>
    /// Nomes dos validadores, quando carregados com a GMUD; senão, a quantidade.
    /// </summary>
    private static string Nomes(IReadOnlyList<GmudValidador> validadores) =>
        validadores.All(v => v.Usuario is not null)
            ? string.Join(", ", validadores.Select(v => v.Usuario.Nome).Order())
            : $"{validadores.Count} validador(es)";

    private static bool Vazio(string? texto) => string.IsNullOrWhiteSpace(texto);

    private static string Frase(IReadOnlyList<string> partes)
    {
        var texto = string.Join("; ", partes);
        return char.ToUpperInvariant(texto[0]) + texto[1..] + ".";
    }

    private static RegraResultado Ok(string codigo, EtapaRegra etapa, string descricao) =>
        new(codigo, etapa, descricao, SituacaoRegra.Ok);

    private static RegraResultado Erro(string codigo, EtapaRegra etapa, string descricao, string mensagem) =>
        new(codigo, etapa, descricao, SituacaoRegra.Erro, mensagem);

    private static RegraResultado Alerta(string codigo, EtapaRegra etapa, string descricao, string mensagem) =>
        new(codigo, etapa, descricao, SituacaoRegra.Alerta, mensagem);

    private static RegraResultado NaoAplicavel(string codigo, EtapaRegra etapa, string descricao) =>
        new(codigo, etapa, descricao, SituacaoRegra.NaoAplicavel);
}
