using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public class GmudRegrasEnvioTests
{
    [Fact]
    public void Dados_validos_passam_em_todas_as_regras_de_envio()
    {
        var regras = GmudRegras.Envio(Nova());

        Assert.All(regras, r => Assert.False(r.Bloqueia, $"{r.Codigo}: {r.Mensagem}"));
    }

    [Fact]
    public void E01_ok_com_campos_preenchidos() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E01CamposObrigatorios(Nova()).Situacao);

    [Fact]
    public void E01_erro_sem_justificativa_e_equipamentos()
    {
        var regra = GmudRegras.E01CamposObrigatorios(Nova(DadosValidos() with { Justificativa = " ", EquipamentosAfetados = "" }));

        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("justificativa", regra.Mensagem);
        Assert.Contains("equipamentos", regra.Mensagem);
    }

    [Fact]
    public void E02_ok_com_setores_distintos_e_descritos()
    {
        var dados = DadosValidos() with
        {
            Setores =
            [
                new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema", ValidadorA),
                new DadosSetorImpactado(DepartamentoB, TipoImpacto.SemImpacto, null, ValidadorB)
            ]
        };

        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E02SetoresImpactados(Nova(dados)).Situacao);
    }

    [Fact]
    public void E02_erro_sem_setores() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E02SetoresImpactados(Nova(DadosValidos() with { Setores = [] })).Situacao);

    [Fact]
    public void E02_erro_com_setor_repetido()
    {
        var dados = DadosValidos() with
        {
            Setores =
            [
                new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema", ValidadorA),
                new DadosSetorImpactado(DepartamentoA, TipoImpacto.Degradado, "Lentidão", ValidadorB)
            ]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E02SetoresImpactados(Nova(dados)).Situacao);
    }

    [Fact]
    public void E02_erro_com_setor_degradado_sem_descricao()
    {
        var dados = DadosValidos() with
        {
            Setores = [new DadosSetorImpactado(DepartamentoA, TipoImpacto.Degradado, " ", ValidadorA)]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E02SetoresImpactados(Nova(dados)).Situacao);
    }

    [Fact]
    public void E03_nao_aplicavel_sem_indisponibilidade_nem_clientes()
    {
        var dados = DadosValidos() with { HaveraIndisponibilidade = false, ImpactaClientes = false };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E03IndisponibilidadeEClientes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E03_ok_com_duracao_e_quantidade() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E03IndisponibilidadeEClientes(Nova()).Situacao);

    [Fact]
    public void E03_erro_impacta_clientes_sem_quantidade()
    {
        var dados = DadosValidos() with { QuantidadeClientes = null };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E03IndisponibilidadeEClientes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E03_erro_indisponibilidade_sem_duracao()
    {
        var dados = DadosValidos() with { DuracaoIndisponibilidadeMinutos = 0 };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E03IndisponibilidadeEClientes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E04_ok_com_janela_coerente() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E04Janela(Nova()).Situacao);

    [Fact]
    public void E04_erro_sem_deadline() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E04Janela(Nova(DadosValidos() with { Deadline = null })).Situacao);

    [Fact]
    public void E04_erro_fim_antes_do_inicio()
    {
        var dados = DadosValidos() with { FimPrevisto = Inicio.AddMinutes(-10) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E04Janela(Nova(dados)).Situacao);
    }

    [Fact]
    public void E04_erro_deadline_antes_do_fim()
    {
        var dados = DadosValidos() with { Deadline = Inicio.AddHours(2) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E04Janela(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_ok_com_ponto_de_nao_retorno_e_rollback_cabendo_no_deadline() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E05PontoDeNaoRetorno(Nova()).Situacao);

    [Fact]
    public void E05_nao_aplicavel_sem_ponto_de_nao_retorno_e_risco_medio()
    {
        var dados = DadosValidos() with { PontoNaoRetorno = null };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E05PontoDeNaoRetorno(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_erro_risco_alto_sem_ponto_de_nao_retorno()
    {
        var dados = DadosValidos() with { Risco = NivelRisco.Alto, PontoNaoRetorno = null };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E05PontoDeNaoRetorno(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_erro_rollback_nao_cabe_ate_o_deadline()
    {
        var dados = DadosValidos() with { PontoNaoRetorno = Inicio.AddHours(3.75), TempoRollbackMinutos = 30 };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E05PontoDeNaoRetorno(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_erro_ponto_de_nao_retorno_antes_do_inicio()
    {
        var dados = DadosValidos() with { PontoNaoRetorno = Inicio.AddMinutes(-1) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E05PontoDeNaoRetorno(Nova(dados)).Situacao);
    }

    [Fact]
    public void E06_nao_aplicavel_sem_backup()
    {
        var dados = DadosValidos() with { PrecisaBackup = false };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E06Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E06_ok_com_backup_antes_do_inicio() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E06Backup(Nova()).Situacao);

    [Fact]
    public void E06_erro_backup_depois_da_janela()
    {
        var dados = DadosValidos() with { BackupEm = Inicio.AddDays(1) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E06Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E06_erro_backup_sem_responsavel()
    {
        var dados = DadosValidos() with { BackupResponsavel = "" };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E06Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E07_ok_com_passos_completos() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E07PassosDeExecucao(Nova()).Situacao);

    [Fact]
    public void E07_erro_sem_passos() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E07PassosDeExecucao(Nova(DadosValidos() with { PassosExecucao = [] })).Situacao);

    [Fact]
    public void E07_erro_passo_sem_responsavel()
    {
        var dados = DadosValidos() with { PassosExecucao = [new DadosPasso("Trocar o equipamento", " ")] };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E07PassosDeExecucao(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_ok_risco_medio_com_plano_de_rollback() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E08Rollback(Nova()).Situacao);

    [Fact]
    public void E08_nao_aplicavel_risco_baixo_sem_rollback()
    {
        var dados = DadosValidos() with { Risco = NivelRisco.Baixo, PassosRollback = [], CriterioRollback = null, TempoRollbackMinutos = null };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E08Rollback(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_erro_risco_alto_sem_passos_de_rollback()
    {
        var dados = DadosValidos() with { Risco = NivelRisco.Alto, PassosRollback = [] };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E08Rollback(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_erro_risco_medio_sem_mitigacao()
    {
        var dados = DadosValidos() with { Mitigacao = "" };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E08Rollback(Nova(dados)).Situacao);
    }

    [Fact]
    public void E09_ok_com_responsavel_e_validadores() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E09Pessoas(Nova()).Situacao);

    [Fact]
    public void E09_erro_sem_responsavel_tecnico()
    {
        var dados = DadosValidos() with { ResponsavelTecnicoId = null };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E09Pessoas(Nova(dados)).Situacao);
    }

    [Fact]
    public void E09_erro_setor_sem_validador()
    {
        var dados = DadosValidos() with
        {
            Setores = [new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema", null)]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E09Pessoas(Nova(dados)).Situacao);
    }

    [Fact]
    public void E09_erro_responsavel_tecnico_como_validador()
    {
        var dados = DadosValidos() with
        {
            Setores = [new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema", ResponsavelTecnico)]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E09Pessoas(Nova(dados)).Situacao);
    }

    [Fact]
    public void E10_ok_com_comunicacao_completa() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E10Comunicacoes(Nova()).Situacao);

    [Fact]
    public void E10_nao_aplicavel_sem_clientes_e_sem_comunicacoes()
    {
        var dados = DadosValidos() with { ImpactaClientes = false, Comunicacoes = [] };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E10Comunicacoes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E10_erro_comunicacao_sem_canal()
    {
        var dados = DadosValidos() with
        {
            Comunicacoes = [new DadosComunicacao("Clientes", null, null, MomentoComunicacao.Antes)]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E10Comunicacoes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E10_erro_impacta_clientes_sem_comunicacao()
    {
        var dados = DadosValidos() with { Comunicacoes = [] };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E10Comunicacoes(Nova(dados)).Situacao);
    }
}
