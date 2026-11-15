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

construtor.Services.AddRepositorios(connectionString);
construtor.Services.AddServicosDeNegocio();
construtor.Services.AddControllers().ConfigureApiBehaviorOptions(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new RetroGamesResponseApiModel
    {
        ResponseCode = ResponseCodes.ERRO,
        ErrorMessage = "Parâmetros de consulta inválidos.",
    });
});
construtor.Services.AddOpenApi();
construtor.Services.AddExceptionHandler<GlobalExceptionHandler>();
construtor.Services.AddProblemDetails();

var aplicacao = construtor.Build();
aplicacao.UseExceptionHandler();
if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
    aplicacao.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1"));
}
aplicacao.MapControllers();
aplicacao.Run();

public partial class Program { }
