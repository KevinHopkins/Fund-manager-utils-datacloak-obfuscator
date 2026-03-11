namespace DataCloak.Models;

#nullable disable

public class ValuationPoint
{
    public string ValuationUid { get; set; }
    public string VpDateTime { get; set; }
    public string FundInstrumentUid { get; set; }
    public string BookStatus { get; set; }
    public string Priced { get; set; }
    public string UnitsInConstitution { get; set; }
    public string Action { get; set; }
    public string ActionDateTime { get; set; }
}