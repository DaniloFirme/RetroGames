using System.Net;
using System.Transactions;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using Xunit;

namespace RetroGames.WebApi.UnitTests;

public class ServicesTests
{
    private readonly Mock<IPlataformaRepository> plataformas = new();
    private readonly Mock<IJogoRepository> jogos = new();
    private readonly Mock<IJogoGeneroRepository> vinculos = new();
    private readonly Mock<IGeneroRepository> generos = new();
    private readonly Mock<ICondicaoJogoRepository> condicoes = new();
    private IRepositorySet Repositorios => new RepositorySet(plataformas.Object, jogos.Object,
        vinculos.Object, generos.Object, condicoes.Object, new Mock<IUsuarioRepository>().Object);

    public ServicesTests()
    {
        plataformas.Setup(r => r.BuscarPorIdAsync(1, TestContext.Current.CancellationToken)).ReturnsAsync(new Plataforma { Id = 1, Nome = "SNES" });
        plataformas.Setup(r => r.ListarAsync(TestContext.Current.CancellationToken)).ReturnsAsync([new Plataforma { Id = 1, Nome = "SNES" }]);
        generos.Setup(r => r.ListarAsync(TestContext.Current.CancellationToken)).ReturnsAsync([new Genero { Id = 1, Nome = "Aventura" }]);
        condicoes.Setup(r => r.ListarAsync(TestContext.Current.CancellationToken)).ReturnsAsync([new CondicaoJogo { Id = 1, Descricao = "Novo" }]);
    }

    private static Jogo NovoJogo(int id = 1) => new()
    {
        Id = id, Nome = "  Mario  ", IdPlataforma = 1, IdCondicaoJogo = 1,
        AnoLancamento = 1990, Preco = 100, Estoque = 2,
    };

    [Fact]
    public void CatalogoMantemCodigosMensagensEStatus()
    {
        var erros = new[] { BusinessErrors.PlataformaNaoEncontrada, BusinessErrors.PlataformaNomeDuplicado,
            BusinessErrors.PlataformaPossuiJogos, BusinessErrors.JogoNaoEncontrado,
            BusinessErrors.CondicaoNaoEncontrada, BusinessErrors.GeneroNaoEncontrado };
        Assert.Equal(Enumerable.Range(100, 6), erros.Select(e => e.Code));
        foreach (var erro in erros)
        {
            var excecao = new BusinessRuleException(erro);
            Assert.Equal(erro, excecao.Erro);
            Assert.Equal(erro.Message, excecao.Message);
            Assert.Equal(erro.Code is 101 or 102 ? HttpStatusCode.Conflict : HttpStatusCode.NotFound, erro.Status);
        }
    }

    [Fact]
    public async Task PlataformaInserirNormalizaNomeEDevolveId()
    {
        plataformas.Setup(r => r.InserirAsync(It.IsAny<Plataforma>(), TestContext.Current.CancellationToken)).ReturnsAsync(7);
        var resultado = await new PlataformaService(Repositorios).InserirAsync(new Plataforma { Nome = "  NES  " }, TestContext.Current.CancellationToken);
        Assert.Equal(7, resultado.Id);
        Assert.Equal("NES", resultado.Nome);
    }

    [Fact]
    public async Task PlataformaAlterarIgnoraProprioIdNaDuplicidade()
    {
        await new PlataformaService(Repositorios).AlterarAsync(new Plataforma { Id = 1, Nome = " SNES " }, TestContext.Current.CancellationToken);
        plataformas.Verify(r => r.ExisteComNomeAsync("SNES", 1, TestContext.Current.CancellationToken), Times.Once);
        plataformas.Verify(r => r.AlterarAsync(It.IsAny<Plataforma>(), TestContext.Current.CancellationToken), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PlataformaTraduzDuplicidadeConcorrente(bool alterar)
    {
        var duplicidade = new RegistroDuplicadoException(new Exception("Duplicado"));
        plataformas.Setup(r => r.InserirAsync(It.IsAny<Plataforma>(), TestContext.Current.CancellationToken)).ThrowsAsync(duplicidade);
        plataformas.Setup(r => r.AlterarAsync(It.IsAny<Plataforma>(), TestContext.Current.CancellationToken)).ThrowsAsync(duplicidade);
        var servico = new PlataformaService(Repositorios);
        var plataforma = new Plataforma { Id = 1, Nome = "SNES" };
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(async () =>
        {
            if (alterar) await servico.AlterarAsync(plataforma, TestContext.Current.CancellationToken);
            else await servico.InserirAsync(plataforma, TestContext.Current.CancellationToken);
        });
        Assert.Equal(101, erro.Erro.Code);
        Assert.Same(duplicidade, erro.InnerException);
    }

    [Fact]
    public async Task PlataformaDuplicadaNaoGrava()
    {
        plataformas.Setup(r => r.ExisteComNomeAsync("SNES", null, TestContext.Current.CancellationToken)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            new PlataformaService(Repositorios).InserirAsync(new Plataforma { Nome = "SNES" }, TestContext.Current.CancellationToken));
        Assert.Equal(101, erro.Erro.Code);
        plataformas.Verify(r => r.InserirAsync(It.IsAny<Plataforma>(), TestContext.Current.CancellationToken), Times.Never);
    }

    [Theory]
    [InlineData(99, 100)]
    [InlineData(1, 102)]
    public async Task PlataformaExcluirProtegeReferencias(int id, int codigo)
    {
        plataformas.Setup(r => r.PossuiJogosAsync(1, TestContext.Current.CancellationToken)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => new PlataformaService(Repositorios).ExcluirAsync(id, TestContext.Current.CancellationToken));
        Assert.Equal(codigo, erro.Erro.Code);
        plataformas.Verify(r => r.ExcluirAsync(It.IsAny<int>(), TestContext.Current.CancellationToken), Times.Never);
    }

    [Fact]
    public async Task PlataformaSemJogosPodeSerExcluida()
    {
        await new PlataformaService(Repositorios).ExcluirAsync(1, TestContext.Current.CancellationToken);
        plataformas.Verify(r => r.ExcluirAsync(1, TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task ListasDelegamAosRepositoriosCorrespondentes()
    {
        Assert.Single(await new PlataformaService(Repositorios).ListarAsync(TestContext.Current.CancellationToken));
        Assert.Single(await new GeneroService(Repositorios).ListarAsync(TestContext.Current.CancellationToken));
        Assert.Single(await new CondicaoJogoService(Repositorios).ListarAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(99, 1, 1, 100)]
    [InlineData(1, 99, 1, 104)]
    [InlineData(1, 1, 99, 105)]
    [InlineData(1, 1, 0, 105)]
    public async Task JogoReferenciaInvalidaNaoGrava(int plataforma, int condicao, int genero, int codigo)
    {
        var jogo = NovoJogo();
        jogo.IdPlataforma = plataforma;
        jogo.IdCondicaoJogo = condicao;
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object).InserirAsync(jogo, genero == 0 ? [] : [genero], TestContext.Current.CancellationToken));
        Assert.Equal(codigo, erro.Erro.Code);
        jogos.Verify(r => r.InserirAsync(It.IsAny<Jogo>(), TestContext.Current.CancellationToken), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(20)]
    public async Task CatalogoCompoeDetalhesSemConsultasPorJogo(int quantidade)
    {
        var pagina = Enumerable.Range(1, quantidade).Select(NovoJogo).ToList();
        jogos.Setup(r => r.ListarAsync(2, 20, "Mario", 1, null, false, TestContext.Current.CancellationToken)).ReturnsAsync((pagina, 40));
        vinculos.Setup(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyList<int>>(), TestContext.Current.CancellationToken))
            .ReturnsAsync(pagina.Select(j => new JogoGenero { IdJogo = j.Id, IdGenero = 1 }).ToList());
        var resultado = await new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object).ListarAsync(2, 20, "Mario", 1, cancelamento: TestContext.Current.CancellationToken);
        Assert.Equal(40, resultado.Total);
        Assert.Equal(quantidade, resultado.Jogos.Count);
        Assert.All(resultado.Jogos, detalhe =>
        {
            Assert.Equal("SNES", detalhe.NomePlataforma);
            Assert.Equal("Novo", detalhe.DescricaoCondicaoJogo);
            Assert.Equal("Aventura", Assert.Single(detalhe.Generos).Nome);
        });
        plataformas.Verify(r => r.ListarAsync(TestContext.Current.CancellationToken), Times.Once);
        generos.Verify(r => r.ListarAsync(TestContext.Current.CancellationToken), Times.Once);
        condicoes.Verify(r => r.ListarAsync(TestContext.Current.CancellationToken), Times.Once);
        vinculos.Verify(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyList<int>>(), TestContext.Current.CancellationToken), Times.Once);
        jogos.Verify(r => r.BuscarPorIdAsync(It.IsAny<int>(), TestContext.Current.CancellationToken), Times.Never);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(99, 0)]
    public async Task FiltroGeneroEnviaIdsDistintosInclusiveListaVazia(int genero, int quantidade)
    {
        vinculos.Setup(r => r.ListarTodosAsync(TestContext.Current.CancellationToken)).ReturnsAsync([
            new JogoGenero { IdJogo = 7, IdGenero = 1 }, new JogoGenero { IdJogo = 8, IdGenero = 1 },
            new JogoGenero { IdJogo = 7, IdGenero = 1 }, new JogoGenero { IdJogo = 9, IdGenero = 2 }]);
        jogos.Setup(r => r.ListarAsync(1, 5, null, null, It.IsAny<IReadOnlyList<int>>(), false, TestContext.Current.CancellationToken))
            .ReturnsAsync((new List<Jogo>(), 0));
        vinculos.Setup(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyList<int>>(), TestContext.Current.CancellationToken)).ReturnsAsync([]);
        await new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object).ListarAsync(1, 5, idGenero: genero, cancelamento: TestContext.Current.CancellationToken);
        jogos.Verify(r => r.ListarAsync(1, 5, null, null,
            It.Is<IReadOnlyList<int>>(ids => ids.Count == quantidade && (quantidade == 0 || ids.SequenceEqual(new[] { 7, 8 }))),
            false, TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task JogoAusenteLanca103NasOperacoes()
    {
        var servico = new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object);
        Assert.Equal(103, (await Assert.ThrowsAsync<BusinessRuleException>(() => servico.BuscarPorIdAsync(99, TestContext.Current.CancellationToken))).Erro.Code);
        Assert.Equal(103, (await Assert.ThrowsAsync<BusinessRuleException>(() => servico.AlterarAsync(NovoJogo(99), [1], TestContext.Current.CancellationToken))).Erro.Code);
        Assert.Equal(103, (await Assert.ThrowsAsync<BusinessRuleException>(() => servico.DesativarAsync(99, TestContext.Current.CancellationToken))).Erro.Code);
    }

    [Fact]
    public async Task DesativarPreservaVinculos()
    {
        jogos.Setup(r => r.BuscarPorIdAsync(1, TestContext.Current.CancellationToken)).ReturnsAsync(NovoJogo());
        await new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object).DesativarAsync(1, TestContext.Current.CancellationToken);
        jogos.Verify(r => r.DesativarAsync(1, TestContext.Current.CancellationToken), Times.Once);
        vinculos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task GravacoesCompartilhamTransacaoEConfirmamSomenteNoSucesso(bool alterar, bool falhar)
    {
        var existente = NovoJogo();
        existente.Ativo = false;
        existente.DataCadastro = new DateTime(2020, 1, 1);
        jogos.Setup(r => r.BuscarPorIdAsync(1, TestContext.Current.CancellationToken)).ReturnsAsync(existente);
        Transaction? transacao = null;
        TransactionStatus? resultado = null;
        var ordem = new List<string>();
        void Registrar(string operacao)
        {
            Assert.NotNull(Transaction.Current);
            if (transacao is null)
            {
                transacao = Transaction.Current;
                Assert.Equal(System.Transactions.IsolationLevel.ReadCommitted, transacao.IsolationLevel);
                transacao.TransactionCompleted += (_, evento) => resultado = evento.Transaction!.TransactionInformation.Status;
            }
            Assert.Equal(transacao.TransactionInformation.LocalIdentifier, Transaction.Current.TransactionInformation.LocalIdentifier);
            ordem.Add(operacao);
        }
        jogos.Setup(r => r.InserirAsync(It.IsAny<Jogo>(), TestContext.Current.CancellationToken)).Callback(() => Registrar("jogo")).ReturnsAsync(1);
        jogos.Setup(r => r.AlterarAsync(It.IsAny<Jogo>(), TestContext.Current.CancellationToken)).Callback(() => Registrar("jogo")).Returns(Task.CompletedTask);
        vinculos.Setup(r => r.RemoverPorJogoAsync(1, TestContext.Current.CancellationToken)).Callback(() => Registrar("remover")).Returns(Task.CompletedTask);
        vinculos.Setup(r => r.InserirAsync(1, It.IsAny<IReadOnlyList<int>>(), TestContext.Current.CancellationToken))
            .Callback<int, IReadOnlyList<int>, CancellationToken>((_, ids, _) =>
            {
                Registrar("vinculos");
                Assert.Equal(new[] { 1 }, ids);
            }).Returns(async () =>
            {
                await Task.Yield();
                Assert.NotNull(Transaction.Current);
                if (falhar) throw new InvalidOperationException("Falha nos vínculos");
            });
        var jogo = NovoJogo();
        jogo.Ativo = false;
        var servico = new JogoService(Repositorios, new Mock<IUsuarioAtualService>().Object);
        async Task Executar()
        {
            if (alterar) await servico.AlterarAsync(jogo, [1, 1], TestContext.Current.CancellationToken);
            else await servico.InserirAsync(jogo, [1, 1], TestContext.Current.CancellationToken);
        }
        if (falhar) await Assert.ThrowsAsync<InvalidOperationException>(Executar);
        else await Executar();
        Assert.Equal(falhar ? TransactionStatus.Aborted : TransactionStatus.Committed, resultado);
        Assert.Equal(alterar ? new[] { "jogo", "remover", "vinculos" } : new[] { "jogo", "vinculos" }, ordem);
        Assert.Equal("Mario", jogo.Nome);
        Assert.Equal(!alterar, jogo.Ativo);
        if (alterar) Assert.Equal(existente.DataCadastro, jogo.DataCadastro);
    }
}
