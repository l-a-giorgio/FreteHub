using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


namespace FreteHub.Api.Autenticacao;

public static class Configuracao
{
    public static void AddAutenticacaoJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<Autenticacao>(configuration.GetSection(Autenticacao.Secao));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<Autenticacao>>((jwt, auth) =>
            {
                var autenticacao = auth.Value;

                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = autenticacao.ValidIssuer,
                    ValidAudience = autenticacao.ValidAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(autenticacao.SigningKey)),
                    NameClaimType = Autenticacao.nameClaimType,
                    RoleClaimType = Autenticacao.roleClaimType
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Roles.Transportadora, politica => politica.RequireRole(Roles.Transportadora))
            .AddPolicy(Roles.Embarcador, politica => politica.RequireRole(Roles.Embarcador))
            .AddPolicy(Roles.Operador, politica => politica.RequireRole(Roles.Operador))
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
    }
}