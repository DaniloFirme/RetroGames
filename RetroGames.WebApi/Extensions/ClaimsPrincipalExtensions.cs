using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.Model.Model;
using RetroGames.Model.Constantes;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Extensions;
public static class ClaimsPrincipalExtensions
{
    public static ClaimsPrincipal ParaPrincipal(this Usuario usuario) => new(new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), new Claim(ClaimTypes.Name, usuario.Nome),
        new Claim(ClaimTypes.Email, usuario.Email),
        new Claim(ClaimTypes.Role, usuario.IdPerfil == PerfilIds.Administrador ? Perfis.Administrador : Perfis.Cliente),
    }, CookieAuthenticationDefaults.AuthenticationScheme));
    public static int? ObterId(this ClaimsPrincipal usuario)
        => int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public static UsuarioLogadoResponseApiModel ParaResponse(this ClaimsPrincipal usuario) => new()
    {
        Id = usuario.ObterId()!.Value, Nome = usuario.Identity?.Name ?? string.Empty,
        Email = usuario.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
        Perfil = usuario.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
    };
}
