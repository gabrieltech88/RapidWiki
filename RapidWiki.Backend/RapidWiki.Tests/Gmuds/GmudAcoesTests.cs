using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudAcoesTests
{
    [Fact]
    public void Solicitante_ve_editar_enviar_e_excluir_no_rascunho()
    {
        var acoes = GmudAcoes.Para(Nova(), Solicitante, perfilGestor: true);

        Assert.True(acoes.PodeEditar);
        Assert.True(acoes.PodeEnviar);
        Assert.True(acoes.PodeExcluir);
        Assert.False(acoes.PodeAprovar);
    }

    [Fact]
    public void Solicitante_nao_ve_aprovar_na_propria_gmud()
    {
        var acoes = GmudAcoes.Para(Enviada(), Solicitante, perfilGestor: true);

        Assert.False(acoes.PodeAprovar);
        Assert.False(acoes.PodeDevolverOuReprovar);
    }

    [Fact]
    public void Gestor_ve_aprovar_e_leitor_nao()
    {
        var gmud = Enviada();

        Assert.True(GmudAcoes.Para(gmud, Aprovador, perfilGestor: true).PodeAprovar);
        Assert.False(GmudAcoes.Para(gmud, Aprovador, perfilGestor: false).PodeAprovar);
    }

    [Fact]
    public void Responsavel_tecnico_ve_iniciar_execucao_mesmo_sem_perfil_gestor()
    {
        var acoes = GmudAcoes.Para(Aprovada(), ResponsavelTecnico, perfilGestor: false);

        Assert.True(acoes.PodeIniciarExecucao);
    }

    [Fact]
    public void Validador_ve_iniciar_execucao_e_o_solicitante_nao()
    {
        var gmud = Aprovada();

        Assert.True(GmudAcoes.Para(gmud, ValidadorA, perfilGestor: false).PodeIniciarExecucao);
        Assert.False(GmudAcoes.Para(gmud, Solicitante, perfilGestor: true).PodeIniciarExecucao);
    }

    [Fact]
    public void Validador_ve_somente_o_proprio_setor_enquanto_aguarda_aprovacao()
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

        var acoes = GmudAcoes.Para(gmud, ValidadorA, perfilGestor: false);

        Assert.Equal(gmud.Setores.Single(s => s.ValidadorId == ValidadorA).Id, Assert.Single(acoes.SetoresParaValidar));
        Assert.Empty(GmudAcoes.Para(Aprovada(dados), ValidadorA, perfilGestor: false).SetoresParaValidar);
    }

    [Fact]
    public void Gmud_concluida_aceita_ocorrencia_de_qualquer_usuario_e_correcao_de_gestor()
    {
        var gmud = Concluida();

        var leitor = GmudAcoes.Para(gmud, Guid.NewGuid(), perfilGestor: false);
        Assert.True(leitor.PodeRegistrarOcorrencia);
        Assert.False(leitor.PodeCriarCorrecao);
        Assert.True(GmudAcoes.Para(gmud, Aprovador, perfilGestor: true).PodeCriarCorrecao);
    }

    [Fact]
    public void Emergencial_em_execucao_mostra_aprovacao_posterior()
    {
        var gmud = Nova(DadosValidos() with { Tipo = TipoGmud.Emergencial });
        gmud.IniciarExecucao(ResponsavelTecnico, Codigo);

        var acoes = GmudAcoes.Para(gmud, Aprovador, perfilGestor: true);

        Assert.True(acoes.PodeAprovar);
        Assert.False(acoes.PodeDevolverOuReprovar);
    }
}
