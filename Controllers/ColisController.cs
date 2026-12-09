using GestionTransit.Models;
using GestionTransit.Services;

namespace GestionTransit.Controllers;

public sealed class ColisController
{
    private readonly ColisService _service;

    public ColisController(ColisService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public Colis Enregistrer(
        string expediteur,
        string destinataire,
        decimal poids,
        decimal montant)
        => _service.EnregistrerColis(expediteur, destinataire, poids, montant);

    public IReadOnlyList<Colis> AfficherTous() => _service.ObtenirTousLesColis();

    public int NombreTotal() => _service.ObtenirNombreColis();
}
