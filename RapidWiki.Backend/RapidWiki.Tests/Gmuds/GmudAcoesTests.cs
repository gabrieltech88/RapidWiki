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
        Assert.Empty(acoes.SetoresParaValidar);
    }

    [Fact]
    public void Solicitante_nao_ve_validar_a_propria_gmud_mesmo_vinculado_ao_setor() =>
        Assert.Empty(GmudAcoes.Para(Enviada(), AtorSolicitante).SetoresParaValidar);

    [Fact]
    public void Editor_ve_somente_os_setores_aos_quais_esta_vinculado()
    {
        var gmud = Enviada(DadosDoisSetores());

        var acoes = GmudAcoes.Para(gmud, AtorValidadorA);

        Assert.Equal(gmud.Setores.Single(s => s.DepartamentoId == DepartamentoA).Id, Assert.Single(acoes.SetoresParaValidar));
        Assert.Empty(GmudAcoes.Para(gmud, AtorComum).SetoresParaValidar);
        Assert.Empty(GmudAcoes.Para(Aprovada(DadosDoisSetores()), AtorValidadorA).SetoresParaValidar);
    }

    [Fact]
    public void Responsavel_tecnico_ve_iniciar_execucao_mesmo_sem_perfil_gestor() =>
        Assert.True(GmudAcoes.Para(Aprovada(), AtorTecnico).PodeIniciarExecucao);

    [Fact]
    public void Quem_responde_pelo_setor_ve_iniciar_execucao_e_quem_nao_responde_nao()
    {
        var gmud = Aprovada();

        Assert.True(GmudAcoes.Para(gmud, AtorValidadorA).PodeIniciarExecucao);
        Assert.False(GmudAcoes.Para(gmud, AtorValidadorB).PodeIniciarExecucao);
        Assert.False(GmudAcoes.Para(gmud, AtorComum).PodeIniciarExecucao);
    }

    [Fact]
    public void Validacao_da_execucao_mostra_os_setores_para_avaliar()
    {
        var gmud = EmValidacaoExecucao();

        var acoes = GmudAcoes.Para(gmud, AtorValidadorA);

        Assert.Equal(gmud.Setores.Single().Id, Assert.Single(acoes.SetoresParaAvaliar));
        Assert.False(acoes.PodeEncerrarExecucao);
        Assert.Empty(GmudAcoes.Para(gmud, AtorTecnico).SetoresParaAvaliar);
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
