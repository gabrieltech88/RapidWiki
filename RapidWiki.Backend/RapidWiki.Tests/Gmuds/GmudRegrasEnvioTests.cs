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
    public void E01_erro_sem_justificativa_riscos_e_ambiente()
    {
        var regra = GmudRegras.E01CamposObrigatorios(Nova(DadosValidos() with
        {
            Justificativa = " ",
            RiscoExecucao = null,
            RiscoNaoImplementacao = "",
            AmbientesAfetados = []
        }));

        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("justificativa", regra.Mensagem);
        Assert.Contains("risco da execução", regra.Mensagem);
        Assert.Contains("risco da não implementação", regra.Mensagem);
        Assert.Contains("ambiente afetado", regra.Mensagem);
    }

    [Fact]
    public void Recursos_necessarios_sao_opcionais_e_guardados_sem_espacos_nas_pontas()
    {
        Assert.All(GmudRegras.Envio(Nova(DadosValidos() with { RecursosNecessarios = null })), r => Assert.False(r.Bloqueia));
        Assert.Equal("Roteador reserva", Nova(DadosValidos() with { RecursosNecessarios = "  Roteador reserva " }).RecursosNecessarios);
    }

    [Fact]
    public void E01_protocolo_ixc_e_opcional() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E01CamposObrigatorios(Nova(DadosValidos() with { ProtocolosIxc = [] })).Situacao);





    [Fact]
    public void E02_ok_com_validador_que_nao_executa() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E02Validadores(Nova()).Situacao);

    [Fact]
    public void E02_erro_sem_validadores() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E02Validadores(Nova(DadosValidos() with { ValidadorIds = [] })).Situacao);

    [Fact]
    public void E02_erro_validador_solicitante_responsavel_tecnico_ou_executor()
    {
        var regra = GmudRegras.E02Validadores(Nova(DadosValidos() with { ValidadorIds = [Solicitante, ResponsavelTecnico, Executor] }));

        Assert.Equal(SituacaoRegra.Erro, regra.Situacao);
        Assert.Contains("solicitante", regra.Mensagem);
        Assert.Contains("responsável técnico", regra.Mensagem);
        Assert.Contains("executor", regra.Mensagem);
    }

    [Fact]
    public void Validador_repetido_e_guardado_uma_vez() =>
        Assert.Single(Nova(DadosValidos() with { ValidadorIds = [ValidadorA, ValidadorA] }).Validadores);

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
    public void E03_erro_duracao_fora_dos_blocos_de_30_minutos()
    {
        var dados = DadosValidos() with { DuracaoIndisponibilidadeMinutos = 45 };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E03IndisponibilidadeEClientes(Nova(dados)).Situacao);
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E03IndisponibilidadeEClientes(Nova(dados with { DuracaoIndisponibilidadeMinutos = 90 })).Situacao);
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
    public void E04_data_alternativa_e_opcional() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E04Janela(Nova(DadosValidos() with { DataAlternativa = null })).Situacao);

    [Fact]
    public void E04_erro_data_alternativa_antes_do_inicio()
    {
        var dados = DadosValidos() with { DataAlternativa = Inicio.AddDays(-1) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E04Janela(Nova(dados)).Situacao);
    }






    [Fact]
    public void E05_nao_aplicavel_sem_backup()
    {
        var dados = DadosValidos() with { PrecisaBackup = false };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E05Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_ok_com_backup_antes_do_inicio() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E05Backup(Nova()).Situacao);

    [Fact]
    public void E05_erro_backup_depois_da_janela()
    {
        var dados = DadosValidos() with { BackupEm = Inicio.AddDays(1) };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E05Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E05_erro_backup_sem_responsavel()
    {
        var dados = DadosValidos() with { BackupResponsavel = "" };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E05Backup(Nova(dados)).Situacao);
    }

    [Fact]
    public void E06_ok_com_passos_completos() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E06PassosDeExecucao(Nova()).Situacao);

    [Fact]
    public void E06_erro_sem_passos() =>
        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E06PassosDeExecucao(Nova(DadosValidos() with { PassosExecucao = [] })).Situacao);

    [Fact]
    public void E06_erro_passo_sem_responsavel()
    {
        var dados = DadosValidos() with { PassosExecucao = [new DadosPasso("Trocar o equipamento", " ")] };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E06PassosDeExecucao(Nova(dados)).Situacao);
    }





    [Fact]
    public void E07_ok_com_responsavel_tecnico() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E07ResponsavelTecnico(Nova()).Situacao);

    [Fact]
    public void E07_erro_sem_responsavel_tecnico()
    {
        var dados = DadosValidos() with { ResponsavelTecnicoId = null };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E07ResponsavelTecnico(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_ok_com_comunicacao_completa() =>
        Assert.Equal(SituacaoRegra.Ok, GmudRegras.E08Comunicacoes(Nova()).Situacao);

    [Fact]
    public void E08_nao_aplicavel_sem_clientes_e_sem_comunicacoes()
    {
        var dados = DadosValidos() with { ImpactaClientes = false, Comunicacoes = [] };

        Assert.Equal(SituacaoRegra.NaoAplicavel, GmudRegras.E08Comunicacoes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_erro_comunicacao_sem_canal()
    {
        var dados = DadosValidos() with
        {
            Comunicacoes = [new DadosComunicacao("Clientes", null, null, MomentoComunicacao.Antes)]
        };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E08Comunicacoes(Nova(dados)).Situacao);
    }

    [Fact]
    public void E08_erro_impacta_clientes_sem_comunicacao()
    {
        var dados = DadosValidos() with { Comunicacoes = [] };

        Assert.Equal(SituacaoRegra.Erro, GmudRegras.E08Comunicacoes(Nova(dados)).Situacao);
    }
}
