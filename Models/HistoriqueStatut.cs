// File: gestionTransit/Models/HistoriqueStatut.cs
// File: Models/HistoriqueStatut.cs
namespace Gestion_transit.Models;
public class HistoriqueStatut{
    public StatutColis AncienStatut {get; set;}
    public StatutColis NouveauStatut {get; set;}
    public DateTime DateModification {get; set;}

    public HistoriqueStatut(StatutColis ancienStatut, StatutColis nouveauStatut){
        AncienStatut = ancienStatut;
        NouveauStatut = nouveauStatut;
        DateModification = DateTime.Now;
    }
}