using System;
using System.Collections.Generic;

namespace JornalDaRadical.Models;

public class Noticia
{
    public string Titulo { get; set; }
    public string Texto { get; set; }
    public DateTime DataPublicacao { get; set; }
    public List<string> Tags { get; set; }
    public List<Jornalista> Jornalistas { get; set; }
    public List<Comentario> Comentarios { get; set; }
    public List<Anexo> Anexos { get; set; }
    public int Visualizacoes { get; set; }
    public int TotalComentarios { get; set; }
    public int Gostei { get; set; }
    public int NaoGostei { get; set; }
    public double TempoMedioLeitura { get; set; }
}
