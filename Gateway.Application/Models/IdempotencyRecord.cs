namespace Gateway.Application.Models;

public sealed class IdempotencyRecord
{
    public required string Key { get; init; }
    public required string RequestHash { get; init; }
    public required int StatusCode { get; init; }
    public required object ResponseBody { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
