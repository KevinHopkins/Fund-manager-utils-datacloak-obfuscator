using DataCloak.Abstractions;

namespace DataCloak.Configuration;

public class TargetTableNames : TableNames, ITargetTableNames
{
    public TargetTableNames(string bpo, string org) : base(bpo, org)
    {
    }
}