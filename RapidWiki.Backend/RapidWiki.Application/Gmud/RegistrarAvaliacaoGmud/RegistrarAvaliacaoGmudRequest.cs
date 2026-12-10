using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarAvaliacaoGmud;

public record RegistrarAvaliacaoGmudRequest(Guid Id, Guid SetorId, StatusAvaliacao Status, string? Comentario) : IRequest<Guid>;
