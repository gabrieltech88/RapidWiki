using MediatR;
using RapidWiki.Application.Common.Dto;

namespace RapidWiki.Application.GetDepartamentosFavoritos;

public record GetDepartamentosFavoritosRequest : IRequest<IReadOnlyList<DepartamentoDto>>;
