using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarValidacaoGmud;

public record RegistrarValidacaoGmudRequest(Guid Id, StatusValidacao Status, string? Observacao) : IRequest<Guid>;
