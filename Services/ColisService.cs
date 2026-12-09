using GestionTransit.Models;

namespace GestionTransit.Services;

public sealed class ColisService
{
    private readonly List<Colis> _colis = [];
    private int _prochainId = 1;

    public Colis EnregistrerColis(
        string expediteur,
        string destinataire,
        decimal poids,
        decimal montant)
    {
        if (string.IsNullOrWhiteSpace(expediteur))
            throw new ArgumentException("Le nom de l'expéditeur est obligatoire.");

        if (string.IsNullOrWhiteSpace(destinataire))
            throw new ArgumentException("Le nom du destinataire est obligatoire.");

        if (expediteur.Trim().Length > 50)
            throw new ArgumentException("Le nom de l'expéditeur ne doit pas dépasser 50 caractères.");

        if (destinataire.Trim().Length > 50)
            throw new ArgumentException("Le nom du destinataire ne doit pas dépasser 50 caractères.");

        if (poids <= 0)
            throw new ArgumentException("Le poids doit être supérieur à zéro.");

        if (montant < 0)
            throw new ArgumentException("Le montant ne peut pas être négatif.");

        int id = _prochainId;
        string codeSuivi = $"TRK-{id:D4}";

        var nouveauColis = new Colis(
            id, codeSuivi, expediteur, destinataire, poids, montant);

        _colis.Add(nouveauColis);
        _prochainId++;

        return nouveauColis;
    }

    public IReadOnlyList<Colis> ObtenirTousLesColis() => _colis.AsReadOnly();

    public int ObtenirNombreColis() => _colis.Count;
}
