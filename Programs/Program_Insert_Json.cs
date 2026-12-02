using JornalDaRadical.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace JornalDaRadical.Programs;

public static class Program_Insert_Json
{
    private static readonly IConfiguration _configuration;

    static Program_Insert_Json()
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
        //database.CreateCollection("noticias");
        
        try
        {
            var noticia = NoticiaFactory.CriarNoticia();
            var noticiaJson = noticia.ToJson();
            collection.InsertOne(noticiaJson);
            Console.WriteLine("Noticia incluida com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocorreu um erro ao tentar inserir o JSON como string:");
            Console.WriteLine(ex.Message);
        }
    }
}
