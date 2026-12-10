using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Domain.Entities;

/// <summary>
/// Requisição de mudança (GMUD). Os métodos públicos desta classe são o único ponto de mudança de status:
/// cada transição confere o status atual, quem está agindo e as regras de <see cref="GmudRegras"/>.
/// </summary>
public class Gmud
{
    public const int TituloTamanhoMaximo = 120;
    public const int TextoCurtoTamanhoMaximo = 200;

    /// <summary>
    /// Dias corridos após a conclusão em que ainda é possível registrar ocorrências.
    /// Depois disso a GMUD está encerrada definitivamente.
    /// </summary>
    public const int PrazoOcorrenciasDias = 10;

    public Guid Id { get; private set; }
    public string? Codigo { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public TipoGmud Tipo { get; private set; }
    public StatusGmud Status { get; private set; }

    public Guid SolicitanteId { get; private set; }
    public Usuario Solicitante { get; private set; } = null!;

    public string OQueSeraFeito { get; private set; } = string.Empty;
    public string Justificativa { get; private set; } = string.Empty;
    public string EquipamentosAfetados { get; private set; } = string.Empty;

    public bool HaveraIndisponibilidade { get; private set; }
    public int? DuracaoIndisponibilidadeMinutos { get; private set; }
    public bool ImpactaClientes { get; private set; }
    public int? QuantidadeClientes { get; private set; }

    public NivelRisco Risco { get; private set; }
    public string Mitigacao { get; private set; } = string.Empty;

    public DateTime? InicioPrevisto { get; private set; }
    public DateTime? FimPrevisto { get; private set; }
    public DateTime? Deadline { get; private set; }
    public DateTime? PontoNaoRetorno { get; private set; }

    public bool PrecisaBackup { get; private set; }
    public string BackupResponsavel { get; private set; } = string.Empty;
    public DateTime? BackupEm { get; private set; }

    public string CriterioRollback { get; private set; } = string.Empty;
    public int? TempoRollbackMinutos { get; private set; }

    public Guid? ResponsavelTecnicoId { get; private set; }
    public Usuario? ResponsavelTecnico { get; private set; }

    public Guid? AprovadorId { get; private set; }
    public Usuario? Aprovador { get; private set; }
    public DateTime? AprovadoEm { get; private set; }
    public string? ParecerAprovacao { get; private set; }

    public DateTime? InicioReal { get; private set; }
    public DateTime? FimReal { get; private set; }
    public ResultadoGmud? Resultado { get; private set; }
    public string ObservacoesEncerramento { get; private set; } = string.Empty;
    public DateTime? ConcluidaEm { get; private set; }

    /// <summary>
    /// GMUD concluída que esta GMUD corrige.
    /// </summary>
    public Guid? GmudOrigemId { get; private set; }
    public Gmud? GmudOrigem { get; private set; }

    public DateTime CriadoEm { get; private set; }
    public DateTime AtualizadoEm { get; private set; }

    public ICollection<GmudSetorImpactado> Setores { get; private set; } = [];
    public ICollection<GmudPasso> Passos { get; private set; } = [];
    public ICollection<GmudComunicacao> Comunicacoes { get; private set; } = [];
    public ICollection<GmudHistorico> Historico { get; private set; } = [];
    public ICollection<GmudOcorrencia> Ocorrencias { get; private set; } = [];
    public ICollection<Gmud> Correcoes { get; private set; } = [];

    public IEnumerable<GmudPasso> PassosExecucao =>
        Passos.Where(p => p.Tipo == TipoPassoGmud.Execucao).OrderBy(p => p.Ordem);

    public IEnumerable<GmudPasso> PassosRollback =>
        Passos.Where(p => p.Tipo == TipoPassoGmud.Rollback).OrderBy(p => p.Ordem);

    /// <summary>
    /// GMUD emergencial executada sem o registro da aprovação posterior.
    /// </summary>
    public bool AprovacaoPendente =>
        Tipo == TipoGmud.Emergencial
        && AprovadorId is null
        && Status is StatusGmud.EmExecucao or StatusGmud.Concluida;

    public DateTime? OcorrenciasAte => ConcluidaEm?.AddDays(PrazoOcorrenciasDias);

    public bool AceitaOcorrencias(DateTime agora) =>
        Status == StatusGmud.Concluida && agora <= OcorrenciasAte;

    /// <summary>
    /// Os validadores registram De acordo ou Não de acordo enquanto a GMUD aguarda aprovação
    /// ou, na emergencial, até a aprovação posterior.
    /// </summary>
    public bool AceitaValidacao => Status == StatusGmud.AguardandoAprovacao || AprovacaoPendente;

    private Gmud()
    {
    }

    /// <param name="gmudOrigem">GMUD concluída que esta corrige, quando for uma GMUD de correção.</param>
    public Gmud(Guid solicitanteId, DadosGmud dados, Gmud? gmudOrigem = null)
    {
        if (gmudOrigem is not null && gmudOrigem.Status != StatusGmud.Concluida)
        {
            throw new GmudOperacaoInvalidaException("Só é possível criar uma GMUD de correção a partir de uma GMUD concluída.");
        }

        Id = Guid.NewGuid();
        SolicitanteId = solicitanteId;
        Status = StatusGmud.Rascunho;
        CriadoEm = DateTime.UtcNow;
        GmudOrigemId = gmudOrigem?.Id;

        AplicarDados(dados);
        RegistrarHistorico(solicitanteId, PapelGmud.Solicitante, AcaoGmud.Criada, null,
            gmudOrigem is null ? null : $"GMUD de correção de {gmudOrigem.Codigo}.");
    }

    public bool PodeSerEditadaPor(Guid usuarioId) =>
        usuarioId == SolicitanteId && Status is StatusGmud.Rascunho or StatusGmud.Aprovada;

    /// <summary>
    /// Responsável técnico ou validador da GMUD. O responsável técnico costuma estar em campo, então os validadores
    /// também operam a execução no sistema: iniciar, registrar passos e concluir. O histórico guarda o papel de quem agiu.
    /// </summary>
    public bool PodeOperarExecucao(Guid usuarioId) =>
        usuarioId == ResponsavelTecnicoId || Setores.Any(s => s.ValidadorId == usuarioId);

    public bool PodeSerExcluidaPor(Guid usuarioId) =>
        usuarioId == SolicitanteId && Status == StatusGmud.Rascunho && Codigo is null;

    /// <summary>
    /// Atualiza os dados. Em uma GMUD aprovada, a alteração exige as regras de envio e devolve a GMUD para aprovação.
    /// </summary>
    public void Atualizar(Guid usuarioId, DadosGmud dados)
    {
        ExigirUsuario(usuarioId == SolicitanteId, "Somente o solicitante pode editar a GMUD.");
        ExigirStatus("editar", StatusGmud.Rascunho, StatusGmud.Aprovada);

        if (Status == StatusGmud.Rascunho)
        {
            AplicarDados(dados);
            RegistrarHistorico(usuarioId, PapelGmud.Solicitante, AcaoGmud.Editada, Status, null);
            return;
        }

        if (dados.Tipo != Tipo)
        {
            throw new GmudOperacaoInvalidaException("O tipo de uma GMUD aprovada não pode ser alterado.");
        }

        AplicarDados(dados);
        ExigirRegras(GmudRegras.Envio(this));

        LimparAprovacao();
        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.AguardandoAprovacao, AcaoGmud.AlteradaAposAprovacao,
            "Alterada após a aprovação; aguardando nova aprovação.");
    }

    /// <summary>
    /// Envia uma GMUD normal para aprovação. O código só é atribuído no primeiro envio.
    /// </summary>
    public void Enviar(Guid usuarioId, string proximoCodigo)
    {
        ExigirUsuario(usuarioId == SolicitanteId, "Somente o solicitante pode enviar a GMUD.");
        ExigirStatus("enviar para aprovação", StatusGmud.Rascunho);

        if (Tipo != TipoGmud.Normal)
        {
            throw new GmudOperacaoInvalidaException(
                "A GMUD emergencial não passa por aprovação prévia: o responsável técnico inicia a execução.");
        }

        ExigirRegras(GmudRegras.Envio(this));
        AtribuirCodigo(proximoCodigo);
        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.AguardandoAprovacao, AcaoGmud.Enviada, null);
    }

    /// <summary>
    /// Aprova a GMUD normal em análise ou registra a aprovação posterior de uma emergencial.
    /// Exige que todos os validadores estejam De acordo. O perfil do aprovador (Editor ou Admin) é conferido pela API.
    /// </summary>
    public void Aprovar(Guid aprovadorId, string? parecer)
    {
        if (Status != StatusGmud.AguardandoAprovacao && !AprovacaoPendente)
        {
            throw new GmudOperacaoInvalidaException(StatusInvalidoMensagem("aprovar"));
        }

        ExigirRegras(
        [
            GmudRegras.A01AprovadorDiferenteDoSolicitante(this, aprovadorId),
            GmudRegras.A03ValidadoresDeAcordo(this)
        ]);

        var comentario = Normalizar(parecer);

        AprovadorId = aprovadorId;
        AprovadoEm = DateTime.UtcNow;
        ParecerAprovacao = comentario.Length == 0 ? null : comentario;

        if (Status == StatusGmud.AguardandoAprovacao)
        {
            MudarStatus(aprovadorId, PapelGmud.Aprovador, StatusGmud.Aprovada, AcaoGmud.Aprovada, ParecerAprovacao);
            return;
        }

        RegistrarHistorico(aprovadorId, PapelGmud.Aprovador, AcaoGmud.Aprovada, Status, ParecerAprovacao ?? "Aprovação posterior da GMUD emergencial.");
    }

    public void Devolver(Guid aprovadorId, string? parecer)
    {
        ExigirStatus("devolver para ajuste", StatusGmud.AguardandoAprovacao);
        ExigirRegras(
        [
            GmudRegras.A01AprovadorDiferenteDoSolicitante(this, aprovadorId),
            GmudRegras.A02ParecerObrigatorio(parecer)
        ]);

        // O plano será ajustado: os validadores precisam concordar de novo.
        foreach (var setor in Setores)
        {
            setor.LimparValidacao();
        }

        MudarStatus(aprovadorId, PapelGmud.Aprovador, StatusGmud.Rascunho, AcaoGmud.Devolvida, Normalizar(parecer));
    }

    public void Reprovar(Guid aprovadorId, string? parecer)
    {
        ExigirStatus("reprovar", StatusGmud.AguardandoAprovacao);
        ExigirRegras(
        [
            GmudRegras.A01AprovadorDiferenteDoSolicitante(this, aprovadorId),
            GmudRegras.A02ParecerObrigatorio(parecer)
        ]);

        MudarStatus(aprovadorId, PapelGmud.Aprovador, StatusGmud.Reprovada, AcaoGmud.Reprovada, Normalizar(parecer));
    }

    public void Cancelar(Guid usuarioId, string? motivo)
    {
        ExigirUsuario(usuarioId == SolicitanteId, "Somente o solicitante pode cancelar a GMUD.");
        ExigirStatus("cancelar", StatusGmud.Rascunho, StatusGmud.AguardandoAprovacao, StatusGmud.Aprovada);

        var texto = Normalizar(motivo);

        if (texto.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Informe o motivo do cancelamento.");
        }

        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.Cancelada, AcaoGmud.Cancelada, texto);
    }

    /// <summary>
    /// Inicia a janela. A normal precisa estar aprovada. A emergencial sai do rascunho,
    /// passa pelas regras de envio e recebe o código.
    /// </summary>
    public void IniciarExecucao(Guid usuarioId, string proximoCodigo)
    {
        ExigirUsuario(PodeOperarExecucao(usuarioId),
            "Somente o responsável técnico ou um validador da GMUD pode iniciar a execução.");

        if (Tipo == TipoGmud.Normal)
        {
            ExigirStatus("iniciar a execução", StatusGmud.Aprovada);
        }
        else
        {
            ExigirStatus("iniciar a execução", StatusGmud.Rascunho);
            ExigirRegras(GmudRegras.Envio(this));
            AtribuirCodigo(proximoCodigo);
        }

        InicioReal = DateTime.UtcNow;
        MudarStatus(usuarioId, PapelExecucao(usuarioId), StatusGmud.EmExecucao, AcaoGmud.ExecucaoIniciada, null);
    }

    public void RegistrarStatusPasso(Guid usuarioId, Guid passoId, StatusPassoGmud status)
    {
        ExigirUsuario(PodeOperarExecucao(usuarioId), "Somente o responsável técnico ou um validador da GMUD registra o status dos passos.");
        ExigirStatus("registrar o status de um passo", StatusGmud.EmExecucao);

        var passo = Passos.FirstOrDefault(p => p.Id == passoId)
            ?? throw new GmudOperacaoInvalidaException("Passo não encontrado nesta GMUD.");

        passo.RegistrarStatus(status, usuarioId);
        AtualizadoEm = DateTime.UtcNow;
    }

    public void RegistrarEnvioComunicacao(Guid usuarioId, Guid comunicacaoId, bool enviada)
    {
        ExigirUsuario(usuarioId == SolicitanteId || PodeOperarExecucao(usuarioId),
            "Somente o solicitante, o responsável técnico ou um validador da GMUD registram as comunicações.");
        ExigirStatus("registrar uma comunicação", StatusGmud.Aprovada, StatusGmud.EmExecucao);

        var comunicacao = Comunicacoes.FirstOrDefault(c => c.Id == comunicacaoId)
            ?? throw new GmudOperacaoInvalidaException("Comunicação não encontrada nesta GMUD.");

        comunicacao.RegistrarEnvio(enviada, usuarioId);
        AtualizadoEm = DateTime.UtcNow;
    }

    /// <summary>
    /// O validador do setor registra se está De acordo com o plano. Pode mudar de posição enquanto a aprovação não sai.
    /// </summary>
    public void RegistrarValidacao(Guid usuarioId, Guid setorId, StatusValidacao status, string? observacao)
    {
        var setor = Setores.FirstOrDefault(s => s.Id == setorId)
            ?? throw new GmudOperacaoInvalidaException("Setor não encontrado nesta GMUD.");

        ExigirUsuario(usuarioId == setor.ValidadorId, "Somente o validador do setor registra a validação.");

        if (!AceitaValidacao)
        {
            throw new GmudOperacaoInvalidaException(
                $"A validação é registrada enquanto a GMUD aguarda aprovação. Status atual: {GmudTextos.Status(Status)}.");
        }

        if (status == StatusValidacao.Pendente)
        {
            throw new GmudOperacaoInvalidaException("Escolha De acordo ou Não de acordo.");
        }

        var texto = Normalizar(observacao);

        if (status == StatusValidacao.NaoDeAcordo && texto.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Explique por que não está de acordo.");
        }

        setor.RegistrarValidacao(status, texto.Length == 0 ? null : texto);

        var posicao = status == StatusValidacao.DeAcordo ? "De acordo" : "Não de acordo";
        RegistrarHistorico(usuarioId, PapelGmud.Validador, AcaoGmud.ValidacaoRegistrada, Status,
            texto.Length == 0 ? posicao : $"{posicao}: {texto}");
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Concluir(Guid usuarioId, DateTime? fimReal, ResultadoGmud? resultado, string? observacoes)
    {
        ExigirUsuario(PodeOperarExecucao(usuarioId), "Somente o responsável técnico ou um validador da GMUD pode concluir.");
        ExigirStatus("concluir", StatusGmud.EmExecucao);

        FimReal = ParaUtc(fimReal);
        Resultado = resultado;
        ObservacoesEncerramento = Normalizar(observacoes);

        ExigirRegras(GmudRegras.Encerramento(this));

        ConcluidaEm = DateTime.UtcNow;
        MudarStatus(usuarioId, PapelExecucao(usuarioId), StatusGmud.Concluida, AcaoGmud.Concluida, null);
    }

    /// <summary>
    /// Registra um problema percebido depois da conclusão. Qualquer usuário pode registrar,
    /// até <see cref="PrazoOcorrenciasDias"/> dias corridos após a conclusão.
    /// </summary>
    public GmudOcorrencia RegistrarOcorrencia(Guid usuarioId, TipoOcorrencia tipo, string? descricao, Guid? departamentoId, DateTime agora)
    {
        if (Status != StatusGmud.Concluida)
        {
            throw new GmudOperacaoInvalidaException("Ocorrências só podem ser registradas em GMUDs concluídas.");
        }

        if (!AceitaOcorrencias(agora))
        {
            throw new GmudOperacaoInvalidaException(
                $"O prazo de {PrazoOcorrenciasDias} dias para registrar ocorrências terminou. A GMUD está encerrada.");
        }

        var texto = Normalizar(descricao);

        if (texto.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Descreva a ocorrência.");
        }

        var ocorrencia = new GmudOcorrencia(usuarioId, tipo, texto, departamentoId);
        Ocorrencias.Add(ocorrencia);

        return ocorrencia;
    }

    private void AplicarDados(DadosGmud dados)
    {
        var titulo = Normalizar(dados.Titulo);

        if (titulo.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Informe o título da GMUD.");
        }

        if (titulo.Length > TituloTamanhoMaximo)
        {
            throw new GmudOperacaoInvalidaException($"O título deve ter até {TituloTamanhoMaximo} caracteres.");
        }

        Titulo = titulo;
        Tipo = dados.Tipo;
        OQueSeraFeito = Normalizar(dados.OQueSeraFeito);
        Justificativa = Normalizar(dados.Justificativa);
        EquipamentosAfetados = Normalizar(dados.EquipamentosAfetados);

        HaveraIndisponibilidade = dados.HaveraIndisponibilidade;
        DuracaoIndisponibilidadeMinutos = dados.HaveraIndisponibilidade ? dados.DuracaoIndisponibilidadeMinutos : null;
        ImpactaClientes = dados.ImpactaClientes;
        QuantidadeClientes = dados.ImpactaClientes ? dados.QuantidadeClientes : null;

        Risco = dados.Risco;
        Mitigacao = Normalizar(dados.Mitigacao);

        InicioPrevisto = ParaUtc(dados.InicioPrevisto);
        FimPrevisto = ParaUtc(dados.FimPrevisto);
        Deadline = ParaUtc(dados.Deadline);
        PontoNaoRetorno = ParaUtc(dados.PontoNaoRetorno);

        PrecisaBackup = dados.PrecisaBackup;
        BackupResponsavel = dados.PrecisaBackup ? TextoCurto(dados.BackupResponsavel, "responsável pelo backup") : string.Empty;
        BackupEm = dados.PrecisaBackup ? ParaUtc(dados.BackupEm) : null;

        CriterioRollback = Normalizar(dados.CriterioRollback);
        TempoRollbackMinutos = dados.TempoRollbackMinutos;

        ResponsavelTecnicoId = dados.ResponsavelTecnicoId;

        Setores.Clear();
        foreach (var setor in dados.Setores)
        {
            Setores.Add(new GmudSetorImpactado(
                setor.DepartamentoId,
                setor.TipoImpacto,
                Normalizar(setor.Descricao),
                setor.ValidadorId));
        }

        Passos.Clear();
        AdicionarPassos(TipoPassoGmud.Execucao, dados.PassosExecucao);
        AdicionarPassos(TipoPassoGmud.Rollback, dados.PassosRollback);

        Comunicacoes.Clear();
        var ordem = 1;
        foreach (var comunicacao in dados.Comunicacoes)
        {
            Comunicacoes.Add(new GmudComunicacao(
                ordem++,
                TextoCurto(comunicacao.Parte, "parte a comunicar"),
                TextoCurto(comunicacao.Contato, "contato"),
                comunicacao.Canal,
                comunicacao.Momento));
        }

        AtualizadoEm = DateTime.UtcNow;
    }

    private void AdicionarPassos(TipoPassoGmud tipo, IEnumerable<DadosPasso> passos)
    {
        var ordem = 1;
        foreach (var passo in passos)
        {
            Passos.Add(new GmudPasso(
                tipo,
                ordem++,
                Normalizar(passo.Descricao),
                TextoCurto(passo.Responsavel, "responsável do passo")));
        }
    }

    private void AtribuirCodigo(string proximoCodigo)
    {
        if (Codigo is not null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(proximoCodigo))
        {
            throw new GmudOperacaoInvalidaException("Código da GMUD não informado.");
        }

        Codigo = proximoCodigo;
    }

    private void LimparAprovacao()
    {
        AprovadorId = null;
        Aprovador = null;
        AprovadoEm = null;
        ParecerAprovacao = null;
    }

    private PapelGmud PapelExecucao(Guid usuarioId) =>
        usuarioId == ResponsavelTecnicoId ? PapelGmud.ResponsavelTecnico : PapelGmud.Validador;

    private void MudarStatus(Guid usuarioId, PapelGmud papel, StatusGmud novoStatus, AcaoGmud acao, string? comentario)
    {
        var anterior = Status;
        Status = novoStatus;
        AtualizadoEm = DateTime.UtcNow;
        RegistrarHistorico(usuarioId, papel, acao, anterior, comentario);
    }

    private void RegistrarHistorico(Guid usuarioId, PapelGmud papel, AcaoGmud acao, StatusGmud? statusAnterior, string? comentario)
    {
        Historico.Add(new GmudHistorico(usuarioId, papel, acao, statusAnterior, Status, comentario));
    }

    private void ExigirStatus(string operacao, params StatusGmud[] permitidos)
    {
        if (!permitidos.Contains(Status))
        {
            throw new GmudOperacaoInvalidaException(StatusInvalidoMensagem(operacao));
        }
    }

    private string StatusInvalidoMensagem(string operacao) =>
        $"Não é possível {operacao} uma GMUD com status {GmudTextos.Status(Status)}.";

    private static void ExigirUsuario(bool permitido, string mensagem)
    {
        if (!permitido)
        {
            throw new UnauthorizedAccessException(mensagem);
        }
    }

    private static void ExigirRegras(IReadOnlyList<RegraResultado> regras)
    {
        if (regras.Any(r => r.Bloqueia))
        {
            throw new GmudRegraException(regras);
        }
    }

    private static string Normalizar(string? texto) => texto?.Trim() ?? string.Empty;

    private static string TextoCurto(string? texto, string campo)
    {
        var valor = Normalizar(texto);

        if (valor.Length > TextoCurtoTamanhoMaximo)
        {
            throw new GmudOperacaoInvalidaException($"O campo {campo} deve ter até {TextoCurtoTamanhoMaximo} caracteres.");
        }

        return valor;
    }

    /// <summary>
    /// As datas são guardadas em UTC. Valores sem fuso são tratados como UTC.
    /// </summary>
    private static DateTime? ParaUtc(DateTime? data) => data?.Kind switch
    {
        DateTimeKind.Utc => data,
        DateTimeKind.Local => data.Value.ToUniversalTime(),
        _ => data is null ? null : DateTime.SpecifyKind(data.Value, DateTimeKind.Utc)
    };
}
