using Mediator;

namespace FreteHub.Api.Token.EmitirToken;

public sealed record EmitirTokenCommand(string login, string senha) : ICommand<EmitirTokenResponse>;