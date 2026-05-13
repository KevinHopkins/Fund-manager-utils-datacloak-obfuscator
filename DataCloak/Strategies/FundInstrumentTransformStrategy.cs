using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class FundInstrumentTransformStrategy : ITransformStrategy<FundInstrument>
{
    private readonly IUidMapper _uidMapper;
    private readonly ITextObfuscator _obfuscator;

    public FundInstrumentTransformStrategy(IUidMapper uidMapper, ITextObfuscator obfuscator)
    {
        _uidMapper = uidMapper;
        _obfuscator = obfuscator;
    }
    
    public FundInstrument Transform(FundInstrument source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);

        clone.FundInstrumentUid = _uidMapper.Map(source.FundInstrumentUid);
        clone.FundInstrumentId = _uidMapper.Map(source.FundInstrumentId);
        clone.FundInstrumentCode = _uidMapper.Map(source.FundInstrumentCode);
        clone.InternalTaFundCode = _uidMapper.Map(source.InternalTaFundCode);
        clone.FundInstrumentName  = _obfuscator.ObfuscateFundName(source.FundInstrumentName);
        clone.FundDescription = _obfuscator.ObfuscateDescription(source.FundDescription);

        return clone;
    }
    
    private FundInstrument Clone(FundInstrument source)
    {

        return new FundInstrument
        {
            FundInstrumentUid = source.FundInstrumentUid,
            ExternalLegalRef = source.ExternalLegalRef,
            LegalEntityType = source.LegalEntityType,
            LegalEntityDescription = source.LegalEntityDescription,
            InternalLegalRef = source.InternalLegalRef,
            LegalEntityName = source.LegalEntityName,
            Denomination = source.Denomination,
            InternalTaFundCode = source.InternalTaFundCode,
            FundDescription = source.FundDescription,
            FundInstrumentCode = source.FundInstrumentCode,
            FundInstrumentType = source.FundInstrumentType,
            FundInstrumentId = source.FundInstrumentId,
            FundInstrumentName = source.FundInstrumentName,
            UnitType = source.UnitType,
            DefaultPriceType = source.DefaultPriceType,
            CashInstrument = source.CashInstrument,
            VpCutOff = source.VpCutOff,
            VpCutOffPeriod = source.VpCutOffPeriod,
            IsoCurrency = source.IsoCurrency,
            SinglePriced = source.SinglePriced,
            SuspensionDateTime = source.SuspensionDateTime,
            TerminationDateTime = source.TerminationDateTime
        };
    }
}