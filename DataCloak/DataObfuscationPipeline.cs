using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak;

public class DataObfuscationPipeline : IDataObfuscationPipeline
{
    private readonly TradeTransformStrategy _tradeStrategy;

    public DataObfuscationPipeline(TradeTransformStrategy tradeStrategy)
    {
        _tradeStrategy = tradeStrategy;
    }

    public IEnumerable<Trades> ProcessTrades(IEnumerable<Trades> trades)
    {
        foreach (var trade in trades)
        {
            yield return _tradeStrategy.Transform(trade);
        }
    }
}