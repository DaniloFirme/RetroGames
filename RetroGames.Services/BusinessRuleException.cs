using System.Net;

namespace RetroGames.Services;

public sealed class BusinessRuleException : Exception
{
    public (int Code, string Message, HttpStatusCode Status) Erro { get; }

    public BusinessRuleException((int Code, string Message, HttpStatusCode Status) erro,
        Exception? excecaoInterna = null) : base(erro.Message, excecaoInterna)
    {
        Erro = erro;
    }
}
