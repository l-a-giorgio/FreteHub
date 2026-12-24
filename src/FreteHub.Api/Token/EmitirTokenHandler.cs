
using Mediator;
using Microsoft.Extensions.Options;

namespace FreteHub.Api.Token.EmitirToken;

public sealed class EmitirTokenHandler(IOptions<Autenticacao.Autenticacao> opcoes)
    : ICommandHandler<EmitirTokenCommand, EmitirTokenResponse>
{
    public ValueTask<EmitirTokenResponse> Handle(EmitirTokenCommand command, CancellationToken cancellationToken)
    {
        var usuario = opcoes.Value.Usuarios
            .SingleOrDefault(u => u.login == command.login && u.senha == command.senha)
            ?? throw new CredenciaisInvalidasException();

        return ValueTask.FromResult(new EmitirTokenResponse(usuario.login, usuario.papel));
    }
}