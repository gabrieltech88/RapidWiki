using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using static RapidWiki.Tests.Gmuds.GmudFixture;

namespace RapidWiki.Tests.Gmuds;

public sealed class GmudEnumTests
{
    [Fact]
    public void CriacaoEEdicaoRejeitamTiposPrioridadeRiscoEComunicacaoInvalidos()
    {
        var dados = DadosValidos();
        var comunicacao = dados.Comunicacoes.Single();
        var invalidos = new[]
        {
            dados with { Tipo = (TipoGmud)999 },
            dados with { Prioridade = (PrioridadeGmud)999 },
            dados with { Risco = (NivelRisco)999 },
            dados with { Comunicacoes = [comunicacao with { Canal = (CanalComunicacao)999 }] },
            dados with { Comunicacoes = [comunicacao with { Momento = (MomentoComunicacao)999 }] }
        };

        var gmud = Nova();
        foreach (var invalido in invalidos)
        {
            Assert.Throws<GmudOperacaoInvalidaException>(() => Nova(invalido));
            Assert.Throws<GmudOperacaoInvalidaException>(() => gmud.Atualizar(Solicitante, invalido));
        }
    }

    [Fact]
    public void TransicoesRejeitamEnumsInvalidosAntesDeAlterarEstado()
    {
        var enviada = Enviada();
        var emExecucao = ProntaParaEncerrar();
        var emAvaliacao = EmValidacaoExecucao();
        var concluida = Concluida();

        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            enviada.RegistrarValidacao(AtorValidadorA, (StatusValidacao)999, null));
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            emExecucao.RegistrarStatusPasso(AtorTecnico, emExecucao.PassosExecucao.First().Id, (StatusPassoGmud)999));
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            emExecucao.EncerrarExecucao(AtorTecnico, DateTime.UtcNow, (ResultadoGmud)999, null));
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            emAvaliacao.RegistrarAvaliacao(AtorValidadorA, (StatusAvaliacao)999, "Comentário"));
        Assert.Throws<GmudOperacaoInvalidaException>(() =>
            concluida.RegistrarOcorrencia(UsuarioComum, (TipoOcorrencia)999, "Descrição", null, DateTime.UtcNow));

        Assert.Equal(StatusGmud.EmValidacao, enviada.Status);
        Assert.Equal(StatusGmud.EmExecucao, emExecucao.Status);
        Assert.Equal(StatusGmud.ValidacaoExecucao, emAvaliacao.Status);
        Assert.Empty(concluida.Ocorrencias);
    }
}
