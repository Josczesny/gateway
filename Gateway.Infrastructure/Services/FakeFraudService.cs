using Gateway.Application.Interfaces;
using Gateway.Core.Enums;

namespace Gateway.Infrastructure.Services;

public sealed class FakeFraudService : IFraudService
{
    public Task<FraudDecision> AnalyzeAsync(FraudAnalysisRequest request, CancellationToken cancellationToken)
    {
        if (request.DecisionHint.HasValue)
        {
            return Task.FromResult(request.DecisionHint.Value);
        }

        return Task.FromResult(FraudDecision.Approve);
    }
}
