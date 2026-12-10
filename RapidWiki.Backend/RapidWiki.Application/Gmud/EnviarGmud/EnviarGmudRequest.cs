using MediatR;

namespace RapidWiki.Application.EnviarGmud;

public record EnviarGmudRequest(Guid Id) : IRequest<Guid>;
