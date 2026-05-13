using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class PriceTransformStrategy : ITransformStrategy<Price>
{
    private readonly IUidMapper _uidMapper;
    private readonly IDeterministicHasher _hasher;
    private readonly IPriceUidTransformer _priceUidTransformer;

    public PriceTransformStrategy(IUidMapper uidMapper, IDeterministicHasher hasher,  IPriceUidTransformer priceUidTransformer)
    {
        _uidMapper = uidMapper;
        _hasher = hasher;
        _priceUidTransformer = priceUidTransformer;
    }
    
    public Price Transform(Price source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);

        var newPriceUid = _uidMapper.Map(source.PriceUid);
        var newValuationUid = _uidMapper.Map(source.ValuationUid);
        
        clone.PriceUid = _priceUidTransformer.TransformPriceUid(source.PriceUid, newPriceUid);
        clone.ValuationUid = _priceUidTransformer.TransformValuationUid(source.ValuationUid, newValuationUid);

        if (decimal.TryParse(source.PriceAmount, out var price))
        {
            var noise = _hasher.GetDecimal(source.PriceUid + ":price", -0.01m, 0.01m);
            clone.PriceAmount = (Math.Floor((price + noise) * 100m) / 100m).ToString("0.00");
        }

        return clone;
    }
    
    private Price Clone(Price source)
    {

        return new Price
        {
            PriceUid = source.PriceUid,
            PriceAmount = source.PriceAmount,
            PricedXD = source.PricedXD,
            ValuationUid = source.ValuationUid,
            PriceType = source.PriceType,
            Action = source.Action,
            ActionDateTime = source.ActionDateTime
        };
    }
}