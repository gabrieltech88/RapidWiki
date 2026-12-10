using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.ConcluirGmud;

public record ConcluirGmudRequest(Guid Id, DateTime? FimReal, ResultadoGmud? Resultado, string? Observacoes) : IRequest<Guid>;
