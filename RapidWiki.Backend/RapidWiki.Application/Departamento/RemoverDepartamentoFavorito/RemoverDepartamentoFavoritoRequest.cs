using MediatR;

namespace RapidWiki.Application.RemoverDepartamentoFavorito;

public record RemoverDepartamentoFavoritoRequest(Guid DepartamentoId) : IRequest;
