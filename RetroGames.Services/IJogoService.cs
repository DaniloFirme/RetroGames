using RetroGames.Model.Model;

namespace RetroGames.Services;

public interface IJogoService
{
    Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(
        int pagina, int tamanhoPagina, string? busca = null, int? idPlataforma = null,
        int? idGenero = null, bool incluirInativos = false, CancellationToken cancelamento = default);
    Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id, CancellationToken cancelamento = default);
    Task<Jogo> InserirAsync(Jogo jogo, IReadOnlyList<int> idsGeneros, CancellationToken cancelamento = default);
    Task AlterarAsync(Jogo jogo, IReadOnlyList<int> idsGeneros, CancellationToken cancelamento = default);
    Task DesativarAsync(int id, CancellationToken cancelamento = default);
}
