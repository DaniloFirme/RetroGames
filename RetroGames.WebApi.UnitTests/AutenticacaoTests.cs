using Microsoft.AspNetCore.Identity;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Model.Constantes;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.Extensions;
using Xunit;

namespace RetroGames.WebApi.UnitTests;

public class AutenticacaoTests
{
    private readonly Mock<IUsuarioRepository> usuarios = new();
    private readonly Mock<IRepositorySet> repositorios = new() { DefaultValue = DefaultValue.Mock };
    private readonly PasswordHasher<Usuario> hasher = new();
    private CancellationToken Cancelamento => TestContext.Current.CancellationToken;
    public AutenticacaoTests() => repositorios.SetupGet(r => r.Usuario).Returns(usuarios.Object);
    private AutenticacaoService Servico => new(repositorios.Object, hasher);

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public async Task LoginValidaExistenciaAtividadeESenha(bool existe, bool ativo, bool correta)
    {
        var senha = Guid.NewGuid().ToString();
        var usuario = new Usuario { Email = "teste@example.invalid", Ativo = ativo };
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        usuarios.Setup(r => r.BuscarPorEmailAsync(usuario.Email, Cancelamento)).ReturnsAsync(existe ? usuario : null);
        var resultado = await Servico.AutenticarAsync(" " + usuario.Email + " ", correta ? senha : Guid.NewGuid().ToString(), Cancelamento);
        if (existe && ativo && correta) Assert.Same(usuario, resultado);
        else Assert.Null(resultado);
    }

    [Fact]
    public async Task BootstrapGuardaHashEPerfilAdministrador()
    {
        Usuario? inserido = null;
        var senha = Guid.NewGuid().ToString();
        usuarios.Setup(r => r.InserirAsync(It.IsAny<Usuario>(), Cancelamento)).Callback<Usuario, CancellationToken>((u, _) => inserido = u).ReturnsAsync(7);
        await Servico.GarantirAdministradorInicialAsync(" admin@example.invalid ", senha, Cancelamento);
        Assert.NotNull(inserido);
        Assert.Equal(7, inserido.Id);
        Assert.Equal(PerfilIds.Administrador, inserido.IdPerfil);
        Assert.True(inserido.Ativo);
        Assert.NotEqual(senha, inserido.SenhaHash);
        Assert.Equal(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(inserido, inserido.SenhaHash, senha));
    }

    [Fact]
    public async Task BootstrapNaoExigeCredenciaisNemInsereSeAdministradorJaExiste()
    {
        usuarios.Setup(r => r.ExisteAdministradorAsync(Cancelamento)).ReturnsAsync(true);
        await Servico.GarantirAdministradorInicialAsync(null, null, Cancelamento);
        usuarios.Verify(r => r.InserirAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("invalido", "SUA_SENHA")]
    [InlineData("admin@example.invalid", "SUA_SENHA")]
    public async Task BootstrapRejeitaConfiguracaoAusenteOuModelo(string? email, string? senha)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servico.GarantirAdministradorInicialAsync(email, senha, Cancelamento));
        usuarios.Verify(r => r.InserirAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(1, "Administrador")]
    [InlineData(2, "Cliente")]
    public void ClaimsERespostaNaoExibemHash(int perfil, string nomePerfil)
    {
        var usuario = new Usuario { Id = 12, Nome = "Teste", Email = "teste@example.invalid", IdPerfil = perfil, SenhaHash = Guid.NewGuid().ToString() };
        var principal = usuario.ParaPrincipal();
        Assert.Equal(12, principal.ObterId());
        Assert.True(principal.IsInRole(nomePerfil));
        Assert.DoesNotContain(principal.Claims, c => c.Value == usuario.SenhaHash);
        Assert.DoesNotContain(usuario.SenhaHash, System.Text.Json.JsonSerializer.Serialize(principal.ParaResponse()));
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public async Task ListagemDeInativosExigeAdministradorEPedidoExplicito(bool administrador, bool solicitado, bool esperado)
    {
        var atual = new Mock<IUsuarioAtualService>();
        atual.SetupGet(u => u.EhAdministrador).Returns(administrador);
        var jogos = new Mock<IJogoRepository>();
        jogos.Setup(r => r.ListarAsync(1, 5, null, null, null, esperado, Cancelamento)).ReturnsAsync((new List<Jogo>(), 0));
        repositorios.SetupGet(r => r.Jogo).Returns(jogos.Object);
        await new JogoService(repositorios.Object, atual.Object).ListarAsync(1, 5, incluirInativos: solicitado, cancelamento: Cancelamento);
        jogos.Verify(r => r.ListarAsync(1, 5, null, null, null, esperado, Cancelamento), Times.Once);
    }

    [Fact]
    public async Task DetalheInativoOcultoDeVisitante()
    {
        var jogos = new Mock<IJogoRepository>();
        jogos.Setup(r => r.BuscarPorIdAsync(4, Cancelamento)).ReturnsAsync(new Jogo { Id = 4, Ativo = false });
        repositorios.SetupGet(r => r.Jogo).Returns(jogos.Object);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => new JogoService(repositorios.Object, new Mock<IUsuarioAtualService>().Object).BuscarPorIdAsync(4, Cancelamento));
        Assert.Equal(BusinessErrors.JogoNaoEncontrado, erro.Erro);
    }
}
