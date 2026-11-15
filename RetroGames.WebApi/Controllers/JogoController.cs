using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController(IJogoService servico) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar(
        [FromQuery] ListarJogoRequestApiModel request, CancellationToken cancelamento)
    {
        var filtro = request.ParaFiltro();
        var (jogos, total) = await servico.ListarAsync(filtro.Pagina, filtro.TamanhoPagina,
            filtro.Busca, filtro.IdPlataforma, filtro.IdGenero, incluirInativos: false, cancelamento: cancelamento);
        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>
        {
            Data = new()
            {
                Itens = jogos.Select(jogo => jogo.ParaResponse()).ToList(),
                Pagina = filtro.Pagina,
                TamanhoPagina = filtro.TamanhoPagina,
                TotalItens = total,
            },
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(
        int id, CancellationToken cancelamento)
    {
        var jogo = await servico.BuscarPorIdAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = jogo.ParaDetalheResponse() });
    }
}
