using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.GetGmuds;

/// <param name="Ambiente">GMUDs que afetam este ambiente da lista fixa.</param>
/// <param name="De">Início do período: GMUDs cuja janela prevista termina a partir desta data.</param>
/// <param name="Ate">Fim do período: GMUDs cuja janela prevista começa até esta data.</param>
public record GetGmudsRequest(
    int Page,
    string? Search,
    StatusGmud? Status,
    TipoGmud? Tipo,
    string? Ambiente,
    DateTime? De,
    DateTime? Ate
) : IRequest<GetGmudsResult>;
