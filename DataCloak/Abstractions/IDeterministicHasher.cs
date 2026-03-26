using System.Security.Cryptography;
using System.Text;

namespace DataCloak.Abstractions;

public interface IDeterministicHasher
{
    int GetInt(string input, int min, int max);
    decimal GetDecimal(string input, decimal min, decimal max);
    string GetGuid(string input);
}