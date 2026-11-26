using System;

namespace JornalDaRadical.models;

public class Comentario
{
    public string Texto { get; set; }
    public int Curtidas { get; set; }
    public string Usuario { get; set; }
    public DateTime Data { get; set; }
}
