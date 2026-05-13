using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Services;

public class DataTransformOrchestrator : IDataTransformOrchestrator
{
    
    private readonly ITransformStrategy<FundInstrument> _fundStrategy;
    private readonly ITransformStrategy<Product> _productStrategy;
    private readonly ITransformStrategy<ValuationPoint> _vpStrategy;
    private readonly ITransformStrategy<Price> _priceStrategy;
    private readonly ITransformStrategy<ProductFund> _productFundStrategy;
    private readonly ITransformStrategy<Trades> _tradeStrategy;

    public DataTransformOrchestrator(
        ITransformStrategy<FundInstrument> fundStrategy,
        ITransformStrategy<Product> productStrategy,
        ITransformStrategy<ValuationPoint> vpStrategy,
        ITransformStrategy<Price> priceStrategy,
        ITransformStrategy<ProductFund> productFundStrategy,
        ITransformStrategy<Trades> tradeStrategy)
    {
        _fundStrategy = fundStrategy;
        _productStrategy = productStrategy;
        _vpStrategy = vpStrategy;
        _priceStrategy = priceStrategy;
        _productFundStrategy = productFundStrategy;
        _tradeStrategy = tradeStrategy;
    }

    public TransformationResult TransformAll(RawDataSet input)
    {
        var funds = (input.FundInstruments ?? Enumerable.Empty<FundInstrument>())
            .Select(_fundStrategy.Transform)
            .ToList();

        var products = (input.Products ?? Enumerable.Empty<Product>())
            .Select(_productStrategy.Transform)
            .ToList();

        var vps = (input.ValuationPoints ?? Enumerable.Empty<ValuationPoint>())
            .Select(_vpStrategy.Transform)
            .ToList();

        var prices = (input.Prices ?? Enumerable.Empty<Price>())
            .Select(_priceStrategy.Transform)
            .ToList();

        var productFunds = (input.ProductFunds ?? Enumerable.Empty<ProductFund>())
            .Select(_productFundStrategy.Transform)
            .ToList();

        var trades = (input.Trades ?? Enumerable.Empty<Trades>())
            .Select(_tradeStrategy.Transform)
            .ToList();
        
        
        return new TransformationResult
        {

            FundInstruments = funds,

            Products = products,

            ValuationPoints = vps,

            Prices = prices,

            ProductFunds = productFunds,

            Trades = trades,
        };
    }
}