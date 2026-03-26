using DataCloak.Models;

namespace DataCloak.Abstractions;

public interface IDataObfuscationPipeline
{
    IEnumerable<Trades> ProcessTrades(IEnumerable<Trades> trades);
}