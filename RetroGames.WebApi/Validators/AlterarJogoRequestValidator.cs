using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public class AlterarJogoRequestValidator : AbstractValidator<AlterarJogoRequestApiModel>
{
    public AlterarJogoRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(150).WithMessage("Nome excede o tamanho permitido.");
        RuleFor(x => x.AnoLancamento).InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
        RuleFor(x => x.Preco).GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .PrecisionScale(10, 2, true).WithMessage("Preço deve ter até 8 dígitos inteiros e 2 decimais.");
        RuleFor(x => x.Estoque).GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
        RuleFor(x => x.IdPlataforma).GreaterThan(0).WithMessage("Informe a plataforma.");
        RuleFor(x => x.IdCondicaoJogo).GreaterThan(0).WithMessage("Informe a condição.");
        RuleFor(x => x.IdsGeneros).NotEmpty().WithMessage("Informe ao menos um gênero.");
        RuleForEach(x => x.IdsGeneros).GreaterThan(0).WithMessage("Gênero inválido.");
        RuleFor(x => x.Ativo).NotNull().WithMessage("Informe se o jogo está ativo.");
    }
}
