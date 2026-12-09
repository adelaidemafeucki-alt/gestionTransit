namespace GestionTransit.Models;

public sealed class Colis
{
    public int IdColis { get; }
    public string CodeSuivi { get; }
    public string NomExpediteur { get; }
    public string NomDestinataire { get; }
    public decimal Poids { get; }
    public decimal Montant { get; }
    public DateTime DateEnregistrement { get; }

    public Colis(
        int idColis,
        string codeSuivi,
        string nomExpediteur,
        string nomDestinataire,
        decimal poids,
        decimal montant)
    {
        if (idColis <= 0)
            throw new ArgumentOutOfRangeException(nameof(idColis));

        if (string.IsNullOrWhiteSpace(codeSuivi))
            throw new ArgumentException("Le code de suivi est obligatoire.");

        if (string.IsNullOrWhiteSpace(nomExpediteur))
            throw new ArgumentException("Le nom de l'expéditeur est obligatoire.");

        if (string.IsNullOrWhiteSpace(nomDestinataire))
            throw new ArgumentException("Le nom du destinataire est obligatoire.");

        if (poids <= 0)
            throw new ArgumentOutOfRangeException(nameof(poids), "Le poids doit être supérieur à zéro.");

        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant ne peut pas être négatif.");

        IdColis = idColis;
        CodeSuivi = codeSuivi.Trim();
        NomExpediteur = nomExpediteur.Trim();
        NomDestinataire = nomDestinataire.Trim();
        Poids = poids;
        Montant = montant;
        DateEnregistrement = DateTime.Now;
    }
}
