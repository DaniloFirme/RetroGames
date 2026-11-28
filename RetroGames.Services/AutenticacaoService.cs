using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Model.Constantes;
using RetroGames.Repository;
namespace RetroGames.Services;
public class AutenticacaoService(IRepositorySet repositorio, IPasswordHasher<Usuario> hasher) : IAutenticacaoService
{
    public async Task<Usuario?> AutenticarAsync(string email, string senha, CancellationToken cancelamento = default)
    {
        var usuario = await repositorio.Usuario.BuscarPorEmailAsync(email.Trim(), cancelamento);
        if (usuario is null || !usuario.Ativo) return null;
        return hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha) == PasswordVerificationResult.Failed ? null : usuario;
    }
    public async Task GarantirAdministradorInicialAsync(string? email, string? senha, CancellationToken cancelamento = default)
    {
        if (await repositorio.Usuario.ExisteAdministradorAsync(cancelamento)) return;
        if (string.IsNullOrWhiteSpace(email) || !System.Net.Mail.MailAddress.TryCreate(email.Trim(), out _) ||
            string.IsNullOrWhiteSpace(senha) || senha == "SUA_SENHA")
            throw new InvalidOperationException("Configure AdminInicial__Email e AdminInicial__Senha no .env para criar o administrador inicial.");
        var usuario = new Usuario { Nome = "Administrador", Email = email.Trim(), Ativo = true,
            IdPerfil = PerfilIds.Administrador, DataCadastro = DateTime.UtcNow };
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        try { usuario.Id = await repositorio.Usuario.InserirAsync(usuario, cancelamento); }
        catch (RegistroDuplicadoException)
        {
            // Outra inicialização pode ter concluído a mesma criação simultaneamente.
            if (!await repositorio.Usuario.ExisteAdministradorAsync(cancelamento))
                throw new InvalidOperationException("O e-mail do administrador inicial já está em uso por outro perfil.");
        }
    }
}
