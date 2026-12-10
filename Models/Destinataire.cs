namespace GestionTransit.Models;

/// <summary>Personne qui reçoit un colis. Elle n'a pas besoin d'être un client inscrit.</summary>
public sealed class Destinataire
{
    public int IdDestinataire { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Adresse { get; set; } = "";
    public string Ville { get; set; } = "";
    public string NomComplet => $"{Prenom} {Nom}".Trim();
    public override string ToString() => $"DEST-{IdDestinataire:000} | {NomComplet} | {Telephone}";
}
