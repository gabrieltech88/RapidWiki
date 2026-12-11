using MediatR;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Application.GetAmbientesGmud;

/// <summary>
/// Lista fixa de ambientes que uma GMUD pode afetar, para o formulário.
/// </summary>
public class GetAmbientesGmudHandler : IRequestHandler<GetAmbientesGmudRequest, IReadOnlyList<string>>
{
    public Task<IReadOnlyList<string>> Handle(GetAmbientesGmudRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(AmbientesGmud.Todos);
}
