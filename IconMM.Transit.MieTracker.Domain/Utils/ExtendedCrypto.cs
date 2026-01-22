using System.Text.Json;
using IconMM.Artifact.CoreDomainComponents.Utils;

namespace IconMM.Transit.MieTracker.Domain.Utils;

public static class ExtendedCrypto
{
    public static string GetHashSha256<T>(T entity) where T : class
    {
        return Crypto.GetHashSha256(JsonSerializer.Serialize(entity));
    }
}