using Mediator;

namespace FreteHub.Api.Features.Token;

public sealed record EmitirTokenCommand(string Login, string Senha) : ICommand<EmitirTokenResponse>;