using System.Collections.Concurrent;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Gateway.Application.Interfaces;
using Gateway.Infrastructure.Settings;

namespace Gateway.Infrastructure.Services;

public sealed class InMemoryCardVault : ICardVault
{
    private readonly ConcurrentDictionary<string, VaultRecord> _store = new();
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public InMemoryCardVault(CardVaultSettings settings)
    {
        (_key, _iv) = ResolveKeyMaterial(settings);
    }

    public Task<CardTokenInfo> TokenizeAsync(CardData data, CancellationToken cancellationToken)
    {
        var token = Guid.NewGuid().ToString("N");
        var last4 = data.CardNumber.Length >= 4
            ? data.CardNumber[^4..]
            : data.CardNumber;

        var encryptedPan = Encrypt(data.CardNumber);

        _store[token] = new VaultRecord
        {
            EncryptedPan = encryptedPan,
            CardHolderName = data.CardHolderName,
            ExpMonth = data.ExpMonth,
            ExpYear = data.ExpYear,
            Last4 = last4
        };

        return Task.FromResult(new CardTokenInfo
        {
            Token = token,
            Last4 = last4,
            ExpMonth = data.ExpMonth,
            ExpYear = data.ExpYear
        });
    }

    public Task<CardData?> GetAsync(string token, CancellationToken cancellationToken)
    {
        if (!_store.TryGetValue(token, out var record))
        {
            return Task.FromResult<CardData?>(null);
        }

        return Task.FromResult<CardData?>(new CardData
        {
            CardNumber = Decrypt(record.EncryptedPan),
            CardHolderName = record.CardHolderName,
            ExpMonth = record.ExpMonth,
            ExpYear = record.ExpYear
        });
    }

    private string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
        return Convert.ToBase64String(cipherBytes);
    }

    private string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(cipherText);
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static (byte[] key, byte[] iv) ResolveKeyMaterial(CardVaultSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.EncryptionKeyBase64) &&
            !string.IsNullOrWhiteSpace(settings.EncryptionIvBase64))
        {
            return (Convert.FromBase64String(settings.EncryptionKeyBase64),
                Convert.FromBase64String(settings.EncryptionIvBase64));
        }

        using var sha = SHA256.Create();
        var key = sha.ComputeHash(Encoding.UTF8.GetBytes("gateway-dev-key"));
        var iv = key.Take(16).ToArray();
        return (key, iv);
    }

    private sealed class VaultRecord
    {
        public required string EncryptedPan { get; init; }
        public required string CardHolderName { get; init; }
        public required int ExpMonth { get; init; }
        public required int ExpYear { get; init; }
        public required string Last4 { get; init; }
    }
}
