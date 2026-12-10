using GestionTransit.Models;
using GestionTransit.Data;

namespace GestionTransit.Services;

public sealed class PaiementService(DepotMemoire depot)
{
    public Paiement Enregistrer(Colis colis, ModePaiement mode, string payeur, string reference = "")
    {
        if (colis.EstPaye) throw new InvalidOperationException("Ce colis est déjà payé.");
        if (colis.Montant <= 0) throw new InvalidOperationException("Aucun montant à encaisser pour ce colis.");
        var paiement = new Paiement { IdPaiement = depot.ProchainIdPaiement, CodeSuivi = colis.CodeSuivi, Montant = colis.Montant, Mode = mode, Payeur = payeur, Reference = reference.Trim(), DatePaiement = DateTime.Now };
        depot.Paiements.Add(paiement); colis.Paiements.Add(paiement); colis.EstPaye = true; return paiement;
    }
}
