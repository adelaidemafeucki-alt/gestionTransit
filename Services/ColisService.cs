using GestionTransit.Models;
using GestionTransit.Data;

namespace GestionTransit.Services;

public sealed class ColisService(DepotMemoire depot)
{
    public Colis Enregistrer(Client expediteur, Destinataire destinataire, double poids, string depart, string destination, decimal montant, TypePort typePort)
    {
        if (expediteur is null || destinataire is null) throw new ArgumentException("Un expéditeur et un destinataire sont obligatoires.");
        if (string.IsNullOrWhiteSpace(destinataire.Nom) || string.IsNullOrWhiteSpace(destinataire.Prenom) || string.IsNullOrWhiteSpace(destinataire.Telephone) || string.IsNullOrWhiteSpace(destinataire.Adresse) || string.IsNullOrWhiteSpace(destinataire.Ville))
            throw new ArgumentException("Les informations du destinataire sont obligatoires.");
        destinataire.IdDestinataire = depot.ProchainIdDestinataire;
        depot.Destinataires.Add(destinataire);
        if (poids <= 0) throw new ArgumentException("Le poids doit être supérieur à zéro (RG04).");
        if (montant < 0) throw new ArgumentException("Le montant ne peut pas être négatif (RG05).");
        if (string.IsNullOrWhiteSpace(depart) || string.IsNullOrWhiteSpace(destination)) throw new ArgumentException("Les villes sont obligatoires.");
        var colis = new Colis { IdColis = depot.ProchainIdColis, CodeSuivi = $"TRK-{depot.ProchainIdColis:000}", Expediteur = expediteur, Destinataire = destinataire, Poids = poids, VilleDepart = depart.Trim(), VilleDestination = destination.Trim(), Montant = montant, TypePort = typePort };
        colis.Historique.Add(new() { AncienStatut = StatutColis.Enregistre, NouveauStatut = StatutColis.Enregistre, DateModification = DateTime.Now, ModifiePar = depot.UtilisateurConnecte?.NomUtilisateur ?? "Système" });
        depot.Colis.Add(colis); return colis;
    }
    public Colis? Rechercher(string code) => depot.Colis.FirstOrDefault(c => c.CodeSuivi.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
    public bool ModifierStatut(Colis colis, StatutColis nouveau, string agent, out string message)
    {
        if (colis.Statut == StatutColis.Livre) { message = "Un colis déjà livré ne peut plus être modifié (RG10)."; return false; }
        if ((int)nouveau != (int)colis.Statut + 1) { message = "Progression invalide. Respectez : Enregistré → En transit → Arrivé → Livré (RG07)."; return false; }
        if (nouveau == StatutColis.Livre) { message = "Utilisez la confirmation de livraison pour contrôler le paiement."; return false; }
        var ancien = colis.Statut; colis.Statut = nouveau;
        colis.Historique.Add(new() { AncienStatut = ancien, NouveauStatut = nouveau, DateModification = DateTime.Now, ModifiePar = agent });
        message = "Statut mis à jour."; return true;
    }
    public bool ConfirmerLivraison(Colis colis, string agent, out string message)
    {
        if (colis.Statut != StatutColis.Arrive) { message = "Livraison refusée : le colis doit d'abord être arrivé à destination (RG08)."; return false; }
        if (!colis.EstPaye) { message = "Livraison refusée : les frais doivent être réglés avant la remise (RG09)."; return false; }
        colis.Statut = StatutColis.Livre;
        colis.Historique.Add(new() { AncienStatut = StatutColis.Arrive, NouveauStatut = StatutColis.Livre, DateModification = DateTime.Now, ModifiePar = agent });
        message = "Livraison confirmée avec succès."; return true;
    }
}
