using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RapidWiki.Application.Exceptions;
using RapidWiki.Application.Gmuds;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Api.ExceptionHandlers;

/// <summary>
/// Converte as exceções da GMUD: regra em erro (422, com a lista de regras), operação inválida (400)
/// e GMUD inexistente (404).
/// </summary>
public class GmudExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            GmudRegraException regraException => RegraProblem(regraException),
            GmudOperacaoInvalidaException => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Operação não permitida",
                Detail = exception.Message
            },
            GmudNaoEncontradaException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "GMUD não encontrada",
                Detail = exception.Message
            },
            _ => null
        };

        if (problemDetails is null)
            return false;

        problemDetails.Instance = httpContext.Request.Path;
        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static ProblemDetails RegraProblem(GmudRegraException exception)
    {
        var pendencias = exception.Regras.Where(r => r.Bloqueia).Select(r => $"{r.Codigo}: {r.Mensagem}");

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = "A GMUD não atende às regras da etapa",
            Detail = string.Join(" ", pendencias)
        };

        problemDetails.Extensions["regras"] = exception.Regras.Select(GmudRegraDto.De).ToList();

        return problemDetails;
    }
}
