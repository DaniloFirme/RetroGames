using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class GeneroService(IRepositorySet repositorio) : IGeneroService
{
    public Task<List<Genero>> ListarAsync(CancellationToken cancelamento = default)
        => repositorio.Genero.ListarAsync(cancelamento);
}
