using RapidWiki.Application.Common.Dto;
using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;
using GmudEntity = RapidWiki.Domain.Entities.Gmud;

namespace RapidWiki.Application.Gmuds;

internal static class GmudMapper
{
    public static GmudDetalheDto ParaDetalhe(GmudEntity gmud, AtorGmud ator) => new()
    {
        Id = gmud.Id,
        Codigo = gmud.Codigo,
        Titulo = gmud.Titulo,
        Tipo = gmud.Tipo,
        Prioridade = gmud.Prioridade,
        Status = gmud.Status,
        Solicitante = Resumo(gmud.Solicitante),
        OQueSeraFeito = gmud.OQueSeraFeito,
        Justificativa = gmud.Justificativa,
        RiscoNaoImplementacao = gmud.RiscoNaoImplementacao,
        ProtocolosIxc = gmud.ProtocolosIxc.ToList(),
        AmbientesAfetados = gmud.AmbientesAfetados.ToList(),
        HaveraIndisponibilidade = gmud.HaveraIndisponibilidade,
        DuracaoIndisponibilidadeMinutos = gmud.DuracaoIndisponibilidadeMinutos,
        ImpactaClientes = gmud.ImpactaClientes,
        QuantidadeClientes = gmud.QuantidadeClientes,
        Risco = gmud.Risco,
        Mitigacao = gmud.Mitigacao,
        InicioPrevisto = gmud.InicioPrevisto,
        FimPrevisto = gmud.FimPrevisto,
        Deadline = gmud.Deadline,
        PontoNaoRetorno = gmud.PontoNaoRetorno,
        PrecisaBackup = gmud.PrecisaBackup,
        BackupResponsavel = gmud.BackupResponsavel,
        BackupEm = gmud.BackupEm,
        CriterioRollback = gmud.CriterioRollback,
        TempoRollbackMinutos = gmud.TempoRollbackMinutos,
        ResponsavelTecnico = ResumoOpcional(gmud.ResponsavelTecnico),
        Aprovador = ResumoOpcional(gmud.Aprovador),
        AprovadoEm = gmud.AprovadoEm,
        ParecerAprovacao = gmud.ParecerAprovacao,
        AprovacaoPendente = gmud.AprovacaoPendente,
        InicioReal = gmud.InicioReal,
        FimReal = gmud.FimReal,
        Resultado = gmud.Resultado,
        ObservacoesEncerramento = gmud.ObservacoesEncerramento,
        ConcluidaEm = gmud.ConcluidaEm,
        OcorrenciasAte = gmud.OcorrenciasAte,
        GmudOrigem = gmud.GmudOrigem is null ? null : Referencia(gmud.GmudOrigem),
        Correcoes = gmud.Correcoes.OrderBy(c => c.CriadoEm).Select(Referencia).ToList(),
        CriadoEm = gmud.CriadoEm,
        AtualizadoEm = gmud.AtualizadoEm,
        Setores = gmud.Setores
            .OrderBy(s => s.Departamento.Nome)
            .Select(s => new GmudSetorDto(
                s.Id,
                new DepartamentoDto { Id = s.Departamento.Id, Nome = s.Departamento.Nome },
                s.TipoImpacto,
                s.Descricao,
                ResumoOpcional(s.Validador),
                s.StatusValidacao,
                s.ObservacaoValidacao,
                s.ValidadoEm,
                ResumoOpcional(s.Avaliador),
                s.StatusAvaliacao,
                s.ComentarioAvaliacao,
                s.AvaliadoEm))
            .ToList(),
        PassosExecucao = gmud.PassosExecucao.Select(Passo).ToList(),
        PassosRollback = gmud.PassosRollback.Select(Passo).ToList(),
        Comunicacoes = gmud.Comunicacoes
            .OrderBy(c => c.Ordem)
            .Select(c => new GmudComunicacaoDto(c.Id, c.Ordem, c.Parte, c.Contato, c.Canal, c.Momento, c.Enviada, c.EnviadaEm, ResumoOpcional(c.EnviadaPor)))
            .ToList(),
        Historico = gmud.Historico
            .OrderBy(h => h.Data)
            .Select(h => new GmudHistoricoDto(h.Id, h.Acao, h.Papel, h.StatusAnterior, h.StatusNovo, h.Comentario, h.Data, Resumo(h.Usuario)))
            .ToList(),
        Ocorrencias = gmud.Ocorrencias
            .OrderBy(o => o.RegistradaEm)
            .Select(o => new GmudOcorrenciaDto(
                o.Id,
                o.Tipo,
                o.Descricao,
                o.Departamento is null ? null : new DepartamentoDto { Id = o.Departamento.Id, Nome = o.Departamento.Nome },
                Resumo(o.RegistradaPor),
                o.RegistradaEm))
            .ToList(),
        RegrasEnvio = GmudRegras.Envio(gmud).Select(GmudRegraDto.De).ToList(),
        RegrasValidacao = gmud.Status == StatusGmud.EmValidacao
            ? GmudRegras.Validacao(gmud).Select(GmudRegraDto.De).ToList()
            : [],
        RegrasEncerramento = gmud.Status == StatusGmud.EmExecucao
            ? GmudRegras.Encerramento(gmud).Select(GmudRegraDto.De).ToList()
            : [],
        RegrasConclusao = gmud.Status is StatusGmud.EmExecucao or StatusGmud.ValidacaoExecucao
            ? GmudRegras.Conclusao(gmud).Select(GmudRegraDto.De).ToList()
            : [],
        Acoes = GmudAcoes.Para(gmud, ator)
    };

    private static GmudReferenciaDto Referencia(GmudEntity gmud) => new(gmud.Id, gmud.Codigo, gmud.Titulo, gmud.Status);

    private static GmudPassoDto Passo(GmudPasso passo) =>
        new(passo.Id, passo.Ordem, passo.Descricao, passo.Responsavel, passo.Status, passo.ExecutadoEm, ResumoOpcional(passo.ExecutadoPor));

    private static UsuarioResumoDto Resumo(Usuario usuario) => new(usuario.Id, usuario.Nome);

    private static UsuarioResumoDto? ResumoOpcional(Usuario? usuario) => usuario is null ? null : Resumo(usuario);
}
