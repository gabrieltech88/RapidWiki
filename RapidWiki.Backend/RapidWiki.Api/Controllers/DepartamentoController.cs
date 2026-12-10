using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RapidWiki.Api.ExceptionHandlers;
using RapidWiki.Application.AdicionarDepartamentoFavorito;
using RapidWiki.Application.Common.Authorization;
using RapidWiki.Application.CreateDepartamento;
using RapidWiki.Application.DeleteDepartamento;
using RapidWiki.Application.GetAllDepartamentos;
using RapidWiki.Application.GetDepartamentosFavoritos;
using RapidWiki.Application.GetDepartamentosParaProcedimento;
using RapidWiki.Application.RemoverDepartamentoFavorito;
using RapidWiki.Application.UpdateDepartamento;


namespace RapidWiki.Api.Controllers;

[ApiController]
[Route("app/v1/departamento")]
public class DepartamentoController : ControllerBase
{
    private readonly ISender _sender;
    public DepartamentoController(ISender sender)
    {
        _sender = sender;
    }

    [Authorize(Roles = $"{Roles.Admin}")]
    [HttpPost("create_departamento")]
    public async Task<IActionResult> CreateDepartamento([FromBody] CreateDepartamentoRequest request)
    {
        var result = await _sender.Send(request);
        return Created(string.Empty, result);
    }

    [Authorize]
    [HttpGet("get_all_departamentos")]
    public async Task<IActionResult> GetAllDepartamentos()
    {
        var request = new GetAllDepartamentosRequest();
        var result = await _sender.Send(request);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("favoritos")]
    public async Task<IActionResult> GetDepartamentosFavoritos(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetDepartamentosFavoritosRequest(), cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPut("{id:guid}/favorito")]
    public async Task<IActionResult> AdicionarDepartamentoFavorito([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var adicionado = await _sender.Send(new AdicionarDepartamentoFavoritoRequest(id), cancellationToken);
        return adicionado ? NoContent() : NotFound();
    }

    [Authorize]
    [HttpDelete("{id:guid}/favorito")]
    public async Task<IActionResult> RemoverDepartamentoFavorito([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new RemoverDepartamentoFavoritoRequest(id), cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = $"{Roles.Admin}")]
    [HttpPut("update_departamento")]
    public async Task<IActionResult> UpdateDepartamento(
        [FromBody] UpdateDepartamentoRequest request)
    {
        var result = await _sender.Send(request);
        return Ok(result);
    }

    [Authorize(Roles = $"{Roles.Admin}")]
    [MapaMentalExceptionFilter]
    [HttpDelete("delete_departamento/{id:guid}")]
    public async Task<IActionResult> DeleteDepartamento([FromRoute] Guid id)
    {
        await _sender.Send(new DeleteDepartamentoRequest(id));
        return NoContent();
    }

    [Authorize(Roles = $"{Roles.Admin}, {Roles.Editor}")]
    [HttpGet("get_departamentos_para_procedimento")]
    public async Task<IActionResult> GetDepartamentosParaProcedimento()
    {
        var result = await _sender.Send(new GetDepartamentosParaProcedimentoRequest());

        return Ok(result);
    }

}
