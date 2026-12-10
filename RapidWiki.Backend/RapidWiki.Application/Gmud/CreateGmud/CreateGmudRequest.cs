using MediatR;
using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.CreateGmud;

public record CreateGmudRequest : GmudFormulario, IRequest<Guid>
{
    /// <summary>
    /// GMUD concluída corrigida por esta. Só é aceito na criação.
    /// </summary>
    public Guid? GmudOrigemId { get; init; }
}
