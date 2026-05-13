using System.Security.Cryptography;
using System.Text;
using DataCloak.Abstractions;

namespace DataCloak.Services;

public class DeterministicHasher : IDeterministicHasher
{
    
    private readonly string _seed;

    public DeterministicHasher(string seed)
    {
        _seed = seed;
    }

    public int GetInt(string input, int min, int max)
    {
        var hash = GetHash($"{_seed}:{input}");
        var value = BitConverter.ToInt32(hash, 0);
        return Math.Abs(value % (max - min)) + min;
    }

    public decimal GetDecimal(string input, decimal min, decimal max)
    {
        var hash = GetHash($"{_seed}:{input}");
        var value = BitConverter.ToInt32(hash, 0);
        var fraction = (Math.Abs(value) % 1000) / 1000m;
        return min + (fraction * (max - min));
    }
    

    public string GetGuid(string input)
    {
        using var sha256 = SHA256.Create();

        var data = Encoding.UTF8.GetBytes($"{_seed}:{input}");
        var hash = sha256.ComputeHash(data); // 32 bytes

        var guidBytes = new byte[16];

        Array.Copy(hash, guidBytes, 16); // take first 16 bytes

        return new Guid(guidBytes).ToString();
    }

    private byte[] GetHash(string input)
    {
        using var sha = SHA256.Create();
        return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
    }

}