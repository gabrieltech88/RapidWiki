using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarAvaliacaoGmud;

public record RegistrarAvaliacaoGmudRequest(Guid Id, StatusAvaliacao Status, string? Comentario) : IRequest<Guid>;
