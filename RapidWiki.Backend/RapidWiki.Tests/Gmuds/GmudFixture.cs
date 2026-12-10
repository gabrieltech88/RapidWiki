using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Tests.Gmuds;

/// <summary>
/// Dados fictícios de uma GMUD que passa em todas as regras de envio.
/// Cada teste parte dela e altera só o que quer provar.
/// </summary>
internal static class GmudFixture
{
    public static readonly Guid Solicitante = Guid.Parse("11111111-1111-4111-8111-111111111111");
    public static readonly Guid ResponsavelTecnico = Guid.Parse("22222222-2222-4222-8222-222222222222");
    public static readonly Guid ValidadorA = Guid.Parse("33333333-3333-4333-8333-333333333333");
    public static readonly Guid ValidadorB = Guid.Parse("44444444-4444-4444-8444-444444444444");
    public static readonly Guid Aprovador = Guid.Parse("55555555-5555-4555-8555-555555555555");
    public static readonly Guid OutroAprovador = Guid.Parse("66666666-6666-4666-8666-666666666666");
    public static readonly Guid DepartamentoA = Guid.Parse("77777777-7777-4777-8777-777777777777");
    public static readonly Guid DepartamentoB = Guid.Parse("88888888-8888-4888-8888-888888888888");

    public const string Codigo = "GMUD-2026-0001";

    public static readonly DateTime Inicio = new(2026, 12, 20, 2, 0, 0, DateTimeKind.Utc);

    public static DadosGmud DadosValidos() => new(
        Titulo: "Troca do roteador do site Centro",
        Tipo: TipoGmud.Normal,
        OQueSeraFeito: "Substituir o roteador de borda do site Centro.",
        Justificativa: "Equipamento sem suporte do fabricante.",
        EquipamentosAfetados: "Roteador de borda do site Centro",
        HaveraIndisponibilidade: true,
        DuracaoIndisponibilidadeMinutos: 30,
        ImpactaClientes: true,
        QuantidadeClientes: 120,
        Risco: NivelRisco.Medio,
        Mitigacao: "Execução de madrugada com equipamento reserva no local.",
        InicioPrevisto: Inicio,
        FimPrevisto: Inicio.AddHours(3),
        Deadline: Inicio.AddHours(4),
        PontoNaoRetorno: Inicio.AddHours(2),
        PrecisaBackup: true,
        BackupResponsavel: "Equipe de redes",
        BackupEm: Inicio.AddDays(-1),
        CriterioRollback: "Sessões BGP não restabelecidas em 20 minutos.",
        TempoRollbackMinutos: 30,
        ResponsavelTecnicoId: ResponsavelTecnico,
        Setores:
        [
            new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem acesso ao sistema durante a troca.", ValidadorA)
        ],
        PassosExecucao:
        [
            new DadosPasso("Salvar a configuração atual", "Equipe de redes"),
            new DadosPasso("Instalar o roteador novo", "Equipe de campo")
        ],
        PassosRollback:
        [
            new DadosPasso("Reinstalar o roteador antigo", "Equipe de campo")
        ],
        Comunicacoes:
        [
            new DadosComunicacao("Clientes do site Centro", "Central de atendimento", CanalComunicacao.Email, MomentoComunicacao.Antes)
        ]);

    public static Gmud Nova(DadosGmud? dados = null) => new(Solicitante, dados ?? DadosValidos());

    public static Gmud Enviada(DadosGmud? dados = null)
    {
        var gmud = Nova(dados);
        gmud.Enviar(Solicitante, Codigo);
        return gmud;
    }

    public static Gmud Aprovada(DadosGmud? dados = null)
    {
        var gmud = Enviada(dados);
        TodosDeAcordo(gmud);
        gmud.Aprovar(Aprovador, null);
        return gmud;
    }

    public static void TodosDeAcordo(Gmud gmud)
    {
        foreach (var setor in gmud.Setores)
        {
            gmud.RegistrarValidacao(setor.ValidadorId!.Value, setor.Id, StatusValidacao.DeAcordo, null);
        }
    }

    public static Gmud Concluida(DadosGmud? dados = null)
    {
        var gmud = ProntaParaConcluir(dados);
        gmud.Concluir(ResponsavelTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);
        return gmud;
    }

    public static Gmud EmExecucao(DadosGmud? dados = null)
    {
        var gmud = Aprovada(dados);
        gmud.IniciarExecucao(ResponsavelTecnico, Codigo);
        return gmud;
    }

    /// <summary>
    /// Em execução com passos feitos e comunicações enviadas.
    /// </summary>
    public static Gmud ProntaParaConcluir(DadosGmud? dados = null)
    {
        var gmud = EmExecucao(dados);

        foreach (var passo in gmud.PassosExecucao)
        {
            gmud.RegistrarStatusPasso(ResponsavelTecnico, passo.Id, StatusPassoGmud.Feito);
        }

        foreach (var comunicacao in gmud.Comunicacoes)
        {
            gmud.RegistrarEnvioComunicacao(ResponsavelTecnico, comunicacao.Id, true);
        }

        return gmud;
    }

    public static RegraResultado Regra(IEnumerable<RegraResultado> regras, string codigo) =>
        regras.Single(r => r.Codigo == codigo);

    public static GmudRegraException RegraFalha(Action acao) => Assert.Throws<GmudRegraException>(acao);
}
