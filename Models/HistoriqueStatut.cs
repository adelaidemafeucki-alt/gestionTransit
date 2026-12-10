namespace GestionTransit.Models;

public sealed class HistoriqueStatut
{
    public StatutColis AncienStatut { get; set; }
    public StatutColis NouveauStatut { get; set; }
    public DateTime DateModification { get; set; } = DateTime.Now;
    public string ModifiePar { get; set; } = "";
}
