using Gateway.Core.Enums;

namespace Gateway.Application.Interfaces;

public interface IFraudService
{
    Task<FraudDecision> AnalyzeAsync(FraudAnalysisRequest request, CancellationToken cancellationToken);
}

public sealed class FraudAnalysisRequest
{
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public string? Fingerprint { get; init; }
    public string? IpAddress { get; init; }
    public FraudDecision? DecisionHint { get; init; }
}
