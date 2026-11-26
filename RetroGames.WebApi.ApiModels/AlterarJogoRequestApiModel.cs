namespace RetroGames.WebApi.ApiModels;

public class AlterarJogoRequestApiModel
{
    public string Nome { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public int IdPlataforma { get; set; }
    public int IdCondicaoJogo { get; set; }
    public List<int> IdsGeneros { get; set; } = [];
    public bool? Ativo { get; set; }
}
