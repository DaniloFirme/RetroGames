using RetroGames.Model.Constantes;
using RetroGames.Services;
using RetroGames.WebApi.Extensions;
namespace RetroGames.WebApi.Services;
public class UsuarioAtualService(IHttpContextAccessor contexto) : IUsuarioAtualService
{
    public bool EstaAutenticado => contexto.HttpContext?.User.Identity?.IsAuthenticated == true;
    public int? Id => contexto.HttpContext?.User.ObterId();
    public bool EhAdministrador => EstaAutenticado && contexto.HttpContext!.User.IsInRole(Perfis.Administrador);
}
