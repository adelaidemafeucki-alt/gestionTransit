using GestionTransit.Data; using GestionTransit.Models;
namespace GestionTransit.Services;
public sealed class StatistiquesService(DepotMemoire depot)
{
 public int Total=>depot.Colis.Count; public int Clients=>depot.Clients.Count; public int Enregistres=>depot.Colis.Count(c=>c.Statut==StatutColis.Enregistre); public int EnTransit=>depot.Colis.Count(c=>c.Statut==StatutColis.EnTransit); public int Arrives=>depot.Colis.Count(c=>c.Statut==StatutColis.Arrive); public int Livres=>depot.Colis.Count(c=>c.Statut==StatutColis.Livre); public int NonPayes=>depot.Colis.Count(c=>!c.EstPaye); public int NombrePaiements=>depot.Paiements.Count; public decimal TotalEncaisse=>depot.Paiements.Sum(p=>p.Montant);
}
