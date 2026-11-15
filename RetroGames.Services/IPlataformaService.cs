using RetroGames.Model.Model;

namespace RetroGames.Services;

public interface IPlataformaService
{
    Task<List<Plataforma>> ListarAsync(CancellationToken cancelamento = default);
    Task<Plataforma> BuscarPorIdAsync(int id, CancellationToken cancelamento = default);
    Task<Plataforma> InserirAsync(Plataforma plataforma, CancellationToken cancelamento = default);
    Task AlterarAsync(Plataforma plataforma, CancellationToken cancelamento = default);
    Task ExcluirAsync(int id, CancellationToken cancelamento = default);
}
