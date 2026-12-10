using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.UpdateGmud;

public class UpdateGmudHandler : IRequestHandler<UpdateGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IDepartamentoRepository _departamentoRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IDepartamentoRepository departamentoRepository, IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _departamentoRepository = departamentoRepository;
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(UpdateGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var dados = request.ParaDados();

        await GmudSuporte.ValidarReferenciasAsync(dados, _departamentoRepository, _usuarioRepository, cancellationToken);

        gmud.Atualizar(_currentUser.Id, dados);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
