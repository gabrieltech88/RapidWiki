using MediatR;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Application.RegistrarOcorrenciaGmud;

/// <returns>GUID da ocorrência criada.</returns>
public record RegistrarOcorrenciaGmudRequest(Guid Id, TipoOcorrencia Tipo, string? Descricao, Guid? DepartamentoId) : IRequest<Guid>;
