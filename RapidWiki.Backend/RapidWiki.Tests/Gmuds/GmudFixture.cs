using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Tests.Gmuds;

/// <summary>
/// Dados fictícios de uma GMUD que passa em todas as regras de envio, e os usuários que agem nela.
/// Cada teste parte daqui e altera só o que quer provar.
/// </summary>
internal static class GmudFixture
{
    public static readonly Guid Solicitante = Guid.Parse("11111111-1111-4111-8111-111111111111");
    public static readonly Guid ResponsavelTecnico = Guid.Parse("22222222-2222-4222-8222-222222222222");
    public static readonly Guid ValidadorA = Guid.Parse("33333333-3333-4333-8333-333333333333");
    public static readonly Guid ValidadorB = Guid.Parse("44444444-4444-4444-8444-444444444444");
    public static readonly Guid Gerente = Guid.Parse("55555555-5555-4555-8555-555555555555");
    public static readonly Guid UsuarioComum = Guid.Parse("66666666-6666-4666-8666-666666666666");
    public static readonly Guid DepartamentoA = Guid.Parse("77777777-7777-4777-8777-777777777777");
    public static readonly Guid DepartamentoB = Guid.Parse("88888888-8888-4888-8888-888888888888");

    /// <summary>Editor vinculado ao setor A: o solicitante não valida a própria GMUD mesmo assim.</summary>
    public static readonly AtorGmud AtorSolicitante = Ator(Solicitante, gestor: true, gerente: false, DepartamentoA);

    /// <summary>Usuário comum vinculado ao setor A.</summary>
    public static readonly AtorGmud AtorTecnico = Ator(ResponsavelTecnico, gestor: false, gerente: false, DepartamentoA);

    public static readonly AtorGmud AtorValidadorA = Ator(ValidadorA, gestor: true, gerente: false, DepartamentoA);
    public static readonly AtorGmud AtorValidadorB = Ator(ValidadorB, gestor: true, gerente: false, DepartamentoB);

    /// <summary>Gerente marcado no cadastro, sem setor impactado.</summary>
    public static readonly AtorGmud AtorGerente = Ator(Gerente, gestor: true, gerente: true);

    /// <summary>Perfil User vinculado ao setor A: não valida.</summary>
    public static readonly AtorGmud AtorComum = Ator(UsuarioComum, gestor: false, gerente: false, DepartamentoA);

    public const string Codigo = "GMUD-2026-0001";

    public static readonly DateTime Inicio = new(2026, 12, 20, 2, 0, 0, DateTimeKind.Utc);

    public static AtorGmud Ator(Guid id, bool gestor, bool gerente, params Guid[] departamentos) =>
        new(id, gestor, gerente, departamentos.ToHashSet());

    public static DadosGmud DadosValidos() => new(
        Titulo: "Troca do roteador do site Centro",
        Tipo: TipoGmud.Normal,
        Prioridade: PrioridadeGmud.Alta,
        OQueSeraFeito: "Substituir o roteador de borda do site Centro.",
        Justificativa: "Equipamento sem suporte do fabricante.",
        RiscoNaoImplementacao: "Falha sem reposição deixa o site Centro sem acesso.",
        ProtocolosIxc: ["123456"],
        AmbientesAfetados: ["INFRAESTRUTURA - POP"],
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
            new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem acesso ao sistema durante a troca.")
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

    /// <summary>Setores A e B, cada um validado por um Editor diferente.</summary>
    public static DadosGmud DadosDoisSetores() => DadosValidos() with
    {
        Setores =
        [
            new DadosSetorImpactado(DepartamentoA, TipoImpacto.Indisponivel, "Sem sistema"),
            new DadosSetorImpactado(DepartamentoB, TipoImpacto.Degradado, "Lentidão")
        ]
    };

    public static DadosGmud DadosEmergencial() => DadosValidos() with { Tipo = TipoGmud.Emergencial };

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
        return gmud;
    }

    /// <summary>Quem responde por cada setor do fixture.</summary>
    public static AtorGmud ValidadorDo(GmudSetorImpactado setor) =>
        setor.DepartamentoId == DepartamentoA ? AtorValidadorA : AtorValidadorB;

    public static void TodosDeAcordo(Gmud gmud)
    {
        foreach (var setor in gmud.Setores.ToList())
        {
            gmud.RegistrarValidacao(ValidadorDo(setor), setor.Id, StatusValidacao.DeAcordo, null);
        }
    }

    public static Gmud EmExecucao(DadosGmud? dados = null)
    {
        var gmud = Aprovada(dados);
        gmud.IniciarExecucao(AtorTecnico, Codigo);
        return gmud;
    }

    /// <summary>
    /// Emergencial iniciada direto do rascunho, sem validação prévia.
    /// </summary>
    public static Gmud EmergencialEmExecucao(DadosGmud? dados = null)
    {
        var gmud = Nova(dados ?? DadosEmergencial());
        gmud.IniciarExecucao(AtorTecnico, Codigo);
        return gmud;
    }

    /// <summary>
    /// Em execução com passos feitos e comunicações enviadas.
    /// </summary>
    public static Gmud ProntaParaEncerrar(DadosGmud? dados = null) => Preparar(EmExecucao(dados));

    public static Gmud Preparar(Gmud gmud)
    {
        foreach (var passo in gmud.PassosExecucao)
        {
            gmud.RegistrarStatusPasso(AtorTecnico, passo.Id, StatusPassoGmud.Feito);
        }

        foreach (var comunicacao in gmud.Comunicacoes)
        {
            gmud.RegistrarEnvioComunicacao(AtorTecnico, comunicacao.Id, true);
        }

        return gmud;
    }

    public static void Encerrar(Gmud gmud) =>
        gmud.EncerrarExecucao(AtorTecnico, DateTime.UtcNow.AddMinutes(1), ResultadoGmud.Sucesso, null);

    public static Gmud EmValidacaoExecucao(DadosGmud? dados = null)
    {
        var gmud = ProntaParaEncerrar(dados);
        Encerrar(gmud);
        return gmud;
    }

    public static void TodosAvaliam(Gmud gmud)
    {
        foreach (var setor in gmud.Setores.ToList())
        {
            gmud.RegistrarAvaliacao(ValidadorDo(setor), setor.Id, StatusAvaliacao.SemRessalvas, "Setor operando normalmente.");
        }
    }

    public static Gmud Concluida(DadosGmud? dados = null)
    {
        var gmud = EmValidacaoExecucao(dados);
        TodosAvaliam(gmud);
        return gmud;
    }

    public static RegraResultado Regra(IEnumerable<RegraResultado> regras, string codigo) =>
        regras.Single(r => r.Codigo == codigo);

    public static GmudRegraException RegraFalha(Action acao) => Assert.Throws<GmudRegraException>(acao);
}
