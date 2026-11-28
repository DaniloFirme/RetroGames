using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Configuration;
public static class AutenticacaoConfig
{
    public static IServiceCollection AddAutenticacao(this IServiceCollection servicos, bool desenvolvimento)
    {
        servicos.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(opcoes =>
        {
            opcoes.Cookie.Name = "retrogames.sessao";
            opcoes.Cookie.HttpOnly = true;
            opcoes.Cookie.SameSite = SameSiteMode.Strict;
            opcoes.Cookie.SecurePolicy = desenvolvimento ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
            opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);
            opcoes.SlidingExpiration = true;
            opcoes.Events.OnRedirectToLogin = contexto => ResponderAsync(contexto.Response, 401, ResponseCodes.NAO_AUTENTICADO);
            opcoes.Events.OnRedirectToAccessDenied = contexto => ResponderAsync(contexto.Response, 403, ResponseCodes.ACESSO_NEGADO);
        });
        return servicos;
    }
    private static Task ResponderAsync(HttpResponse resposta, int status, (int Code, string DefaultMessage) erro)
    {
        resposta.StatusCode = status;
        return resposta.WriteAsJsonAsync(new RetroGamesResponseApiModel { ResponseCode = erro.Code, ErrorMessage = erro.DefaultMessage });
    }
}
