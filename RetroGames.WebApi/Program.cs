using FluentValidation;
using RetroGames.WebApi.Filters;
using Microsoft.AspNetCore.Mvc;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Middlewares;
using RetroGames.WebApi.Configuration;

// Carregar antes do builder para incluir os valores na configuração de ambiente.
DotNetEnv.Env.TraversePath().Load();
var construtor = WebApplication.CreateBuilder(args);
var connectionString = construtor.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Configure ConnectionStrings__Default no arquivo .env na raiz do repositório.");

construtor.Services.AddAutenticacao(construtor.Environment.IsDevelopment());
construtor.Services.AddAutorizacao();
construtor.Services.AddHttpContextAccessor();
construtor.Services.AddScoped<RetroGames.Services.IUsuarioAtualService, RetroGames.WebApi.Services.UsuarioAtualService>();
construtor.Services.AddRepositorios(connectionString);
construtor.Services.AddServicosDeNegocio();
construtor.Services.AddValidatorsFromAssemblyContaining<Program>();
construtor.Services.AddControllers(opcoes =>
{
    opcoes.Filters.Add<FluentValidationFilter>();
}).ConfigureApiBehaviorOptions(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = contexto => new BadRequestObjectResult(
        new RetroGamesResponseApiModel<Dictionary<string, string[]>>
        {
            ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
            ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
            Data = contexto.ModelState.Where(item => item.Value?.Errors.Count > 0)
                .ToDictionary(item => System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(item.Key),
                    item => item.Value!.Errors.Select(_ => "Valor ausente, tipo incorreto ou JSON inválido.").ToArray()),
        });
});
construtor.Services.AddOpenApi();
construtor.Services.AddExceptionHandler<GlobalExceptionHandler>();
construtor.Services.AddProblemDetails();

var aplicacao = construtor.Build();
using (var escopo = aplicacao.Services.CreateScope())
{
    await escopo.ServiceProvider.GetRequiredService<RetroGames.Services.IAutenticacaoService>()
        .GarantirAdministradorInicialAsync(construtor.Configuration["AdminInicial:Email"], construtor.Configuration["AdminInicial:Senha"]);
}
aplicacao.UseExceptionHandler();
if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi().AllowAnonymous();
    aplicacao.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1");
    });
}
aplicacao.UseAuthentication();
aplicacao.UseAuthorization();
aplicacao.MapControllers();
aplicacao.Run();

public partial class Program { }
