using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Extensions;
namespace RetroGames.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController(IAutenticacaoService servico) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>>> Login(LoginRequestApiModel request, CancellationToken cancelamento)
    {
        var usuario = await servico.AutenticarAsync(request.Email, request.Senha, cancelamento);
        if (usuario is null) return Unauthorized(new RetroGamesResponseApiModel
        {
            ResponseCode = ResponseCodes.CREDENCIAIS_INVALIDAS.Code,
            ErrorMessage = ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage,
        });
        var principal = usuario.ParaPrincipal();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        HttpContext.User = principal;
        return Ok(new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel> { Data = principal.ParaResponse() });
    }
    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());
        return Ok(new RetroGamesResponseApiModel());
    }
    [HttpGet("eu")]
    [Authorize]
    public ActionResult<RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>> Eu()
        => Ok(new RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel> { Data = User.ParaResponse() });
}
