using MediatR;

namespace RapidWiki.Application.RegistrarComunicacaoGmud;

public record RegistrarComunicacaoGmudRequest(Guid Id, Guid ComunicacaoId, bool Enviada) : IRequest<Guid>;
