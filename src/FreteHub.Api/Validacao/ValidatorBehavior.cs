using FluentValidation;
using Mediator;

namespace FreteHub.Api.Validacao;

public sealed class ValidatorBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        foreach (var validador in validators)
            await validador.ValidateAndThrowAsync(message, cancellationToken);

        return await next(message, cancellationToken);
    }
}