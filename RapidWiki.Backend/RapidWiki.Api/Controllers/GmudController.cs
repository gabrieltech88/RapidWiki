using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RapidWiki.Application.CancelarGmud;
using RapidWiki.Application.Common.Authorization;
using RapidWiki.Application.ConcluirGmud;
using RapidWiki.Application.CreateGmud;
using RapidWiki.Application.DecidirGmud;
using RapidWiki.Application.DeleteGmud;
using RapidWiki.Application.EnviarGmud;
using RapidWiki.Application.GetGmudById;
using RapidWiki.Application.GetGmuds;
using RapidWiki.Application.GetUsuariosGmud;
using RapidWiki.Application.IniciarExecucaoGmud;
using RapidWiki.Application.RegistrarComunicacaoGmud;
using RapidWiki.Application.RegistrarOcorrenciaGmud;
using RapidWiki.Application.RegistrarPassoGmud;
using RapidWiki.Application.RegistrarValidacaoGmud;
using RapidWiki.Application.UpdateGmud;
using RapidWiki.Domain.Enums;

namespace RapidWiki.Api.Controllers;

/// <summary>
/// GMUD (gestão de mudanças). Criar, editar e decidir exigem Editor ou Admin. Validação, execução e ocorrências
/// ficam abertas a qualquer sessão: o vínculo com a GMUD e os prazos são conferidos pelo domínio.
/// </summary>
[ApiController]
[Route("app/v1/gmud")]
public class GmudController : ControllerBase
{
    private const string Gestores = $"{Roles.Admin}, {Roles.Editor}";

    private readonly ISender _sender;

    public GmudController(ISender sender)
    {
        _sender = sender;
    }

    [Authorize]
    [HttpGet("get_gmuds")]
    public async Task<IActionResult> GetGmuds([FromQuery] GetGmudsRequest request)
    {
        return Ok(await _sender.Send(request));
    }

    [Authorize]
    [HttpGet("get_gmud_by_id/{id:guid}")]
    public async Task<IActionResult> GetGmudById(Guid id)
    {
        return Ok(await _sender.Send(new GetGmudByIdRequest(id)));
    }

    [Authorize(Roles = Gestores)]
    [HttpGet("get_usuarios")]
    public async Task<IActionResult> GetUsuarios()
    {
        return Ok(await _sender.Send(new GetUsuariosGmudRequest()));
    }

    [Authorize(Roles = Gestores)]
    [HttpPost("create_gmud")]
    public async Task<IActionResult> CreateGmud([FromBody] CreateGmudRequest request)
    {
        var id = await _sender.Send(request);
        return Created(string.Empty, id);
    }

    [Authorize(Roles = Gestores)]
    [HttpPut("update_gmud")]
    public async Task<IActionResult> UpdateGmud([FromBody] UpdateGmudRequest request)
    {
        return Ok(await _sender.Send(request));
    }

    [Authorize(Roles = Gestores)]
    [HttpDelete("delete_gmud/{id:guid}")]
    public async Task<IActionResult> DeleteGmud(Guid id)
    {
        await _sender.Send(new DeleteGmudRequest(id));
        return NoContent();
    }

    [Authorize(Roles = Gestores)]
    [HttpPost("{id:guid}/enviar")]
    public async Task<IActionResult> Enviar(Guid id)
    {
        await _sender.Send(new EnviarGmudRequest(id));
        return NoContent();
    }

    [Authorize(Roles = Gestores)]
    [HttpPost("{id:guid}/aprovar")]
    public Task<IActionResult> Aprovar(Guid id, [FromBody] ParecerBody body) => Decidir(id, DecisaoGmud.Aprovar, body);

    [Authorize(Roles = Gestores)]
    [HttpPost("{id:guid}/devolver")]
    public Task<IActionResult> Devolver(Guid id, [FromBody] ParecerBody body) => Decidir(id, DecisaoGmud.Devolver, body);

    [Authorize(Roles = Gestores)]
    [HttpPost("{id:guid}/reprovar")]
    public Task<IActionResult> Reprovar(Guid id, [FromBody] ParecerBody body) => Decidir(id, DecisaoGmud.Reprovar, body);

    [Authorize(Roles = Gestores)]
    [HttpPost("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, [FromBody] MotivoBody body)
    {
        await _sender.Send(new CancelarGmudRequest(id, body.Motivo));
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:guid}/iniciar_execucao")]
    public async Task<IActionResult> IniciarExecucao(Guid id)
    {
        await _sender.Send(new IniciarExecucaoGmudRequest(id));
        return NoContent();
    }

    [Authorize]
    [HttpPut("{id:guid}/passos/{passoId:guid}")]
    public async Task<IActionResult> RegistrarPasso(Guid id, Guid passoId, [FromBody] StatusPassoBody body)
    {
        await _sender.Send(new RegistrarPassoGmudRequest(id, passoId, body.Status));
        return NoContent();
    }

    [Authorize]
    [HttpPut("{id:guid}/comunicacoes/{comunicacaoId:guid}")]
    public async Task<IActionResult> RegistrarComunicacao(Guid id, Guid comunicacaoId, [FromBody] ComunicacaoBody body)
    {
        await _sender.Send(new RegistrarComunicacaoGmudRequest(id, comunicacaoId, body.Enviada));
        return NoContent();
    }

    [Authorize]
    [HttpPut("{id:guid}/setores/{setorId:guid}/validacao")]
    public async Task<IActionResult> RegistrarValidacao(Guid id, Guid setorId, [FromBody] ValidacaoBody body)
    {
        await _sender.Send(new RegistrarValidacaoGmudRequest(id, setorId, body.Status, body.Observacao));
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:guid}/concluir")]
    public async Task<IActionResult> Concluir(Guid id, [FromBody] ConclusaoBody body)
    {
        await _sender.Send(new ConcluirGmudRequest(id, body.FimReal, body.Resultado, body.Observacoes));
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:guid}/ocorrencias")]
    public async Task<IActionResult> RegistrarOcorrencia(Guid id, [FromBody] OcorrenciaBody body)
    {
        var ocorrenciaId = await _sender.Send(new RegistrarOcorrenciaGmudRequest(id, body.Tipo, body.Descricao, body.DepartamentoId));
        return Created(string.Empty, ocorrenciaId);
    }

    private async Task<IActionResult> Decidir(Guid id, DecisaoGmud decisao, ParecerBody body)
    {
        await _sender.Send(new DecidirGmudRequest(id, decisao, body.Parecer));
        return NoContent();
    }

    public record ParecerBody(string? Parecer);

    public record MotivoBody(string? Motivo);

    public record StatusPassoBody(StatusPassoGmud Status);

    public record ComunicacaoBody(bool Enviada);

    public record ValidacaoBody(StatusValidacao Status, string? Observacao);

    public record OcorrenciaBody(TipoOcorrencia Tipo, string? Descricao, Guid? DepartamentoId);

    public record ConclusaoBody(DateTime? FimReal, ResultadoGmud? Resultado, string? Observacoes);
}
