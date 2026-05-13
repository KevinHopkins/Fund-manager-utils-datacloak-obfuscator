using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class ProductTransformStrategy : ITransformStrategy<Product>
{
    private readonly IUidMapper _uidMapper;

    public ProductTransformStrategy(IUidMapper uidMapper)
    {
        _uidMapper = uidMapper;
    }

    public Product Transform(Product source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);

        clone.ProductUid = _uidMapper.Map(source.ProductUid);
        return clone;
    }

    private Product Clone(Product source)
    {

        return new Product
        {
            ProductUid = source.ProductUid,
            ProductName = source.ProductName,
            ProductCode = source.ProductCode,   
            ProductShortName =   source.ProductShortName,
            SponsorName = source.SponsorName
        };
    }

}