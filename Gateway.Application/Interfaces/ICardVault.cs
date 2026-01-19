namespace Gateway.Application.Interfaces;

public interface ICardVault
{
    Task<CardTokenInfo> TokenizeAsync(CardData data, CancellationToken cancellationToken);
    Task<CardData?> GetAsync(string token, CancellationToken cancellationToken);
}

public sealed class CardData
{
    public required string CardNumber { get; init; }
    public required string CardHolderName { get; init; }
    public required int ExpMonth { get; init; }
    public required int ExpYear { get; init; }
}

public sealed class CardTokenInfo
{
    public required string Token { get; init; }
    public required string Last4 { get; init; }
    public required int ExpMonth { get; init; }
    public required int ExpYear { get; init; }
}
