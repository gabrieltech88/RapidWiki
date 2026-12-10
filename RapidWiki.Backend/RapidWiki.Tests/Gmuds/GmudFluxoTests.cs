using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudFluxoTests
{
    [Fact]
    public void Nova_gmud_comeca_em_rascunho_sem_codigo_e_com_historico()
    {
        var gmud = Nova();

        Assert.Equal(StatusGmud.Rascunho, gmud.Status);
        Assert.Null(gmud.Codigo);
        Assert.Equal(AcaoGmud.Criada, Assert.Single(gmud.Historico).Acao);
    }

    [Fact]
    public void Titulo_acima_do_limite_e_recusado()
    {
        var dados = DadosValidos() with { Titulo = new string('a', Gmud.TituloTamanhoMaximo + 1) };

        Assert.Throws<GmudOperacaoInvalidaException>(() => Nova(dados));
    }

    [Fact]
    public void Fluxo_normal_completo_ate_concluida()
    {
        var gmud = ProntaParaConcluir();

        gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.Equal(StatusGmud.Concluida, gmud.Status);
        Assert.Equal(Codigo, gmud.Codigo);
        Assert.Equal(Aprovador, gmud.AprovadorId);
        Assert.Equal(
            [AcaoGmud.Criada, AcaoGmud.Enviada, AcaoGmud.ValidacaoRegistrada, AcaoGmud.Aprovada, AcaoGmud.ExecucaoIniciada, AcaoGmud.Concluida],
            gmud.Historico.Select(h => h.Acao));
    }

    [Fact]
    public void Envio_com_erros_e_recusado_e_mantem_rascunho()
    {
        var gmud = Nova(DadosValidos() with { PassosExecucao = [] });

        var erro = RegraFalha(() => gmud.Enviar(Solicitante, Codigo));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "E07").Situacao);
        Assert.Equal(StatusGmud.Rascunho, gmud.Status);
        Assert.Null(gmud.Codigo);
    }

    [Fact]
    public void Somente_o_solicitante_envia() =>
        Assert.Throws<UnauthorizedAccessException>(() => Nova().Enviar(Aprovador, Codigo));

    [Fact]
    public void Solicitante_nao_aprova_a_propria_gmud()
    {
        var gmud = Enviada();

        var erro = RegraFalha(() => gmud.Aprovar(Solicitante, null));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "A01").Situacao);
        Assert.Equal(StatusGmud.AguardandoAprovacao, gmud.Status);
    }

    [Fact]
    public void Devolver_exige_parecer_e_volta_para_rascunho_mantendo_o_codigo()
    {
        var gmud = Enviada();

        var erro = RegraFalha(() => gmud.Devolver(Aprovador, ""));
        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "A02").Situacao);

        gmud.Devolver(Aprovador, "Inclua o backup da configuração.");

        Assert.Equal(StatusGmud.Rascunho, gmud.Status);
        Assert.Equal(Codigo, gmud.Codigo);

        gmud.Enviar(Solicitante, "GMUD-2026-0099");
        Assert.Equal(Codigo, gmud.Codigo);
    }

    [Fact]
    public void Reprovar_exige_parecer_e_encerra_o_fluxo()
    {
        var gmud = Enviada();

        gmud.Reprovar(Aprovador, "Janela coincide com o fechamento do mês.");

        Assert.Equal(StatusGmud.Reprovada, gmud.Status);
        Assert.Throws<GmudOperacaoInvalidaException>(() => gmud.Aprovar(OutroAprovador, null));
    }

    [Fact]
    public void Editar_gmud_aprovada_volta_para_aprovacao_e_limpa_o_aprovador()
    {
        var gmud = Aprovada();

        gmud.Atualizar(Solicitante, DadosValidos() with { Titulo = "Troca do roteador do site Centro (nova data)" });

        Assert.Equal(StatusGmud.AguardandoAprovacao, gmud.Status);
        Assert.Null(gmud.AprovadorId);
        Assert.Equal(AcaoGmud.AlteradaAposAprovacao, gmud.Historico.Last().Acao);
    }

    [Fact]
    public void Editar_gmud_aprovada_com_dados_invalidos_e_recusado()
    {
        var gmud = Aprovada();

        RegraFalha(() => gmud.Atualizar(Solicitante, DadosValidos() with { Setores = [] }));
    }

    [Fact]
    public void Gmud_aguardando_aprovacao_nao_pode_ser_editada() =>
        Assert.Throws<GmudOperacaoInvalidaException>(() => Enviada().Atualizar(Solicitante, DadosValidos()));

    [Fact]
    public void Somente_o_solicitante_edita() =>
        Assert.Throws<UnauthorizedAccessException>(() => Nova().Atualizar(Aprovador, DadosValidos()));

    [Fact]
    public void Cancelar_exige_motivo()
    {
        var gmud = Aprovada();

        Assert.Throws<GmudOperacaoInvalidaException>(() => gmud.Cancelar(Solicitante, " "));

        gmud.Cancelar(Solicitante, "Fornecedor adiou a entrega do equipamento.");

        Assert.Equal(StatusGmud.Cancelada, gmud.Status);
    }

    [Fact]
    public void Quem_nao_e_responsavel_tecnico_nem_validador_nao_inicia_a_execucao() =>
        Assert.Throws<UnauthorizedAccessException>(() => Aprovada().IniciarExecucao(Solicitante, Codigo));

    [Fact]
    public void Validador_da_gmud_pode_iniciar_a_execucao()
    {
        var gmud = Aprovada();

        gmud.IniciarExecucao(ValidadorA, Codigo);

        Assert.Equal(StatusGmud.EmExecucao, gmud.Status);
        Assert.Equal(ValidadorA, gmud.Historico.Last().UsuarioId);
        Assert.Equal(PapelGmud.Validador, gmud.Historico.Last().Papel);
    }

    [Fact]
    public void Validador_registra_passos_e_conclui_com_o_papel_no_historico()
    {
        var gmud = EmExecucao();

        foreach (var passo in gmud.PassosExecucao)
        {
            gmud.RegistrarStatusPasso(ValidadorA, passo.Id, StatusPassoGmud.Feito);
        }

        gmud.Concluir(ValidadorA, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.All(gmud.PassosExecucao, p => Assert.Equal(ValidadorA, p.ExecutadoPorId));
        var conclusao = gmud.Historico.Last();
        Assert.Equal(AcaoGmud.Concluida, conclusao.Acao);
        Assert.Equal(ValidadorA, conclusao.UsuarioId);
        Assert.Equal(PapelGmud.Validador, conclusao.Papel);
    }

    [Fact]
    public void Historico_registra_o_papel_de_cada_acao()
    {
        var gmud = ProntaParaConcluir();
        gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.Equal(
            [PapelGmud.Solicitante, PapelGmud.Solicitante, PapelGmud.Validador, PapelGmud.Aprovador, PapelGmud.ResponsavelTecnico, PapelGmud.ResponsavelTecnico],
            gmud.Historico.Select(h => h.Papel));
    }

    [Fact]
    public void Solicitante_que_nao_executa_nao_registra_passos()
    {
        var gmud = EmExecucao();

        Assert.Throws<UnauthorizedAccessException>(() =>
            gmud.RegistrarStatusPasso(Solicitante, gmud.PassosExecucao.First().Id, StatusPassoGmud.Feito));
    }

    [Fact]
    public void Gmud_normal_nao_inicia_sem_aprovacao() =>
        Assert.Throws<GmudOperacaoInvalidaException>(() => Enviada().IniciarExecucao(ResponsavelTecnico, Codigo));

    [Fact]
    public void Somente_o_validador_do_setor_registra_a_validacao()
    {
        var gmud = Enviada();
        var setor = gmud.Setores.Single();

        Assert.Throws<UnauthorizedAccessException>(() =>
            gmud.RegistrarValidacao(ValidadorB, setor.Id, StatusValidacao.DeAcordo, null));
    }

    [Fact]
    public void Nao_de_acordo_exige_motivo_e_fica_no_historico()
    {
        var gmud = Enviada();
        var setor = gmud.Setores.Single();

        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            gmud.RegistrarValidacao(ValidadorA, setor.Id, StatusValidacao.NaoDeAcordo, ""));

        gmud.RegistrarValidacao(ValidadorA, setor.Id, StatusValidacao.NaoDeAcordo, "Janela coincide com o plantão.");

        Assert.Equal(StatusValidacao.NaoDeAcordo, setor.StatusValidacao);
        Assert.NotNull(setor.ValidadoEm);
        var registro = gmud.Historico.Last();
        Assert.Equal(AcaoGmud.ValidacaoRegistrada, registro.Acao);
        Assert.Equal(PapelGmud.Validador, registro.Papel);
        Assert.Contains("plantão", registro.Comentario);
    }

    [Fact]
    public void Validacao_so_e_aceita_enquanto_aguarda_aprovacao()
    {
        var rascunho = Nova();
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            rascunho.RegistrarValidacao(ValidadorA, rascunho.Setores.Single().Id, StatusValidacao.DeAcordo, null));

        var aprovada = Aprovada();
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            aprovada.RegistrarValidacao(ValidadorA, aprovada.Setores.Single().Id, StatusValidacao.DeAcordo, null));
    }

    [Fact]
    public void Devolver_zera_as_validacoes()
    {
        var gmud = Enviada();
        TodosDeAcordo(gmud);

        gmud.Devolver(Aprovador, "Ajustar a janela.");

        Assert.All(gmud.Setores, s => Assert.Equal(StatusValidacao.Pendente, s.StatusValidacao));
    }

    [Fact]
    public void Editar_aprovada_exige_nova_concordancia_dos_validadores()
    {
        var gmud = Aprovada();

        gmud.Atualizar(Solicitante, DadosValidos() with { Titulo = "Troca do roteador (nova data)" });

        Assert.All(gmud.Setores, s => Assert.Equal(StatusValidacao.Pendente, s.StatusValidacao));
        RegraFalha(() => gmud.Aprovar(Aprovador, null));
    }

    [Fact]
    public void Ocorrencia_registrada_por_qualquer_usuario_dentro_do_prazo()
    {
        var gmud = Concluida();
        var leitor = Guid.NewGuid();

        var ocorrencia = gmud.RegistrarOcorrencia(leitor, TipoOcorrencia.Problema, "Relatório com erro após a troca.", DepartamentoA, DateTime.UtcNow);

        Assert.Equal(leitor, ocorrencia.RegistradaPorId);
        Assert.Single(gmud.Ocorrencias);
        Assert.Equal(gmud.ConcluidaEm!.Value.AddDays(Gmud.PrazoOcorrenciasDias), gmud.OcorrenciasAte);
    }

    [Fact]
    public void Ocorrencia_recusada_depois_de_10_dias()
    {
        var gmud = Concluida();
        var depoisDoPrazo = gmud.ConcluidaEm!.Value.AddDays(Gmud.PrazoOcorrenciasDias).AddMinutes(1);

        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            gmud.RegistrarOcorrencia(Solicitante, TipoOcorrencia.ImpactoAcimaDoPrevisto, "Atendimento parado.", null, depoisDoPrazo));
        Assert.False(gmud.AceitaOcorrencias(depoisDoPrazo));
    }

    [Fact]
    public void Ocorrencia_exige_gmud_concluida_e_descricao()
    {
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            EmExecucao().RegistrarOcorrencia(Solicitante, TipoOcorrencia.Outro, "Algo", null, DateTime.UtcNow));
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            Concluida().RegistrarOcorrencia(Solicitante, TipoOcorrencia.Outro, " ", null, DateTime.UtcNow));
    }

    [Fact]
    public void Gmud_de_correcao_nasce_ligada_a_uma_concluida()
    {
        var origem = Concluida();

        var correcao = new Gmud(Solicitante, DadosValidos() with { Titulo = "Correção da troca do roteador" }, origem);

        Assert.Equal(origem.Id, correcao.GmudOrigemId);
        Assert.Contains(Codigo, correcao.Historico.Single().Comentario);
        Assert.Throws<GmudOperacaoInvalidaException>(() => new Gmud(Solicitante, DadosValidos(), Aprovada()));
    }

    [Fact]
    public void Emergencial_vai_direto_para_execucao_com_aprovacao_pendente()
    {
        var gmud = Nova(DadosValidos() with { Tipo = TipoGmud.Emergencial });

        Assert.Throws<GmudOperacaoInvalidaException>(() => gmud.Enviar(Solicitante, Codigo));

        gmud.IniciarExecucao(ResponsavelTecnico, Codigo);

        Assert.Equal(StatusGmud.EmExecucao, gmud.Status);
        Assert.Equal(Codigo, gmud.Codigo);
        Assert.True(gmud.AprovacaoPendente);

        RegraFalha(() => gmud.Aprovar(Aprovador, "Ciente da emergência."));

        TodosDeAcordo(gmud);
        gmud.Aprovar(Aprovador, "Ciente da emergência.");

        Assert.False(gmud.AprovacaoPendente);
        Assert.Equal(StatusGmud.EmExecucao, gmud.Status);
    }

    [Fact]
    public void Emergencial_tambem_passa_pelas_regras_de_envio()
    {
        var gmud = Nova(DadosValidos() with { Tipo = TipoGmud.Emergencial, ResponsavelTecnicoId = ResponsavelTecnico, Setores = [] });

        RegraFalha(() => gmud.IniciarExecucao(ResponsavelTecnico, Codigo));

        Assert.Equal(StatusGmud.Rascunho, gmud.Status);
    }

    [Fact]
    public void Rascunho_sem_codigo_pode_ser_excluido_somente_pelo_solicitante()
    {
        var gmud = Nova();

        Assert.True(gmud.PodeSerExcluidaPor(Solicitante));
        Assert.False(gmud.PodeSerExcluidaPor(Aprovador));
    }

    [Fact]
    public void Rascunho_devolvido_com_codigo_nao_pode_ser_excluido()
    {
        var gmud = Enviada();
        gmud.Devolver(Aprovador, "Ajustar a janela.");

        Assert.False(gmud.PodeSerExcluidaPor(Solicitante));
    }

    [Fact]
    public void Datas_sem_fuso_sao_tratadas_como_utc()
    {
        var local = new DateTime(2026, 12, 20, 2, 0, 0, DateTimeKind.Unspecified);

        var gmud = Nova(DadosValidos() with { InicioPrevisto = local });

        Assert.Equal(DateTimeKind.Utc, gmud.InicioPrevisto!.Value.Kind);
    }
}
