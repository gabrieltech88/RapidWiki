using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarValidacaoGmud;

public record RegistrarValidacaoGmudRequest(Guid Id, Guid SetorId, StatusValidacao Status, string? Observacao) : IRequest<Guid>;
