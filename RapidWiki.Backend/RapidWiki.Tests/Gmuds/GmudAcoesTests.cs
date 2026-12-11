using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudAcoesTests
{
    [Fact]
    public void Solicitante_ve_editar_enviar_e_excluir_no_rascunho()
    {
        var acoes = GmudAcoes.Para(Nova(), AtorSolicitante);

        Assert.True(acoes.PodeEditar);
        Assert.True(acoes.PodeEnviar);
        Assert.True(acoes.PodeExcluir);
        Assert.False(acoes.PodeValidar);
    }

    [Fact]
    public void Solicitante_nao_ve_validar_a_propria_gmud() =>
        Assert.False(GmudAcoes.Para(Enviada(), AtorSolicitante).PodeValidar);

    [Fact]
    public void Somente_validador_apontado_ve_validar_enquanto_a_gmud_esta_em_validacao()
    {
        var gmud = Enviada();

        Assert.True(GmudAcoes.Para(gmud, AtorValidadorA).PodeValidar);
        Assert.False(GmudAcoes.Para(gmud, AtorValidadorB).PodeValidar);
        Assert.False(GmudAcoes.Para(gmud, AtorComum).PodeValidar);
        Assert.False(GmudAcoes.Para(Aprovada(), AtorValidadorA).PodeValidar);
    }

    [Fact]
    public void Responsavel_tecnico_ve_iniciar_execucao_mesmo_sem_perfil_gestor() =>
        Assert.True(GmudAcoes.Para(Aprovada(), AtorTecnico).PodeIniciarExecucao);

    [Fact]
    public void Executor_ve_iniciar_execucao_e_validador_nao()
    {
        var gmud = Aprovada();

        Assert.True(GmudAcoes.Para(gmud, AtorExecutor).PodeIniciarExecucao);
        Assert.False(GmudAcoes.Para(gmud, AtorValidadorA).PodeIniciarExecucao);
        Assert.False(GmudAcoes.Para(gmud, AtorComum).PodeIniciarExecucao);
    }

    [Fact]
    public void Validacao_da_execucao_mostra_avaliar_ao_validador()
    {
        var gmud = EmValidacaoExecucao();

        var acoes = GmudAcoes.Para(gmud, AtorValidadorA);

        Assert.True(acoes.PodeAvaliar);
        Assert.False(acoes.PodeEncerrarExecucao);
        Assert.False(GmudAcoes.Para(gmud, AtorTecnico).PodeAvaliar);
    }

    [Fact]
    public void Gmud_concluida_aceita_ocorrencia_de_qualquer_usuario_e_correcao_de_gestor()
    {
        var gmud = Concluida();

        var leitor = GmudAcoes.Para(gmud, Ator(Guid.NewGuid(), gestor: false, gerente: false));
        Assert.True(leitor.PodeRegistrarOcorrencia);
        Assert.False(leitor.PodeCriarCorrecao);
        Assert.True(GmudAcoes.Para(gmud, AtorValidadorA).PodeCriarCorrecao);
    }

    [Fact]
    public void Somente_gerente_ve_aprovar_a_emergencial()
    {
        var gmud = EmergencialEmExecucao();

        Assert.True(GmudAcoes.Para(gmud, AtorGerente).PodeAprovarEmergencial);
        Assert.False(GmudAcoes.Para(gmud, AtorValidadorA).PodeAprovarEmergencial);
        Assert.False(GmudAcoes.Para(EmExecucao(), AtorGerente).PodeAprovarEmergencial);
    }
}
