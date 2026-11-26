using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class JogoMapper
{
    public static (int Pagina, int TamanhoPagina, string? Busca, int? IdPlataforma, int? IdGenero)
        ParaFiltro(this ListarJogoRequestApiModel request)
        => (request.Pagina, request.TamanhoPagina, request.Busca, request.IdPlataforma, request.IdGenero);

    public static ListarJogoResponseApiModel ParaResponse(this JogoDetalheServiceModel detalhe)
        => new()
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            AnoLancamento = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            NomePlataforma = detalhe.NomePlataforma,
            DescricaoCondicaoJogo = detalhe.DescricaoCondicaoJogo,
            Generos = detalhe.Generos.Select(genero => genero.Nome).ToList(),
        };

    public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(this JogoDetalheServiceModel detalhe)
        => new()
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            AnoLancamento = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            NomePlataforma = detalhe.NomePlataforma,
            DescricaoCondicaoJogo = detalhe.DescricaoCondicaoJogo,
            Descricao = detalhe.Jogo.Descricao,
            IdPlataforma = detalhe.Jogo.IdPlataforma,
            IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
            Generos = detalhe.Generos.Select(genero => genero.ParaResponse()).ToList(),
        };
    public static Jogo ParaModel(this InserirJogoRequestApiModel request)
        => new()
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            IdPlataforma = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo,
        };

    public static Jogo ParaModel(this AlterarJogoRequestApiModel request, int id)
        => new()
        {
            Id = id,
            Nome = request.Nome,
            Descricao = request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            IdPlataforma = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo,
            Ativo = request.Ativo!.Value,
        };

}
