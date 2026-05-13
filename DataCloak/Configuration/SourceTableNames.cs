using DataCloak.Abstractions;

namespace DataCloak.Configuration;

public class SourceTableNames : TableNames, ISourceTableNames
{
    public SourceTableNames(string bpo, string org) : base(bpo, org)
    {
    }
}