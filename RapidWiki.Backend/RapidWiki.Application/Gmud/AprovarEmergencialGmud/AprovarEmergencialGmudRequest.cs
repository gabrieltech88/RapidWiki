using MediatR;

namespace RapidWiki.Application.AprovarEmergencialGmud;

public record AprovarEmergencialGmudRequest(Guid Id, string? Parecer) : IRequest<Guid>;
