using Mediator;

namespace FreteHub.Api.Features.Token;

public static class EmitirToken
{
    public static void MapEmitirToken(this IEndpointRouteBuilder app) =>
        app.MapPost("/auth/token", async (
            EmitirTokenCommand command,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(command, cancellationToken))).AllowAnonymous();
}