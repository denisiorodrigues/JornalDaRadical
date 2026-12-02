using JornalDaRadical.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace JornalDaRadical.Programs;

public static class Program_DB
{
    private static readonly IConfiguration _configuration;

    static Program_DB()
    {
        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddUserSecrets<Program>() // Usa o UserSecretsId definido no .csproj
            .AddEnvironmentVariables()
            .Build();
    }

    public static void Executar()
    {
        var connectionString = _configuration["ConnectionStrings:DefaultConnection"];
        var client = new MongoClient(connectionString);
        var database = client.GetDatabase("JornalDaRadical");
        var collection = database.GetCollection<dynamic>("noticias");
        database.CreateCollection("noticias");
        Console.WriteLine("Banco de dados 'JornalDaRadical' e coleção 'noticias' criados com sucesso!");
    }

     public static void Dropar()
    {
        var connectionString = _configuration["ConnectionStrings:DefaultConnection"];
        var client = new MongoClient(connectionString);
        client.DropDatabase("JornalDaRadical");
        Console.WriteLine("Banco de dados 'JornalDaRadical' removido com sucesso!");
    }
}
