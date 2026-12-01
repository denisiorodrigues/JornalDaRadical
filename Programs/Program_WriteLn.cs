using JornalDaRadical.Models;

namespace JornalDaRadical.Programs;

public static class Program_WriteLn
{
    public static void Executar()
    {
        var Noticia = new Noticia
        {
            Titulo = "Brasil bate Equador",
            Texto = "No Maracanã, Brasil vence o Equador por 2X0 ...",
            DataPublicacao = DateTime.Parse("2023-08-10T15:32:00Z"),
            Tags = new List<string> { "esporte", "brasil" },
            Jornalistas = new List<Jornalista>
            {
                new Jornalista { Nome = "Maria" }
            },
            Comentarios = new List<Comentario>
            {
                new Comentario
                {
                    Texto = "Grande Jogo !",
                    Curtidas = 0,
                    Usuario = "Carlos",
                    Data = DateTime.Parse("2023-08-10T18:42:00Z")
                }
            },
            Anexos = new List<Anexo>
            {
                new Anexo
                {
                    NomeArquivo = "foto-jogo.jpg",
                    Url = "https://meusite.com.br/fotos/foto-jogo.jpg",
                    Tamanho = 204800,
                    Tipo = "imagem/jpg",
                    Cliques = 0
                }
            },
        };

        Console.WriteLine("Notícia criada:");
        Console.WriteLine($"Título: {Noticia.Titulo}");
        Console.WriteLine($"Data: {Noticia.DataPublicacao}");
        Console.WriteLine($"Texto: {Noticia.Texto}");
        Console.WriteLine($"Tags: {string.Join(", ", Noticia.Tags)}");
        Console.WriteLine($"Jornalista(s): {string.Join(", ", Noticia.Jornalistas.ConvertAll(j => j.Nome))}");
        Console.WriteLine($"Visualizações: {Noticia.Visualizacoes}");
        Console.WriteLine($"Gostei: {Noticia.Gostei} / Não Gostei: {Noticia.NaoGostei}");
        Console.WriteLine($"Tempo médio de leitura: {Noticia.TempoMedioLeitura} min");
        Console.WriteLine($"Total de comentários: {Noticia.TotalComentarios}");
        Console.WriteLine($"Anexos: {string.Join(", ", Noticia.Anexos.ConvertAll(a => a.NomeArquivo))}");
    }
}
