using MediatR;

namespace RapidWiki.Application.GetAmbientesGmud;

public record GetAmbientesGmudRequest : IRequest<IReadOnlyList<string>>;
