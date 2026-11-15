using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController(IPlataformaService servico) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>> Listar(
        CancellationToken cancelamento)
    {
        var itens = await servico.ListarAsync(cancelamento);
        return Ok(new RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>
        {
            Data = itens.Select(item => item.ParaResponse()).ToList(),
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> ListarPorId(
        int id, CancellationToken cancelamento)
    {
        var plataforma = await servico.BuscarPorIdAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel> { Data = plataforma.ParaResponse() });
    }
}
