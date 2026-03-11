namespace DataCloak;

class Program
{
    
    private const string DevConnectionString = "";
    private const string StagedConnectionString = "";
    private const string ProdConnectionString = "";
    
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to DataCloak");
        Console.WriteLine();
        Console.WriteLine("DataCloak is a secure data extraction and masking tool for development environments.");
        Console.WriteLine("It samples production data, preserves foreign-key relationships, sanitizes sensitive information, and exports sanitized datasets for safe use in Dev or Stage databases.");
        
        
    }
}