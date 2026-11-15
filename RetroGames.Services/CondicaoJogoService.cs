using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class CondicaoJogoService(IRepositorySet repositorio) : ICondicaoJogoService
{
    public Task<List<CondicaoJogo>> ListarAsync(CancellationToken cancelamento = default)
        => repositorio.CondicaoJogo.ListarAsync(cancelamento);
}
