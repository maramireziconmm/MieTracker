using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IconMM.Transit.MieTracker.Domain.Attributes;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public abstract class HashableEntity
{
    public string GenerateHash(params string[] excludedProperties)
    {
        var propertiesToHash = this.GetType()
            .GetProperties()
            .Where(prop => !prop.GetCustomAttributes(typeof(ExcludedFromHashAttribute), true).Any())
            .Where(prop => !excludedProperties.Contains(prop.Name))
            .OrderBy(prop => prop.Name);

        var dataToHash = new StringBuilder();
        
        foreach (var prop in propertiesToHash)
        {
            var value = prop.GetValue(this);
            dataToHash.Append($"{prop.Name}:{JsonSerializer.Serialize(value)};");
        }

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(dataToHash.ToString());
        var hashBytes = sha256.ComputeHash(bytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }

    public bool CompareByHash(HashableEntity? other, params string[] excludedProperties)
    {
        if (other == null || this.GetType() != other.GetType())
            return false;

        return this.GenerateHash(excludedProperties) == other.GenerateHash(excludedProperties);
    }
}