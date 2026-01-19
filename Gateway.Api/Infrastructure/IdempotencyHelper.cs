using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Gateway.Api.Infrastructure;

public static class IdempotencyHelper
{
    public static string ComputeHash<T>(T request)
    {
        var json = JsonSerializer.Serialize(request);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
