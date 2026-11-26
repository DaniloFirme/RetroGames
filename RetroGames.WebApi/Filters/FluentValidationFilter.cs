using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Filters;

public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate proximo)
    {
        var erros = new Dictionary<string, List<string>>();
        foreach (var argumento in contexto.ActionArguments.Values)
        {
            if (argumento is null) continue;
            var tipo = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            if (contexto.HttpContext.RequestServices.GetService(tipo) is not IValidator validator) continue;
            var resultado = await validator.ValidateAsync(new ValidationContext<object>(argumento), contexto.HttpContext.RequestAborted);
            foreach (var erro in resultado.Errors)
            {
                var campo = JsonNamingPolicy.CamelCase.ConvertName(erro.PropertyName);
                if (!erros.ContainsKey(campo)) erros[campo] = [];
                erros[campo].Add(erro.ErrorMessage);
            }
        }
        if (erros.Count > 0)
        {
            contexto.Result = new BadRequestObjectResult(new RetroGamesResponseApiModel<Dictionary<string, List<string>>>
            {
                ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
                ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
                Data = erros,
            });
            return;
        }
        await proximo();
    }
}
