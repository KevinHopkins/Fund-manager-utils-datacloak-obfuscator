namespace DataCloak.Configuration;

public class RawDataOptions
{
    public string[] Currencies { get; set; } = [];
    public int TradesPerCurrency { get; set; } = 2;
}