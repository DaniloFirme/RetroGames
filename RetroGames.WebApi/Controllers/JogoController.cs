using Microsoft.AspNetCore.Authorization;
using RetroGames.WebApi.Configuration;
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
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar(
        [FromQuery] ListarJogoRequestApiModel request, CancellationToken cancelamento)
    {
        var filtro = request.ParaFiltro();
        var (jogos, total) = await servico.ListarAsync(filtro.Pagina, filtro.TamanhoPagina,
            filtro.Busca, filtro.IdPlataforma, filtro.IdGenero, incluirInativos: request.IncluirInativos, cancelamento: cancelamento);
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
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(
        int id, CancellationToken cancelamento)
    {
        var jogo = await servico.BuscarPorIdAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = jogo.ParaDetalheResponse() });
    }

    [HttpPost]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Inserir(
        InserirJogoRequestApiModel request, CancellationToken cancelamento)
    {
        var criada = await servico.InserirAsync(request.ParaModel(), request.IdsGeneros, cancelamento);
        return CreatedAtAction(nameof(ListarPorId), new { id = criada.Id },
            new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = (await servico.BuscarPorIdAsync(criada.Id, cancelamento)).ParaDetalheResponse() });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Alterar(
        int id, AlterarJogoRequestApiModel request, CancellationToken cancelamento)
    {
        await servico.AlterarAsync(request.ParaModel(id), request.IdsGeneros, cancelamento);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = (await servico.BuscarPorIdAsync(id, cancelamento)).ParaDetalheResponse() });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Excluir(int id, CancellationToken cancelamento)
    {
        await servico.DesativarAsync(id, cancelamento);
        return Ok(new RetroGamesResponseApiModel());
    }
}
