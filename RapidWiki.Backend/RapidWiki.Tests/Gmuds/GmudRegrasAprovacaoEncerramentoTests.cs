using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudRegrasAprovacaoEncerramentoTests
{
    [Fact]
    public void A01_ok_aprovador_diferente_do_solicitante() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.A01AprovadorDiferenteDoSolicitante(Nova(), Gerente).Situacao);

    [Fact]
    public void A01_erro_solicitante_aprovando_a_propria_gmud() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.A01AprovadorDiferenteDoSolicitante(Nova(), Solicitante).Situacao);

    [Fact]
    public void F01_ok_e_encerra_com_sucesso()
    {
        var gmud = EmValidacaoExecucao();

        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F01DadosDoEncerramento(gmud).Situacao);
        Assert.Equal(StatusGmud.ValidacaoExecucao, gmud.Status);
    }

    [Fact]
    public void F01_erro_sucesso_com_ressalvas_sem_observacoes()
    {
        var gmud = ProntaParaEncerrar();

        var erro = RegraFalha(() => gmud.EncerrarExecucao(AtorTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.SucessoComRessalvas, " "));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F01").Situacao);
        Assert.Equal(StatusGmud.EmExecucao, gmud.Status);
    }

    [Fact]
    public void F01_erro_sem_resultado()
    {
        var gmud = ProntaParaEncerrar();

        var erro = RegraFalha(() => gmud.EncerrarExecucao(AtorTecnico, DateTime.UtcNow.AddMinutes(1), null, null));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F01").Situacao);
    }

    [Fact]
    public void F02_ok_com_todos_os_passos_registrados() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F02StatusDosPassos(ProntaParaEncerrar()).Situacao);

    [Fact]
    public void F02_erro_com_passo_pendente() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.F02StatusDosPassos(EmExecucao()).Situacao);

    [Fact]
    public void F02_erro_revertida_com_rollback_pendente()
    {
        var gmud = ProntaParaEncerrar();

        var erro = RegraFalha(() => gmud.EncerrarExecucao(AtorTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Revertida, "BGP não subiu."));

        Assert.Equal(SituacaoRegra.Erro, Regra(erro.Regras, "F02").Situacao);
    }

    [Fact]
    public void V01_conta_os_setores_de_acordo()
    {
        var gmud = Enviada(DadosDoisSetores());
        var setorA = gmud.Setores.Single(s => s.DepartamentoId == DepartamentoA);
        gmud.RegistrarValidacao(AtorValidadorA, setorA.Id, StatusValidacao.DeAcordo, null);

        var regra = GmudRegras.V01SetoresDeAcordo(gmud);

        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("1 de 2", regra.Mensagem);
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.V01SetoresDeAcordo(Aprovada()).Situacao);
    }

    [Fact]
    public void C01_conta_os_setores_que_comentaram_a_execucao()
    {
        var gmud = EmValidacaoExecucao(DadosDoisSetores());
        var setorA = gmud.Setores.Single(s => s.DepartamentoId == DepartamentoA);
        gmud.RegistrarAvaliacao(AtorValidadorA, setorA.Id, StatusAvaliacao.SemRessalvas, "Ok");

        var regra = GmudRegras.C01SetoresAvaliaram(gmud);

        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("1 de 2", regra.Mensagem);
    }

    [Fact]
    public void C02_nao_se_aplica_a_gmud_normal() =>
        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.C02AprovacaoEmergencial(EmValidacaoExecucao()).Situacao);

    [Fact]
    public void F03_ok_com_comunicacoes_enviadas() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.F03ComunicacoesEnviadas(ProntaParaEncerrar()).Situacao);

    [Fact]
    public void F03_alerta_nao_impede_o_encerramento()
    {
        var gmud = EmExecucao();

        foreach (var passo in gmud.PassosExecucao)
        {
            gmud.RegistrarStatusPasso(AtorTecnico, passo.Id, StatusPassoGmud.Feito);
        }

        Assert.Equal(SituacaoRegra.Alerta, GmudRegras.F03ComunicacoesEnviadas(gmud).Situacao);

        gmud.EncerrarExecucao(AtorTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

        Assert.Equal(StatusGmud.ValidacaoExecucao, gmud.Status);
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
