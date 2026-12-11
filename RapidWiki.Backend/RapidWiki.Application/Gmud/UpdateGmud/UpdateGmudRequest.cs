using MediatR;
using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.UpdateGmud;

public record UpdateGmudRequest : GmudFormulario, IRequest<Guid>
{
    public Guid Id { get; init; }
}
