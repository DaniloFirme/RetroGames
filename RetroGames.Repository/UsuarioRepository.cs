using MySqlConnector;
using RetroGames.Model.Model;
using RetroGames.Model.Constantes;
namespace RetroGames.Repository;
public class UsuarioRepository(RepositoryConfig configuracao) : RepositoryBase(configuracao), IUsuarioRepository
{
    private const string Colunas = "co_seq_usuario, no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil";
    public Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancelamento = default)
        => BuscarAsync($"SELECT {Colunas} FROM tb_usuario WHERE ds_email = @valor", email, cancelamento);
    public Task<Usuario?> BuscarPorIdAsync(int id, CancellationToken cancelamento = default)
        => BuscarAsync($"SELECT {Colunas} FROM tb_usuario WHERE co_seq_usuario = @valor", id, cancelamento);
    private async Task<Usuario?> BuscarAsync(string sql, object valor, CancellationToken cancelamento)
    {
        await using var conexao = await AbrirConexaoAsync(cancelamento);
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@valor", valor);
        await using var leitor = await comando.ExecuteReaderAsync(cancelamento);
        if (!await leitor.ReadAsync(cancelamento)) return null;
        return new Usuario
        {
            Id = leitor.GetInt32("co_seq_usuario"), Nome = leitor.GetString("no_usuario"),
            Email = leitor.GetString("ds_email"), SenhaHash = leitor.GetString("ds_senha_hash"),
            Ativo = leitor.GetBoolean("st_ativo"), DataCadastro = leitor.GetDateTime("dt_cadastro"),
            IdPerfil = leitor.GetInt32("co_perfil"),
        };
    }
    public async Task<bool> ExisteAdministradorAsync(CancellationToken cancelamento = default)
    {
        await using var conexao = await AbrirConexaoAsync(cancelamento);
        await using var comando = CriarComando(conexao, "SELECT COUNT(*) FROM tb_usuario WHERE co_perfil = @perfil");
        AdicionarParametro(comando, "@perfil", PerfilIds.Administrador);
        return Convert.ToInt32(await comando.ExecuteScalarAsync(cancelamento)) > 0;
    }
    public async Task<int> InserirAsync(Usuario usuario, CancellationToken cancelamento = default)
    {
        await using var conexao = await AbrirConexaoAsync(cancelamento);
        await using var comando = CriarComando(conexao, """
            INSERT INTO tb_usuario (no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil)
            VALUES (@nome, @email, @hash, @ativo, @data, @perfil)
            """);
        AdicionarParametro(comando, "@nome", usuario.Nome);
        AdicionarParametro(comando, "@email", usuario.Email);
        AdicionarParametro(comando, "@hash", usuario.SenhaHash);
        AdicionarParametro(comando, "@ativo", usuario.Ativo);
        AdicionarParametro(comando, "@data", usuario.DataCadastro);
        AdicionarParametro(comando, "@perfil", usuario.IdPerfil);
        await ExecutarGravacaoAsync(comando, cancelamento);
        return checked((int)comando.LastInsertedId);
    }
}
