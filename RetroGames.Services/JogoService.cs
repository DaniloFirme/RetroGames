using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class JogoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual) : IJogoService
{
    public async Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(
        int pagina, int tamanhoPagina, string? busca = null, int? idPlataforma = null,
        int? idGenero = null, bool incluirInativos = false, CancellationToken cancelamento = default)
    {
        IReadOnlyList<int>? idsJogos = null;
        if (idGenero.HasValue)
        {
            var vinculos = await repositorio.JogoGenero.ListarTodosAsync(cancelamento);
            idsJogos = vinculos.Where(vinculo => vinculo.IdGenero == idGenero.Value)
                .Select(vinculo => vinculo.IdJogo).Distinct().ToList();
        }

        var (jogos, total) = await repositorio.Jogo.ListarAsync(pagina, tamanhoPagina,
            busca, idPlataforma, idsJogos, incluirInativos && usuarioAtual.EhAdministrador, cancelamento);
        return (await MontarDetalhesAsync(jogos, cancelamento), total);
    }

    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id, CancellationToken cancelamento = default)
    {
        var jogo = await ObterJogoAsync(id, cancelamento);
        if (!jogo.Ativo && !usuarioAtual.EhAdministrador)
            throw new BusinessRuleException(BusinessErrors.JogoNaoEncontrado);
        return (await MontarDetalhesAsync([jogo], cancelamento)).Single();
    }

    public async Task<Jogo> InserirAsync(Jogo jogo, IReadOnlyList<int> idsGeneros,
        CancellationToken cancelamento = default)
    {
        var generos = idsGeneros.Distinct().ToList();
        await ConferirReferenciasAsync(jogo, generos, cancelamento);
        jogo.Nome = jogo.Nome.Trim();
        jogo.Ativo = true;
        jogo.DataCadastro = DateTime.UtcNow;
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            jogo.Id = await repositorio.Jogo.InserirAsync(jogo, cancelamento);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, generos, cancelamento);
            transactionScope.Complete();
        }
        return jogo;
    }

    public async Task AlterarAsync(Jogo jogo, IReadOnlyList<int> idsGeneros,
        CancellationToken cancelamento = default)
    {
        var existente = await ObterJogoAsync(jogo.Id, cancelamento);
        var generos = idsGeneros.Distinct().ToList();
        await ConferirReferenciasAsync(jogo, generos, cancelamento);
        jogo.Nome = jogo.Nome.Trim();
        jogo.DataCadastro = existente.DataCadastro;
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            await repositorio.Jogo.AlterarAsync(jogo, cancelamento);
            await repositorio.JogoGenero.RemoverPorJogoAsync(jogo.Id, cancelamento);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, generos, cancelamento);
            transactionScope.Complete();
        }
    }

    public async Task DesativarAsync(int id, CancellationToken cancelamento = default)
    {
        await ObterJogoAsync(id, cancelamento);
        await repositorio.Jogo.DesativarAsync(id, cancelamento);
    }

    private async Task<Jogo> ObterJogoAsync(int id, CancellationToken cancelamento)
        => await repositorio.Jogo.BuscarPorIdAsync(id, cancelamento)
            ?? throw new BusinessRuleException(BusinessErrors.JogoNaoEncontrado);

    private async Task ConferirReferenciasAsync(Jogo jogo, IReadOnlyList<int> idsGeneros,
        CancellationToken cancelamento)
    {
        if (await repositorio.Plataforma.BuscarPorIdAsync(jogo.IdPlataforma, cancelamento) is null)
            throw new BusinessRuleException(BusinessErrors.PlataformaNaoEncontrada);
        var condicoes = await repositorio.CondicaoJogo.ListarAsync(cancelamento);
        if (!condicoes.Any(condicao => condicao.Id == jogo.IdCondicaoJogo))
            throw new BusinessRuleException(BusinessErrors.CondicaoNaoEncontrada);
        var generos = await repositorio.Genero.ListarAsync(cancelamento);
        if (idsGeneros.Count == 0 || idsGeneros.Except(generos.Select(genero => genero.Id)).Any())
            throw new BusinessRuleException(BusinessErrors.GeneroNaoEncontrado);
    }

    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(
        List<Jogo> jogos, CancellationToken cancelamento)
    {
        // Quatro chamadas em lote, independentemente do tamanho da página; sem N+1.
        var plataformas = (await repositorio.Plataforma.ListarAsync(cancelamento)).ToDictionary(item => item.Id);
        var condicoes = (await repositorio.CondicaoJogo.ListarAsync(cancelamento)).ToDictionary(item => item.Id);
        var generos = (await repositorio.Genero.ListarAsync(cancelamento)).ToDictionary(item => item.Id);
        var vinculos = (await repositorio.JogoGenero.ListarPorJogosAsync(
            jogos.Select(jogo => jogo.Id).ToList(), cancelamento)).ToLookup(item => item.IdJogo);

        return jogos.Select(jogo => new JogoDetalheServiceModel
        {
            Jogo = jogo,
            NomePlataforma = plataformas[jogo.IdPlataforma].Nome,
            DescricaoCondicaoJogo = condicoes[jogo.IdCondicaoJogo].Descricao,
            Generos = vinculos[jogo.Id].Select(vinculo => generos[vinculo.IdGenero]).ToList(),
        }).ToList();
    }
}
