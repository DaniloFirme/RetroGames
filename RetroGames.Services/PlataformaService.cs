using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class PlataformaService(IRepositorySet repositorio) : IPlataformaService
{
    public Task<List<Plataforma>> ListarAsync(CancellationToken cancelamento = default)
        => repositorio.Plataforma.ListarAsync(cancelamento);

    public async Task<Plataforma> BuscarPorIdAsync(int id, CancellationToken cancelamento = default)
        => await repositorio.Plataforma.BuscarPorIdAsync(id, cancelamento)
            ?? throw new BusinessRuleException(BusinessErrors.PlataformaNaoEncontrada);

    public async Task<Plataforma> InserirAsync(Plataforma plataforma, CancellationToken cancelamento = default)
    {
        plataforma.Nome = plataforma.Nome.Trim();
        await ConferirNomeAsync(plataforma.Nome, null, cancelamento);
        try
        {
            plataforma.Id = await repositorio.Plataforma.InserirAsync(plataforma, cancelamento);
            return plataforma;
        }
        catch (RegistroDuplicadoException excecao)
        {
            throw new BusinessRuleException(BusinessErrors.PlataformaNomeDuplicado, excecao);
        }
    }

    public async Task AlterarAsync(Plataforma plataforma, CancellationToken cancelamento = default)
    {
        await BuscarPorIdAsync(plataforma.Id, cancelamento);
        plataforma.Nome = plataforma.Nome.Trim();
        await ConferirNomeAsync(plataforma.Nome, plataforma.Id, cancelamento);
        try
        {
            await repositorio.Plataforma.AlterarAsync(plataforma, cancelamento);
        }
        catch (RegistroDuplicadoException excecao)
        {
            throw new BusinessRuleException(BusinessErrors.PlataformaNomeDuplicado, excecao);
        }
    }

    public async Task ExcluirAsync(int id, CancellationToken cancelamento = default)
    {
        await BuscarPorIdAsync(id, cancelamento);
        if (await repositorio.Plataforma.PossuiJogosAsync(id, cancelamento))
            throw new BusinessRuleException(BusinessErrors.PlataformaPossuiJogos);
        await repositorio.Plataforma.ExcluirAsync(id, cancelamento);
    }

    private async Task ConferirNomeAsync(string nome, int? idIgnorar, CancellationToken cancelamento)
    {
        if (await repositorio.Plataforma.ExisteComNomeAsync(nome, idIgnorar, cancelamento))
            throw new BusinessRuleException(BusinessErrors.PlataformaNomeDuplicado);
    }
}
