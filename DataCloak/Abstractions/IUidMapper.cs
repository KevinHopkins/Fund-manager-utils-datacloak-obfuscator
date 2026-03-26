namespace DataCloak.Abstractions;

public interface IUidMapper
{
    string Map(string originalUid);
}