using DataCloak.Abstractions;

namespace DataCloak;

public class SourceTableNames : TableNames, ISourceTableNames
{
    public SourceTableNames(string bpo, string org) : base(bpo, org)
    {
    }
}