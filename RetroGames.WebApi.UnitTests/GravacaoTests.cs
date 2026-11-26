using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;
using RetroGames.WebApi.Mappers;
using Xunit;

namespace RetroGames.WebApi.UnitTests;

public class GravacaoTests
{
    [Theory]
    [InlineData("", 1990)]
    [InlineData("   ", 1990)]
    [InlineData("NES", 1969)]
    [InlineData("NES", 2101)]
    public void PlataformaInvalida(string nome, int ano)
    {
        var resultado = new InserirPlataformaRequestValidator().Validate(new InserirPlataformaRequestApiModel { Nome = nome, Fabricante = "Nintendo", AnoLancamento = ano });
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void PlataformaValidaEIdSomenteDaRota()
    {
        var request = new AlterarPlataformaRequestApiModel { Nome = "NES", Fabricante = "Nintendo", AnoLancamento = 1983 };
        Assert.True(new AlterarPlataformaRequestValidator().Validate(request).IsValid);
        Assert.Equal(7, request.ParaModel(7).Id);
        Assert.Null(request.GetType().GetProperty("Id"));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(10, -1)]
    public void ValoresInvalidos(decimal preco, int estoque)
    {
        var request = new InserirJogoRequestApiModel { Nome = "Mario", AnoLancamento = 1990, Preco = preco, Estoque = estoque, IdPlataforma = 1, IdCondicaoJogo = 1, IdsGeneros = [1] };
        Assert.False(new InserirJogoRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void GenerosObrigatoriosEAtivoSomenteNaAlteracao()
    {
        var request = new InserirJogoRequestApiModel { Nome = "Mario", AnoLancamento = 1990, Preco = 10, IdPlataforma = 1, IdCondicaoJogo = 1 };
        Assert.False(new InserirJogoRequestValidator().Validate(request).IsValid);
        request.IdsGeneros = [1];
        Assert.True(new InserirJogoRequestValidator().Validate(request).IsValid);
        Assert.Null(request.GetType().GetProperty("Ativo"));
        Assert.True(new AlterarJogoRequestApiModel { Ativo = true }.ParaModel(7).Ativo);
        Assert.False(new AlterarJogoRequestApiModel { Ativo = false }.ParaModel(7).Ativo);
        Assert.Contains(new AlterarJogoRequestValidator().Validate(new AlterarJogoRequestApiModel()).Errors, erro => erro.PropertyName == "Ativo");
    }
}
