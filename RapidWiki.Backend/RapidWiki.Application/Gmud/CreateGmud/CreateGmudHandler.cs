using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;
using GmudEntity = RapidWiki.Domain.Entities.Gmud;

namespace RapidWiki.Application.CreateGmud;

public class CreateGmudHandler : IRequestHandler<CreateGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IDepartamentoRepository _departamentoRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IDepartamentoRepository departamentoRepository, IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _departamentoRepository = departamentoRepository;
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateGmudRequest request, CancellationToken cancellationToken)
    {
        var dados = request.ParaDados();

        await GmudSuporte.ValidarReferenciasAsync(dados, _departamentoRepository, _usuarioRepository, cancellationToken);

        var origem = request.GmudOrigemId is { } origemId
            ? await GmudSuporte.CarregarAsync(_gmudRepository, origemId, cancellationToken)
            : null;

        var gmud = new GmudEntity(_currentUser.Id, dados, origem);

        await _gmudRepository.AddAsync(gmud, cancellationToken);
        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
