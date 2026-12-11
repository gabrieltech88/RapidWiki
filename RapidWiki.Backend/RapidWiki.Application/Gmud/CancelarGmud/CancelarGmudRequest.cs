using MediatR;

namespace RapidWiki.Application.CancelarGmud;

public record CancelarGmudRequest(Guid Id, string? Motivo) : IRequest<Guid>;
