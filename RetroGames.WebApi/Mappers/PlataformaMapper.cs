using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class PlataformaMapper
{
    public static ListarPlataformaResponseApiModel ParaResponse(this Plataforma modelo)
        => new()
        {
            Id = modelo.Id,
            Nome = modelo.Nome,
            Fabricante = modelo.Fabricante,
            AnoLancamento = modelo.AnoLancamento,
        };
    public static Plataforma ParaModel(this InserirPlataformaRequestApiModel request)
        => new()
        {
            Nome = request.Nome,
            Fabricante = request.Fabricante,
            AnoLancamento = request.AnoLancamento,
        };

    public static Plataforma ParaModel(this AlterarPlataformaRequestApiModel request, int id)
        => new()
        {
            Id = id,
            Nome = request.Nome,
            Fabricante = request.Fabricante,
            AnoLancamento = request.AnoLancamento,
        };

}
