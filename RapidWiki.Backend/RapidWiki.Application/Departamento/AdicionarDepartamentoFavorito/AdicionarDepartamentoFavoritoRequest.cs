using MediatR;

namespace RapidWiki.Application.AdicionarDepartamentoFavorito;

public record AdicionarDepartamentoFavoritoRequest(Guid DepartamentoId) : IRequest<bool>;
