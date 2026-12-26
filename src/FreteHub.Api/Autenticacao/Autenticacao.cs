using System.Data;

namespace FreteHub.Api.Autenticacao;

public sealed class Autenticacao
{
    public const string Secao = "Autenticacao";
    public const string nameClaimType = "sub";
    public const string roleClaimType = "role";


    public required string ValidIssuer { get; init; }
    public required string ValidAudience { get; init; }
    public required string SigningKey { get; init; }
    public required int ExpiracaoEmMinutos { get; init; }
    public required IReadOnlyList<Usuario> Usuarios { get; init; }
}

public sealed record Usuario(string login, string senha, string papel, Guid 
    organizacaoId);