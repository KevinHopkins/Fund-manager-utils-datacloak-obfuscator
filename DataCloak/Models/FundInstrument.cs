namespace DataCloak.Models;

#nullable disable

public class FundInstrument
{
    public string FundInstrumentUid { get; set; }
    public string ExternalLegalRef { get; set; }
    public string LegalEntityType { get; set; }
    public string LegalEntityDescription { get; set; }
    public string InternalLegalRef { get; set; }
    public string LegalEntityName { get; set; }
    public string Denomination { get; set; }
    public string InternalTaFundCode { get; set; }
    public string FundDescription { get; set; }
    public string FundInstrumentCode { get; set; }
    public string FundInstrumentType { get; set; }
    public string FundInstrumentId { get; set; }
    public string FundInstrumentName { get; set; }
    public string UnitType { get; set; }
    public string DefaultPriceType { get; set; }
    public string CashInstrument { get; set; }
    public string VpCutOff { get; set; }
    public string VpCutOffPeriod { get; set; }
    public string IsoCurrency { get; set; }
    public string SinglePriced { get; set; }
    public string SuspensionDateTime { get; set; }
    public string TerminationDateTime { get; set; }
}