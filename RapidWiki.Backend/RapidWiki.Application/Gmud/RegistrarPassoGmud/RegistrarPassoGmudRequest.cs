using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarPassoGmud;

public record RegistrarPassoGmudRequest(Guid Id, Guid PassoId, StatusPassoGmud Status) : IRequest<Guid>;
