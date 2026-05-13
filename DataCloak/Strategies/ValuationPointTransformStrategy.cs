using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class ValuationPointTransformStrategy : ITransformStrategy<ValuationPoint>
{
    private readonly IUidMapper _uidMapper;
    private readonly IValuationUidTransformer _uidTransformer;

    public ValuationPointTransformStrategy(IUidMapper uidMapper, IValuationUidTransformer uidTransformer)
    {
        _uidMapper = uidMapper;
        _uidTransformer = uidTransformer;
    }

    public ValuationPoint Transform(ValuationPoint source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);
        
        var newFundInstrumentUid = _uidMapper.Map(source.FundInstrumentUid);
        clone.ValuationUid = _uidTransformer.Transform(source.ValuationUid, newFundInstrumentUid);       
        clone.FundInstrumentUid = _uidMapper.Map(source.FundInstrumentUid);


        return clone;
    }
    
    private ValuationPoint Clone(ValuationPoint source)
    {
        return new ValuationPoint
        {
            ValuationUid = source.ValuationUid,
            VpDateTime = source.VpDateTime,
            FundInstrumentUid = source.FundInstrumentUid,
            BookStatus = source.BookStatus,
            Priced = source.Priced,
            UnitsInConstitution = source.UnitsInConstitution,
            Action = source.Action,
            ActionDateTime = source.ActionDateTime
        };
    }
}