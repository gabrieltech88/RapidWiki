using Microsoft.EntityFrameworkCore;
using RapidWiki.Application.Common.Dto;
using RapidWiki.Application.GetGmuds;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;
using RapidWiki.Domain.Entities;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Infrastructure.Persistence.Repositories;

public class GmudRepository : IGmudRepository
{
    private const int PageSize = 8;

    private readonly RapidWikiDbContext _context;

    public GmudRepository(RapidWikiDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Gmud gmud, CancellationToken cancellationToken = default)
    {
        await _context.Gmuds.AddAsync(gmud, cancellationToken);
    }

    public Task<Gmud?> GetCompletaAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Gmuds
            .Include(g => g.Solicitante)
            .Include(g => g.ResponsavelTecnico)
            .Include(g => g.Aprovador)
            .Include(g => g.Setores).ThenInclude(s => s.Departamento)
            .Include(g => g.Setores).ThenInclude(s => s.Validador)
            .Include(g => g.Setores).ThenInclude(s => s.Avaliador)
            .Include(g => g.Passos).ThenInclude(p => p.ExecutadoPor)
            .Include(g => g.Comunicacoes).ThenInclude(c => c.EnviadaPor)
            .Include(g => g.Historico).ThenInclude(h => h.Usuario)
            .Include(g => g.Ocorrencias).ThenInclude(o => o.Departamento)
            .Include(g => g.Ocorrencias).ThenInclude(o => o.RegistradaPor)
            .Include(g => g.GmudOrigem)
            .Include(g => g.Correcoes)
            .AsSplitQuery()
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<GetGmudsResult> GetPagedAsync(GetGmudsRequest filtro, CancellationToken cancellationToken = default)
    {
        var page = filtro.Page < 1 ? 1 : filtro.Page;

        var query = _context.Gmuds.AsNoTracking().AsQueryable();

        if (filtro.Status.HasValue)
        {
            query = query.Where(g => g.Status == filtro.Status.Value);
        }

        if (filtro.Tipo.HasValue)
        {
            query = query.Where(g => g.Tipo == filtro.Tipo.Value);
        }

        if (filtro.DepartamentoId.HasValue)
        {
            var departamentoId = filtro.DepartamentoId.Value;
            query = query.Where(g => g.Setores.Any(s => s.DepartamentoId == departamentoId));
        }

        // Período: janelas previstas que se sobrepõem ao intervalo informado.
        if (filtro.De.HasValue)
        {
            var de = ParaUtc(filtro.De.Value);
            query = query.Where(g => (g.FimPrevisto ?? g.InicioPrevisto) >= de);
        }

        if (filtro.Ate.HasValue)
        {
            var ate = ParaUtc(filtro.Ate.Value);
            query = query.Where(g => g.InicioPrevisto <= ate);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Search))
        {
            var termo = filtro.Search.Trim();
            query = query.Where(g => g.Titulo.Contains(termo) || (g.Codigo != null && g.Codigo.Contains(termo)));
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(g => g.AtualizadoEm)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(g => new GmudListItemDto
            {
                Id = g.Id,
                Codigo = g.Codigo,
                Titulo = g.Titulo,
                Tipo = g.Tipo,
                Prioridade = g.Prioridade,
                Status = g.Status,
                Risco = g.Risco,
                InicioPrevisto = g.InicioPrevisto,
                FimPrevisto = g.FimPrevisto,
                ImpactaClientes = g.ImpactaClientes,
                QuantidadeClientes = g.QuantidadeClientes,
                AprovacaoPendente = g.Tipo == TipoGmud.Emergencial
                    && g.AprovadorId == null
                    && (g.Status == StatusGmud.EmExecucao || g.Status == StatusGmud.ValidacaoExecucao),
                Solicitante = new UsuarioResumoDto(g.Solicitante.Id, g.Solicitante.Nome),
                ResponsavelTecnico = g.ResponsavelTecnico == null
                    ? null
                    : new UsuarioResumoDto(g.ResponsavelTecnico.Id, g.ResponsavelTecnico.Nome),
                Setores = g.Setores
                    .OrderBy(s => s.Departamento.Nome)
                    .Select(s => new DepartamentoDto { Id = s.Departamento.Id, Nome = s.Departamento.Nome })
                    .ToList(),
                QuantidadeOcorrencias = g.Ocorrencias.Count,
                AtualizadoEm = g.AtualizadoEm
            })
            .ToListAsync(cancellationToken);

        return new GetGmudsResult
        {
            Items = items,
            Page = page,
            PageSize = PageSize,
            TotalItems = totalItems
        };
    }

    public Task<string?> GetUltimoCodigoAsync(int ano, CancellationToken cancellationToken = default)
    {
        var prefixo = $"GMUD-{ano}-";

        return _context.Gmuds
            .AsNoTracking()
            .Where(g => g.Codigo != null && g.Codigo.StartsWith(prefixo))
            .OrderByDescending(g => g.Codigo)
            .Select(g => g.Codigo)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExisteComDepartamentoAsync(Guid departamentoId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<GmudSetorImpactado>().AnyAsync(s => s.DepartamentoId == departamentoId, cancellationToken)
            || await _context.Set<GmudOcorrencia>().AnyAsync(o => o.DepartamentoId == departamentoId, cancellationToken);
    }

    public void Delete(Gmud gmud)
    {
        _context.Gmuds.Remove(gmud);
    }

    private static DateTime ParaUtc(DateTime data) => data.Kind switch
    {
        DateTimeKind.Local => data.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(data, DateTimeKind.Utc),
        _ => data
    };
}
