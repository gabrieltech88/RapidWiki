using MediatR;
using RapidWiki.Application.Common.Dto;

namespace RapidWiki.Application.GetUsuariosGmud;

public record GetUsuariosGmudRequest : IRequest<IReadOnlyList<UsuarioResumoDto>>;
