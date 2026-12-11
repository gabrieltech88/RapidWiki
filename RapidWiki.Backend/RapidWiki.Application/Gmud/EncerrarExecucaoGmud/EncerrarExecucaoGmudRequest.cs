using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.EncerrarExecucaoGmud;

public record EncerrarExecucaoGmudRequest(Guid Id, DateTime? FimReal, ResultadoGmud? Resultado, string? Observacoes) : IRequest<Guid>;
