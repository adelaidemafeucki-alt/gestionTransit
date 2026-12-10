namespace GestionTransit.Models;

public sealed class Client
{
    public int IdClient { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Adresse { get; set; } = "";
    public string NomComplet => $"{Prenom} {Nom}".Trim();
    public override string ToString() => $"CL-{IdClient:000} | {NomComplet} | {Telephone}";
}
