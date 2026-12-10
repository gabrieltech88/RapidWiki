using MediatR;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.GetGmuds;

/// <summary>
/// Todo usuário autenticado consulta todas as GMUDs.
/// </summary>
public class GetGmudsHandler : IRequestHandler<GetGmudsRequest, GetGmudsResult>
{
    private readonly IGmudRepository _gmudRepository;

    public GetGmudsHandler(IGmudRepository gmudRepository)
    {
        _gmudRepository = gmudRepository;
    }

    public Task<GetGmudsResult> Handle(GetGmudsRequest request, CancellationToken cancellationToken) =>
        _gmudRepository.GetPagedAsync(request, cancellationToken);
}
