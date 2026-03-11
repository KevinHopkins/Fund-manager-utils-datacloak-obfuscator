namespace DataCloak;

class Program
{
    
    private const string DevConnectionString = "server=presight.dev.kea.ifdsfs.com;Port=5432;User ID=presight;Password=dahF1vx!;Database=presight;Pooling=true;Connection Lifetime=0";
    private const string StageConnectionString = "";
    private const string ProdConnectionString = "";
    
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to DataCloak");
        Console.WriteLine();
        Console.WriteLine("DataCloak is a secure data extraction and masking tool for development environments.");
        Console.WriteLine("It samples production data, preserves foreign-key relationships, sanitizes sensitive information, and exports sanitized datasets for safe use in Dev or Stage databases.");
        
        
        
    }
}