namespace FreteHub.Api.Autenticacao;

public sealed class Autenticacao
{
    public const string Secao = "Autenticacao";

    public required IReadOnlyList<Usuario> Usuarios { get; init; }
}

public sealed record Usuario(string login, string senha, string papel, Guid 
    organizacaoId);