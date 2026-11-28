using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Controllers;
using RetroGames.WebApi.Mappers;
using RetroGames.WebApi.Middlewares;
using Xunit;

namespace RetroGames.WebApi.UnitTests;

public class ApiTests
{
    [Fact]
    public void InjecaoRespeitaTemposDeVidaERegistraTodasAsInterfaces()
    {
        var servicos = new ServiceCollection().AddSingleton<IUsuarioAtualService>(new Mock<IUsuarioAtualService>().Object).AddRepositorios("configuracao-de-teste").AddServicosDeNegocio();
        using var provedor = servicos.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        using var primeiro = provedor.CreateScope();
        using var segundo = provedor.CreateScope();
        Assert.Same(primeiro.ServiceProvider.GetRequiredService<RepositoryConfig>(), segundo.ServiceProvider.GetRequiredService<RepositoryConfig>());
        Assert.Same(primeiro.ServiceProvider.GetRequiredService<IRepositorySet>(), primeiro.ServiceProvider.GetRequiredService<IRepositorySet>());
        Assert.NotSame(primeiro.ServiceProvider.GetRequiredService<IRepositorySet>(), segundo.ServiceProvider.GetRequiredService<IRepositorySet>());
        Assert.IsType<PlataformaService>(primeiro.ServiceProvider.GetRequiredService<IPlataformaService>());
        Assert.IsType<JogoService>(primeiro.ServiceProvider.GetRequiredService<IJogoService>());
        Assert.IsType<GeneroService>(primeiro.ServiceProvider.GetRequiredService<IGeneroService>());
        Assert.IsType<CondicaoJogoService>(primeiro.ServiceProvider.GetRequiredService<ICondicaoJogoService>());
    }

    [Fact]
    public async Task PlataformaControllerRetornaEnvelopeEApiModel()
    {
        var servico = new Mock<IPlataformaService>();
        servico.Setup(s => s.ListarAsync(It.IsAny<CancellationToken>())).ReturnsAsync([new Plataforma { Id = 4, Nome = "SNES", Fabricante = "Nintendo", AnoLancamento = 1990 }]);
        var resultado = await new PlataformaController(servico.Object).Listar(TestContext.Current.CancellationToken);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>(Assert.IsType<OkObjectResult>(resultado.Result).Value);
        Assert.Equal(0, envelope.ResponseCode);
        Assert.Null(envelope.ErrorMessage);
        Assert.Equal("Nintendo", Assert.Single(envelope.Data!).Fabricante);
    }

    private static JogoDetalheServiceModel Detalhe() => new()
    {
        Jogo = new Jogo { Id = 2, Nome = "Mario", Descricao = "Jogo de plataforma", IdPlataforma = 4, IdCondicaoJogo = 1, Preco = 50, Estoque = 3, AnoLancamento = 1990 },
        NomePlataforma = "SNES", DescricaoCondicaoJogo = "Novo", Generos = [new Genero { Id = 7, Nome = "Aventura" }],
    };

    [Fact]
    public void MappersSeparamListagemEDetalhe()
    {
        var detalhe = Detalhe();
        Assert.Equal("Aventura", Assert.Single(detalhe.ParaResponse().Generos));
        var resposta = detalhe.ParaDetalheResponse();
        Assert.Equal(7, Assert.Single(resposta.Generos).Id);
        Assert.Equal(4, resposta.IdPlataforma);
        Assert.Equal(1, resposta.IdCondicaoJogo);
        Assert.Equal("Jogo de plataforma", resposta.Descricao);
    }

    [Theory]
    [InlineData(0, 5, 0)]
    [InlineData(20, 5, 4)]
    [InlineData(21, 5, 5)]
    public void PaginaCalculaTotalSemTruncar(int total, int tamanho, int esperado)
        => Assert.Equal(esperado, new PaginaResponseApiModel<int> { TotalItens = total, TamanhoPagina = tamanho }.TotalPaginas);

    [Fact]
    public async Task JogoControllerEncaminhaFiltrosESempreExcluiInativos()
    {
        var servico = new Mock<IJogoService>(MockBehavior.Strict);
        servico.Setup(s => s.ListarAsync(2, 5, "Mario", 4, 7, false, It.IsAny<CancellationToken>())).ReturnsAsync((new List<JogoDetalheServiceModel> { Detalhe() }, 21));
        var request = new ListarJogoRequestApiModel { Pagina = 2, TamanhoPagina = 5, Busca = "Mario", IdPlataforma = 4, IdGenero = 7 };
        var resultado = await new JogoController(servico.Object).Listar(request, TestContext.Current.CancellationToken);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>(Assert.IsType<OkObjectResult>(resultado.Result).Value);
        Assert.Equal(2, envelope.Data!.Pagina);
        Assert.Equal(5, envelope.Data.TotalPaginas);
        Assert.Equal(21, envelope.Data.TotalItens);
        Assert.Single(envelope.Data.Itens);
        servico.VerifyAll();
    }

    [Fact]
    public void RequestTemPadroesDoRoteiro()
    {
        var request = new ListarJogoRequestApiModel();
        Assert.Equal(1, request.Pagina);
        Assert.Equal(12, request.TamanhoPagina);
        Assert.Null(request.IdGenero);
        Assert.Null(request.Busca);
    }

    [Theory]
    [InlineData(100, 404)]
    [InlineData(101, 409)]
    [InlineData(103, 404)]
    [InlineData(1, 500)]
    public async Task HandlerMantemEnvelopeENaoExpoeDetalhesInternos(int codigo, int status)
    {
        var logger = new Mock<ILogger<GlobalExceptionHandler>>();
        var handler = new GlobalExceptionHandler(logger.Object);
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();
        Exception excecao = codigo switch
        {
            100 => new BusinessRuleException(BusinessErrors.PlataformaNaoEncontrada),
            101 => new BusinessRuleException(BusinessErrors.PlataformaNomeDuplicado),
            103 => new BusinessRuleException(BusinessErrors.JogoNaoEncontrado),
            _ => new InvalidOperationException("SQL tb_jogo /caminho/interno"),
        };
        Assert.True(await handler.TryHandleAsync(contexto, excecao, TestContext.Current.CancellationToken));
        Assert.Equal(status, contexto.Response.StatusCode);
        contexto.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(contexto.Response.Body, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(codigo, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("data", out _));
        Assert.DoesNotContain("tb_jogo", json.RootElement.GetRawText());
        if (codigo == 1)
            logger.Verify(l => l.Log(LogLevel.Error, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), excecao,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }
}
