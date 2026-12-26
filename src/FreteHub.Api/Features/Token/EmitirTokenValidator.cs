using FluentValidation;

namespace FreteHub.Api.Features.Token;

public sealed class EmitirTokenValidator : AbstractValidator<EmitirTokenCommand>
{
    public EmitirTokenValidator()
    {
        RuleFor(c => c.Login).NotEmpty();
        RuleFor(c => c.Senha).NotEmpty();
    }
}