using MediatR;

namespace RapidWiki.Application.DecidirGmud;

public enum DecisaoGmud
{
    Aprovar,
    Devolver,
    Reprovar
}

public record DecidirGmudRequest(Guid Id, DecisaoGmud Decisao, string? Parecer) : IRequest<Guid>;
