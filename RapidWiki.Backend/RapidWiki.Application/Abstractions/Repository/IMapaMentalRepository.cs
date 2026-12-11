using RapidWiki.Application.MapasMentais;
using RapidWiki.Domain.Entities;

namespace RapidWiki.Application.Interfaces;

public interface IMapaMentalRepository
{
    Task<MapaMental?> ConsultarPublicadoAsync(Guid id, Guid? usuarioId, CancellationToken ct);
    Task<MapaMental?> ConsultarParaEdicaoAsync(Guid id, CancellationToken ct);
    Task<PaginaMapasMentais> ListarAsync(ListarMapasMentais filtro, Guid? usuarioId, CancellationToken ct);
    Task<IReadOnlyList<Departamento>> ObterDepartamentosAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<HashSet<Guid>> ObterDepartamentosDoUsuarioAsync(Guid usuarioId, CancellationToken ct);
    Task<HashSet<Guid>> ObterProcedimentosPublicadosAcessiveisAsync(Guid? usuarioId,
        IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task AdicionarAsync(MapaMental mapa, CancellationToken ct);
    void Excluir(MapaMental mapa);
    Task SalvarAsync(CancellationToken ct);
    Task<LeituraColaborativa?> LerSalaAsync(Guid mapaId, Guid? usuarioId, CancellationToken ct);
    Task<EditorColaborativo?> ObterEditorAsync(Guid usuarioId, CancellationToken ct);
    Task<MapaMentalOperacao?> ObterOperacaoAsync(Guid mapa, Guid revisao, Guid operacao, CancellationToken ct);
    void RegistrarOperacao(MapaMentalOperacao operacao);
}
