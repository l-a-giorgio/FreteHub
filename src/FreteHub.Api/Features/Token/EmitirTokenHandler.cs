using FreteHub.Api.Autenticacao;
using Mediator;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace FreteHub.Api.Features.Token;

public sealed class EmitirTokenHandler(IOptions<Autenticacao.Autenticacao> opcoes, TimeProvider relogio)
    : ICommandHandler<EmitirTokenCommand, EmitirTokenResponse>
{
    public ValueTask<EmitirTokenResponse> Handle(EmitirTokenCommand command, CancellationToken cancellationToken)
    {
        var autenticacao = opcoes.Value;

        var usuario = autenticacao.Usuarios
            .SingleOrDefault(u => u.login == command.Login && u.senha == command.Senha)
            ?? throw new CredenciaisInvalidasException();

        var agora = relogio.GetUtcNow();
        var expiraEm = agora.AddMinutes(autenticacao.ExpiracaoEmMinutos);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(autenticacao.SigningKey));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = autenticacao.ValidIssuer,
            Audience = autenticacao.ValidAudience,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expiraEm.UtcDateTime,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", usuario.login),
                new Claim("role", usuario.papel),
                new Claim("organizacao_id", usuario.organizacaoId.ToString())
            ])
        });

        return ValueTask.FromResult(new EmitirTokenResponse(token, expiraEm));
    }
}