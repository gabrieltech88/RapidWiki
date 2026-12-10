using MediatR;

namespace RapidWiki.Application.MapasMentais;

public sealed record ConsultarMapaMentalParaExportacao(Guid Id, Guid? RevisaoId, long? Versao)
    : IRequest<MapaMentalParaExportacao>;

public sealed record MapaMentalParaExportacao(string Titulo, string Descricao, string Autor,
    IReadOnlyList<string> Departamentos, DocumentoMapaMental Conteudo);

public sealed record ExportarMapaMental(Guid Id, Guid? RevisaoId, long? Versao, string Formato,
    string Papel = "a4", string Orientacao = "auto", string Fundo = "branco")
    : IRequest<ArquivoMapaMental>;

public sealed record ArquivoMapaMental(byte[] Conteudo, string Tipo, string Nome);

public interface IMapaMentalExportService
{
    ArquivoMapaMental Gerar(MapaMentalParaExportacao mapa, ExportarMapaMental opcoes, CancellationToken ct);
}

public sealed class ExportarMapaMentalHandler(ISender sender, IMapaMentalExportService service)
    : IRequestHandler<ExportarMapaMental, ArquivoMapaMental>
{
    public async Task<ArquivoMapaMental> Handle(ExportarMapaMental request, CancellationToken ct)
    {
        if (request.Papel is not ("a4" or "a3" or "ajustado") ||
            request.Orientacao is not ("auto" or "retrato" or "paisagem") ||
            request.Fundo is not ("branco" or "transparente" or "claro" or "escuro") ||
            (request.RevisaoId is not null && request.Versao is null) || request.Versao is <= 0)
            throw MapaMentalException.Invalido("Opções de exportação inválidas.");

        var mapa = await sender.Send(new ConsultarMapaMentalParaExportacao(request.Id, request.RevisaoId, request.Versao), ct);
        return service.Gerar(mapa, request, ct);
    }
}
