using System.Security.Cryptography;
using System.Text;
using DataCloak.Abstractions;

namespace DataCloak.Services;

public class DeterministicTextObfuscator : ITextObfuscator
{
    private static readonly string[] Prefixes =
    {
        "Aurora", "Orion", "Zenith", "Nova", "Atlas", "Eclipse", "Vertex"
    };

    private static readonly string[] Suffixes =
    {
        "Capital", "Investments", "Asset Management", "Partners", "Holdings"
    };
    
    public string ObfuscateFundName(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        var hash = GetStableHash(input);

        var prefix = Prefixes[hash % Prefixes.Length];
        var suffix = Suffixes[(hash / 10) % Suffixes.Length];

        // Optional: preserve keywords like "Equity", "Bond", etc.
        var keywords = ExtractKeywords(input);

        return $"{prefix} {keywords} {suffix}".Trim();
    }
    
    public string ObfuscateDescription(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        return $"This is a diversified fund focusing on {GetCategory(input)} strategies.";
    }
    
    private static int GetStableHash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToInt32(bytes, 0) & int.MaxValue;
    }

    private static string ExtractKeywords(string input)
    {
        var keywords = new[] { "Equity", "Bond", "Growth", "Income", "Index" };

        return keywords.FirstOrDefault(k => input.Contains(k, StringComparison.OrdinalIgnoreCase))
               ?? "Fund";
    }

    private static string GetCategory(string input)
    {
        if (input.Contains("equity", StringComparison.OrdinalIgnoreCase)) return "equity";
        if (input.Contains("bond", StringComparison.OrdinalIgnoreCase)) return "fixed income";
        if (input.Contains("emerging", StringComparison.OrdinalIgnoreCase)) return "emerging markets";

        return "multi-asset";
    }

    
    
}