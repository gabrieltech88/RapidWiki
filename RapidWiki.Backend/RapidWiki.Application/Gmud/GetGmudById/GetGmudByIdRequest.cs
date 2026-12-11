using MediatR;
using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.GetGmudById;

public record GetGmudByIdRequest(Guid Id) : IRequest<GmudDetalheDto>;
