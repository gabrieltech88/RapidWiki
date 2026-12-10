using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Application.RegistrarOcorrenciaGmud;

/// <summary>
/// Qualquer usuário registra um problema percebido até 10 dias após a conclusão.
/// </summary>
public class RegistrarOcorrenciaGmudHandler : IRequestHandler<RegistrarOcorrenciaGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IDepartamentoRepository _departamentoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarOcorrenciaGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IDepartamentoRepository departamentoRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _departamentoRepository = departamentoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(RegistrarOcorrenciaGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        if (request.DepartamentoId is { } departamentoId && await _departamentoRepository.GetByIdAsync(departamentoId) is null)
        {
            throw new GmudOperacaoInvalidaException("O setor selecionado não existe mais. Atualize a página.");
        }

        var ocorrencia = gmud.RegistrarOcorrencia(_currentUser.Id, request.Tipo, request.Descricao, request.DepartamentoId, DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();

        return ocorrencia.Id;
    }
}
