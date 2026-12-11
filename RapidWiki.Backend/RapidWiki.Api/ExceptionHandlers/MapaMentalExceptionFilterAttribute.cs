using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RapidWiki.Application.MapasMentais;

namespace RapidWiki.Api.ExceptionHandlers;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class MapaMentalExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not MapaMentalException falha) return;

        var status = falha.Falha switch
        {
            FalhaMapaMental.Invalido => StatusCodes.Status400BadRequest,
            FalhaMapaMental.Proibido => StatusCodes.Status403Forbidden,
            FalhaMapaMental.NaoEncontrado => StatusCodes.Status404NotFound,
            FalhaMapaMental.Conflito => StatusCodes.Status409Conflict,
            _ => throw new ArgumentOutOfRangeException(nameof(falha))
        };

        context.Result = new ObjectResult(new ProblemDetails { Status = status, Title = falha.Message })
        {
            StatusCode = status
        };
        context.ExceptionHandled = true;
    }
}
