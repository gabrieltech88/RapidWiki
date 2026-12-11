using MediatR;

namespace RapidWiki.Application.IniciarExecucaoGmud;

public record IniciarExecucaoGmudRequest(Guid Id) : IRequest<Guid>;
