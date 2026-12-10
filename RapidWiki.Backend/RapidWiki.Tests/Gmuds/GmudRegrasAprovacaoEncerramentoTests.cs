using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudRegrasAprovacaoEncerramentoTests
{
    [Fact]
    public void A01_ok_aprovador_diferente_do_solicitante() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.A01AprovadorDiferenteDoSolicitante(Nova(), Aprovador).Situacao);

    [Fact]
    public void A01_erro_solicitante_aprovando_a_propria_gmud() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.A01AprovadorDiferenteDoSolicitante(Nova(), Solicitante).Situacao);

    [Fact]
    public void A02_ok_com_parecer() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.A02ParecerObrigatorio("Falta o horário do backup.").Situacao);

    [Fact]
    public void A02_erro_sem_parecer() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.A02ParecerObrigatorio("  ").Situacao);

    [Fact]
    public void F01_ok_e_conclui_com_sucesso()
    {
        var gmud = ProntaParaConcluir();

        gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F01DadosDoEncerramento(gmud).Situacao);
        Assert.Equal(StatusGmud.Concluida, gmud.Status);
    }

    [Fact]
    public void F01_erro_sucesso_com_ressalvas_sem_observacoes()
    {
        var gmud = ProntaParaConcluir();

        var erro = RegraFalha(() => gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.SucessoComRessalvas, " "));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F01").Situacao);
        Assert.Equal(StatusGmud.EmExecucao, gmud.Status);
    }

    [Fact]
    public void F01_erro_sem_resultado()
    {
        var gmud = ProntaParaConcluir();

        var erro = RegraFalha(() => gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), null, null));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F01").Situacao);
    }

    [Fact]
    public void F02_ok_com_todos_os_passos_registrados() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F02StatusDosPassos(ProntaParaConcluir()).Situacao);

    [Fact]
    public void F02_erro_com_passo_pendente() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.F02StatusDosPassos(EmExecucao()).Situacao);

    [Fact]
    public void F02_erro_revertida_com_rollback_pendente()
    {
        var gmud = ProntaParaConcluir();

        var erro = RegraFalha(() => gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Revertida, "BGP não subiu."));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F02").Situacao);
    }

    [Fact]
    public void A03_ok_com_todos_os_validadores_de_acordo()
    {
        var gmud = Enviada();
        TodosDeAcordo(gmud);

        Assert.Equal(SituacaoRegra.Ok, GmudRegras.A03ValidadoresDeAcordo(gmud).Situacao);
    }

    [Fact]
    public void A03_erro_com_validador_pendente_e_aprovacao_recusada()
    {
        var dados = DadosValidos() with
        {
            Setores =
            [
                new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema", ValidadorA),
                new DadosSetorImpactado(DepartamentoB, TipoImpacto.Degradado, "Lentidão", ValidadorB)
            ]
        };
        var gmud = Enviada(dados);
        var setorA = gmud.Setores.Single(s => s.ValidadorId == ValidadorA);
        gmud.RegistrarValidacao(ValidadorA, setorA.Id, StatusValidacao.DeAcordo, null);

        var regra = GmudRegras.A03ValidadoresDeAcordo(gmud);
        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("1 de 2", regra.Mensagem);

        var erro = RegraFalha(() => gmud.Aprovar(Aprovador, null));
        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "A03").Situacao);
        Assert.Equal(StatusGmud.AguardandoAprovacao, gmud.Status);
    }

    [Fact]
    public void A03_erro_com_validador_nao_de_acordo()
    {
        var gmud = Enviada();
        var setor = gmud.Setores.Single();
        gmud.RegistrarValidacao(ValidadorA, setor.Id, StatusValidacao.NaoDeAcordo, "Janela coincide com o plantão.");

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.A03ValidadoresDeAcordo(gmud).Situacao);
    }

    [Fact]
    public void F03_ok_com_comunicacoes_enviadas() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F03ComunicacoesEnviadas(ProntaParaConcluir()).Situacao);

    [Fact]
    public void F03_alerta_nao_impede_a_conclusao()
    {
        var gmud = EmExecucao();

        foreach (var passo in gmud.PassosExecucao)
        {
            gmud.RegistrarStatusPasso(ResponsavelTecnico, passo.Id, StatusPassoGmud.Feito);
        }

        Assert.Equal(SituacaoRegra.Alerta, GmudRegras.F03ComunicacoesEnviadas(gmud).Situacao);

        gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.Equal(StatusGmud.Concluida, gmud.Status);
    }

    [Fact]
    public void F03_ignora_comunicacao_de_rollback_quando_nao_houve_rollback()
    {
        var dados = DadosValidos() with
        {
            Comunicacoes = [new DadosComunicacao("Diretoria", null, CanalComunicacao.WhatsApp, MomentoComunicacao.Rollback)]
        };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.F03ComunicacoesEnviadas(EmExecucao(dados)).Situacao);
    }
}
