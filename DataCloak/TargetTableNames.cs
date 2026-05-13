using DataCloak.Abstractions;

namespace DataCloak;

public class TargetTableNames : TableNames, ITargetTableNames
{
    public TargetTableNames(string bpo, string org) : base(bpo, org)
    {
    }
}