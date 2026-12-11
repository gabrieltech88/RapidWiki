using MediatR;
using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.GetUsuariosGmud;

public record GetUsuariosGmudRequest : IRequest<IReadOnlyList<UsuarioGmudDto>>;
