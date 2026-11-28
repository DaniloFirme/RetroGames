using Microsoft.AspNetCore.Authorization;
using RetroGames.WebApi.Configuration;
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
    [AllowAnonymous]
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
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> ListarPorId(
        int id, CancellationToken cancelamento)
    {
        var plataforma = await servico.BuscarPorIdAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel> { Data = plataforma.ParaResponse() });
    }

    [HttpPost]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> Inserir(
        InserirPlataformaRequestApiModel request, CancellationToken cancelamento)
    {
        var criada = await servico.InserirAsync(request.ParaModel(), cancelamento);
        return CreatedAtAction(nameof(ListarPorId), new { id = criada.Id },
            new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel> { Data = criada.ParaResponse() });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> Alterar(
        int id, AlterarPlataformaRequestApiModel request, CancellationToken cancelamento)
    {
        await servico.AlterarAsync(request.ParaModel(id), cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel> { Data = (await servico.BuscarPorIdAsync(id, cancelamento)).ParaResponse() });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Excluir(int id, CancellationToken cancelamento)
    {
        await servico.ExcluirAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel());
    }
}
