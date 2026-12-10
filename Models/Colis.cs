namespace GestionTransit.Models;

public sealed class Colis
{
    public int IdColis { get; set; }
    public string CodeSuivi { get; set; } = "";
    public Client Expediteur { get; set; } = new();
    public Destinataire Destinataire { get; set; } = new();
    public double Poids { get; set; }
    public string VilleDepart { get; set; } = "";
    public string VilleDestination { get; set; } = "";
    public DateTime DateEnregistrement { get; set; } = DateTime.Now;
    public decimal Montant { get; set; }
    public bool EstPaye { get; set; }
    public StatutColis Statut { get; set; } = StatutColis.Enregistre;
    public TypePort TypePort { get; set; } = TypePort.PortPaye;
    public List<HistoriqueStatut> Historique { get; set; } = new();
    public List<Paiement> Paiements { get; set; } = new();
}
