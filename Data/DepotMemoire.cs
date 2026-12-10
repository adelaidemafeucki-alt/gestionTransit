using GestionTransit.Models;
namespace GestionTransit.Data;
/// <summary>Stockage volatil partagé : aucune base de données ni persistance fichier.</summary>
public sealed class DepotMemoire
{
    public List<Client> Clients { get; } = [];
    public List<Destinataire> Destinataires { get; } = [];
    public List<Colis> Colis { get; } = [];
    public List<Utilisateur> Utilisateurs { get; } = [];
    public List<Paiement> Paiements { get; } = [];
    public List<Livraison> Livraisons { get; } = [];
    public Utilisateur? UtilisateurConnecte { get; set; }
    public int ProchainIdClient => Clients.Count == 0 ? 1 : Clients.Max(x => x.IdClient) + 1;
    public int ProchainIdDestinataire => Destinataires.Count == 0 ? 1 : Destinataires.Max(x => x.IdDestinataire) + 1;
    public int ProchainIdColis => Colis.Count == 0 ? 1 : Colis.Max(x => x.IdColis) + 1;
    public int ProchainIdPaiement => Paiements.Count == 0 ? 1 : Paiements.Max(x => x.IdPaiement) + 1;
    public int ProchainIdUtilisateur => Utilisateurs.Count == 0 ? 1 : Utilisateurs.Max(x => x.IdUtilisateur) + 1;
    public bool PremierAdministrateurCree => Utilisateurs.Any(u => u.Role == RoleUtilisateur.Administrateur && u.EstApprouve);
}
