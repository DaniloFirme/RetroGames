using RetroGames.Model.Model;
namespace RetroGames.Services;
public interface IAutenticacaoService
{
    Task<Usuario?> AutenticarAsync(string email, string senha, CancellationToken cancelamento = default);
    Task GarantirAdministradorInicialAsync(string? email, string? senha, CancellationToken cancelamento = default);
}
