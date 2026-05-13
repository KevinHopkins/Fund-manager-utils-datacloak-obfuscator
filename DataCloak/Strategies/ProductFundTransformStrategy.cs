using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class ProductFundTransformStrategy : ITransformStrategy<ProductFund>
{
    private readonly IUidMapper _uidMapper;

    public ProductFundTransformStrategy(IUidMapper uidMapper)
    {
        _uidMapper = uidMapper;
    }

    public ProductFund Transform(ProductFund source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);

        clone.ProductUid = _uidMapper.Map(source.ProductUid);
        clone.FundInstrumentUid = _uidMapper.Map(source.FundInstrumentUid);

        return clone;
    }

    private ProductFund Clone(ProductFund source)
    {
        return new ProductFund
        {
            ProductUid = source.ProductUid,
            FundInstrumentUid = source.FundInstrumentUid
        };
    }
}