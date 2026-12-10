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
    public const int ProtocoloTamanhoMaximo = 50;

    /// <summary>
    /// Dias corridos após a conclusão em que ainda é possível registrar ocorrências.
    /// Depois disso a GMUD está encerrada definitivamente.
    /// </summary>
    public const int PrazoOcorrenciasDias = 10;

    public Guid Id { get; private set; }
    public string? Codigo { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public TipoGmud Tipo { get; private set; }
    public PrioridadeGmud Prioridade { get; private set; }
    public StatusGmud Status { get; private set; }

    public Guid SolicitanteId { get; private set; }
    public Usuario Solicitante { get; private set; } = null!;

    public string OQueSeraFeito { get; private set; } = string.Empty;
    public string Justificativa { get; private set; } = string.Empty;
    public string RiscoNaoImplementacao { get; private set; } = string.Empty;

    /// <summary>
    /// Protocolos do IXC (ERP) relacionados à mudança.
    /// </summary>
    public List<string> ProtocolosIxc { get; private set; } = [];

    /// <summary>
    /// Ambientes da lista fixa <see cref="AmbientesGmud.Todos"/>.
    /// </summary>
    public List<string> AmbientesAfetados { get; private set; } = [];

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

    /// <summary>
    /// Gerente que aprovou a GMUD emergencial. A GMUD normal é aprovada pelos setores e não tem aprovador.
    /// </summary>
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
    /// GMUD emergencial executada que ainda aguarda a aprovação posterior de um gerente.
    /// </summary>
    public bool AprovacaoPendente =>
        Tipo == TipoGmud.Emergencial
        && AprovadorId is null
        && Status is StatusGmud.EmExecucao or StatusGmud.ValidacaoExecucao;

    public DateTime? OcorrenciasAte => ConcluidaEm?.AddDays(PrazoOcorrenciasDias);

    public bool AceitaOcorrencias(DateTime agora) =>
        Status == StatusGmud.Concluida && agora <= OcorrenciasAte;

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

    public bool PodeSerExcluidaPor(Guid usuarioId) =>
        usuarioId == SolicitanteId && Status == StatusGmud.Rascunho && Codigo is null;

    /// <summary>
    /// Responsável técnico ou quem responde por um dos setores impactados (Editor ou Admin vinculado ao setor).
    /// O responsável técnico costuma estar em campo, então esses usuários também operam a execução no sistema:
    /// iniciar, registrar passos e encerrar. O histórico guarda o papel de quem agiu.
    /// </summary>
    public bool PodeOperarExecucao(AtorGmud ator) =>
        ator.Id == ResponsavelTecnicoId || Setores.Any(s => ator.RespondePeloSetor(s.DepartamentoId));

    /// <summary>
    /// Valida o plano e avalia a execução pelo setor: Editor ou Admin vinculado ao setor,
    /// desde que não seja o solicitante nem o responsável técnico da GMUD.
    /// </summary>
    public bool PodeValidarSetor(AtorGmud ator, GmudSetorImpactado setor) =>
        ator.RespondePeloSetor(setor.DepartamentoId)
        && ator.Id != SolicitanteId
        && ator.Id != ResponsavelTecnicoId;

    public bool PodeAprovarEmergencial(AtorGmud ator) =>
        ator.Gerente && AprovacaoPendente && ator.Id != SolicitanteId;

    /// <summary>
    /// Atualiza os dados. Em uma GMUD aprovada, a alteração exige as regras de envio e devolve a GMUD
    /// para a validação dos setores.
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

        LimparValidacoes();
        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.EmValidacao, AcaoGmud.AlteradaAposAprovacao,
            "Alterada após a aprovação; os setores precisam validar de novo.");
    }

    /// <summary>
    /// Envia uma GMUD normal para a validação dos setores. O código só é atribuído no primeiro envio.
    /// </summary>
    public void Enviar(Guid usuarioId, string proximoCodigo)
    {
        ExigirUsuario(usuarioId == SolicitanteId, "Somente o solicitante pode enviar a GMUD.");
        ExigirStatus("enviar para validação", StatusGmud.Rascunho);

        if (Tipo != TipoGmud.Normal)
        {
            throw new GmudOperacaoInvalidaException(
                "A GMUD emergencial não passa por validação prévia: o responsável técnico inicia a execução.");
        }

        ExigirRegras(GmudRegras.Envio(this));
        AtribuirCodigo(proximoCodigo);
        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.EmValidacao, AcaoGmud.Enviada, null);
    }

    /// <summary>
    /// O setor registra se está De acordo com o plano. Quando todos estão De acordo, a GMUD fica aprovada.
    /// Não de acordo devolve a GMUD ao solicitante e zera as validações, porque o plano vai mudar.
    /// </summary>
    public void RegistrarValidacao(AtorGmud ator, Guid setorId, StatusValidacao status, string? observacao)
    {
        var setor = SetorParaValidar(ator, setorId, "a validação");

        if (Status != StatusGmud.EmValidacao)
        {
            throw new GmudOperacaoInvalidaException(
                $"A validação é registrada enquanto a GMUD está em validação. Status atual: {GmudTextos.Status(Status)}.");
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

        setor.RegistrarValidacao(ator.Id, status, texto.Length == 0 ? null : texto);

        var posicao = status == StatusValidacao.DeAcordo ? "De acordo" : "Não de acordo";
        RegistrarHistorico(ator.Id, PapelGmud.Validador, AcaoGmud.ValidacaoRegistrada, Status,
            ComSetor(setor, texto.Length == 0 ? posicao : $"{posicao}: {texto}"));
        AtualizadoEm = DateTime.UtcNow;

        if (status == StatusValidacao.NaoDeAcordo)
        {
            LimparValidacoes();
            MudarStatus(ator.Id, PapelGmud.Validador, StatusGmud.Rascunho, AcaoGmud.Devolvida,
                ComSetor(setor, $"Não de acordo: {texto}"));
            return;
        }

        if (Setores.All(s => s.StatusValidacao == StatusValidacao.DeAcordo))
        {
            MudarStatus(ator.Id, PapelGmud.Validador, StatusGmud.Aprovada, AcaoGmud.Aprovada, "Todos os setores De acordo.");
        }
    }

    public void Cancelar(Guid usuarioId, string? motivo)
    {
        ExigirUsuario(usuarioId == SolicitanteId, "Somente o solicitante pode cancelar a GMUD.");
        ExigirStatus("cancelar", StatusGmud.Rascunho, StatusGmud.EmValidacao, StatusGmud.Aprovada);

        var texto = Normalizar(motivo);

        if (texto.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Informe o motivo do cancelamento.");
        }

        MudarStatus(usuarioId, PapelGmud.Solicitante, StatusGmud.Cancelada, AcaoGmud.Cancelada, texto);
    }

    /// <summary>
    /// Inicia a janela. A normal precisa estar aprovada pelos setores. A emergencial sai do rascunho,
    /// passa pelas regras de envio e recebe o código.
    /// </summary>
    public void IniciarExecucao(AtorGmud ator, string proximoCodigo)
    {
        ExigirUsuario(PodeOperarExecucao(ator),
            "Somente o responsável técnico ou quem responde por um setor impactado pode iniciar a execução.");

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
        MudarStatus(ator.Id, PapelExecucao(ator.Id), StatusGmud.EmExecucao, AcaoGmud.ExecucaoIniciada, null);
    }

    public void RegistrarStatusPasso(AtorGmud ator, Guid passoId, StatusPassoGmud status)
    {
        ExigirUsuario(PodeOperarExecucao(ator),
            "Somente o responsável técnico ou quem responde por um setor impactado registra o status dos passos.");
        ExigirStatus("registrar o status de um passo", StatusGmud.EmExecucao);

        var passo = Passos.FirstOrDefault(p => p.Id == passoId)
            ?? throw new GmudOperacaoInvalidaException("Passo não encontrado nesta GMUD.");

        passo.RegistrarStatus(status, ator.Id);
        AtualizadoEm = DateTime.UtcNow;
    }

    public void RegistrarEnvioComunicacao(AtorGmud ator, Guid comunicacaoId, bool enviada)
    {
        ExigirUsuario(ator.Id == SolicitanteId || PodeOperarExecucao(ator),
            "Somente o solicitante, o responsável técnico ou quem responde por um setor impactado registram as comunicações.");
        ExigirStatus("registrar uma comunicação", StatusGmud.Aprovada, StatusGmud.EmExecucao, StatusGmud.ValidacaoExecucao);

        var comunicacao = Comunicacoes.FirstOrDefault(c => c.Id == comunicacaoId)
            ?? throw new GmudOperacaoInvalidaException("Comunicação não encontrada nesta GMUD.");

        comunicacao.RegistrarEnvio(enviada, ator.Id);
        AtualizadoEm = DateTime.UtcNow;
    }

    /// <summary>
    /// Encerra a janela com fim real, resultado e observações. A GMUD segue para a validação da execução pelos setores.
    /// </summary>
    public void EncerrarExecucao(AtorGmud ator, DateTime? fimReal, ResultadoGmud? resultado, string? observacoes)
    {
        ExigirUsuario(PodeOperarExecucao(ator),
            "Somente o responsável técnico ou quem responde por um setor impactado pode encerrar a execução.");
        ExigirStatus("encerrar a execução", StatusGmud.EmExecucao);

        FimReal = ParaUtc(fimReal);
        Resultado = resultado;
        ObservacoesEncerramento = Normalizar(observacoes);

        ExigirRegras(GmudRegras.Encerramento(this));

        MudarStatus(ator.Id, PapelExecucao(ator.Id), StatusGmud.ValidacaoExecucao, AcaoGmud.ExecucaoEncerrada, null);
    }

    /// <summary>
    /// O setor comenta a execução, com ou sem ressalvas. Quando todos os setores comentaram
    /// (e, na emergencial, um gerente aprovou), a GMUD é concluída.
    /// </summary>
    public void RegistrarAvaliacao(AtorGmud ator, Guid setorId, StatusAvaliacao status, string? comentario)
    {
        var setor = SetorParaValidar(ator, setorId, "a avaliação da execução");

        if (Status != StatusGmud.ValidacaoExecucao)
        {
            throw new GmudOperacaoInvalidaException(
                $"A execução é avaliada depois de encerrada. Status atual: {GmudTextos.Status(Status)}.");
        }

        if (status == StatusAvaliacao.Pendente)
        {
            throw new GmudOperacaoInvalidaException("Escolha Sem ressalvas ou Com ressalvas.");
        }

        var texto = Normalizar(comentario);

        if (texto.Length == 0)
        {
            throw new GmudOperacaoInvalidaException("Comente como a execução afetou o setor.");
        }

        setor.RegistrarAvaliacao(ator.Id, status, texto);

        var posicao = status == StatusAvaliacao.SemRessalvas ? "Sem ressalvas" : "Com ressalvas";
        RegistrarHistorico(ator.Id, PapelGmud.Validador, AcaoGmud.AvaliacaoRegistrada, Status,
            ComSetor(setor, $"{posicao}: {texto}"));
        AtualizadoEm = DateTime.UtcNow;

        ConcluirSePronta(ator.Id, PapelGmud.Validador);
    }

    /// <summary>
    /// Aprovação posterior da GMUD emergencial por um gerente, durante a execução ou a validação da execução.
    /// </summary>
    public void AprovarEmergencial(AtorGmud ator, string? parecer)
    {
        ExigirUsuario(ator.Gerente, "Somente gerentes aprovam GMUD emergencial.");

        if (Tipo != TipoGmud.Emergencial)
        {
            throw new GmudOperacaoInvalidaException("A GMUD normal é aprovada pelos setores impactados.");
        }

        if (!AprovacaoPendente)
        {
            throw new GmudOperacaoInvalidaException(AprovadorId is null
                ? StatusInvalidoMensagem("aprovar")
                : "Esta GMUD emergencial já foi aprovada.");
        }

        ExigirRegras([GmudRegras.A01AprovadorDiferenteDoSolicitante(this, ator.Id)]);

        var comentario = Normalizar(parecer);

        AprovadorId = ator.Id;
        AprovadoEm = DateTime.UtcNow;
        ParecerAprovacao = comentario.Length == 0 ? null : comentario;

        RegistrarHistorico(ator.Id, PapelGmud.Gerente, AcaoGmud.Aprovada, Status,
            ParecerAprovacao ?? "Aprovação posterior da GMUD emergencial.");
        AtualizadoEm = DateTime.UtcNow;

        ConcluirSePronta(ator.Id, PapelGmud.Gerente);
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
        Prioridade = dados.Prioridade;
        OQueSeraFeito = Normalizar(dados.OQueSeraFeito);
        Justificativa = Normalizar(dados.Justificativa);
        RiscoNaoImplementacao = Normalizar(dados.RiscoNaoImplementacao);
        ProtocolosIxc = NormalizarProtocolos(dados.ProtocolosIxc);
        AmbientesAfetados = NormalizarAmbientes(dados.AmbientesAfetados);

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
                Normalizar(setor.Descricao)));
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

    private GmudSetorImpactado SetorParaValidar(AtorGmud ator, Guid setorId, string registro)
    {
        var setor = Setores.FirstOrDefault(s => s.Id == setorId)
            ?? throw new GmudOperacaoInvalidaException("Setor não encontrado nesta GMUD.");

        if (ator.Id == SolicitanteId)
        {
            throw new UnauthorizedAccessException($"O solicitante não registra {registro} da própria GMUD.");
        }

        if (ator.Id == ResponsavelTecnicoId)
        {
            throw new UnauthorizedAccessException($"O responsável técnico não registra {registro} da GMUD que executa.");
        }

        ExigirUsuario(PodeValidarSetor(ator, setor),
            $"Somente Editor ou Admin vinculado ao setor registra {registro}.");

        return setor;
    }

    private void LimparValidacoes()
    {
        foreach (var setor in Setores)
        {
            setor.LimparValidacao();
        }
    }

    private void ConcluirSePronta(Guid usuarioId, PapelGmud papel)
    {
        if (Status != StatusGmud.ValidacaoExecucao || GmudRegras.Conclusao(this).Any(r => r.Bloqueia))
        {
            return;
        }

        ConcluidaEm = DateTime.UtcNow;
        MudarStatus(usuarioId, papel, StatusGmud.Concluida, AcaoGmud.Concluida, "Todos os setores comentaram a execução.");
    }

    private static string ComSetor(GmudSetorImpactado setor, string texto) =>
        setor.Departamento is null ? texto : $"{setor.Departamento.Nome}: {texto}";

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

    private static List<string> NormalizarProtocolos(IEnumerable<string>? protocolos)
    {
        var lista = (protocolos ?? [])
            .Select(Normalizar)
            .Where(p => p.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (lista.Any(p => p.Length > ProtocoloTamanhoMaximo))
        {
            throw new GmudOperacaoInvalidaException($"Cada protocolo IXC deve ter até {ProtocoloTamanhoMaximo} caracteres.");
        }

        return lista;
    }

    /// <summary>
    /// Aceita só ambientes da lista fixa e guarda na ordem da lista.
    /// </summary>
    private static List<string> NormalizarAmbientes(IEnumerable<string>? ambientes)
    {
        var escolhidos = (ambientes ?? []).Select(Normalizar).Where(a => a.Length > 0).ToHashSet();
        var invalido = escolhidos.FirstOrDefault(a => !AmbientesGmud.Existe(a));

        if (invalido is not null)
        {
            throw new GmudOperacaoInvalidaException($"Ambiente afetado desconhecido: {invalido}.");
        }

        return AmbientesGmud.Todos.Where(escolhidos.Contains).ToList();
    }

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
