using MediatR;

namespace RapidWiki.Application.DeleteGmud;

public record DeleteGmudRequest(Guid Id) : IRequest<Guid>;
