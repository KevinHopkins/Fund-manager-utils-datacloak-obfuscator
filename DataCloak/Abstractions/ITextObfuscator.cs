namespace DataCloak.Abstractions;

public interface ITextObfuscator
{
    string ObfuscateFundName(string input);
    string ObfuscateDescription(string input);
}