using Gestion_transit.Models;
using System.Collections.Generic;
using System.Linq;


namespace Gestion_transit.Services;

//contoleurs calcul des statistiques'
public class Statistique
{
    private readonly List<Colis> _colis; // Liste des colis pour les statistiques

    public Statistique(List<Colis> colis)
    {
        _colis = colis;
    }

    public int NombreTotalColis() => _colis.Count;
    public int NombreEnTransit() => _colis.Count(c => c.statut == StatutColis.EnTransit);
    public int NombreArrives() => _colis.Count(c => c.statut == StatutColis.Arrive);
    public int NombreLivres() => _colis.Count(c => c.statut == StatutColis.Livre);
    public int NombreNonPayes() => _colis.Count(c => !c.EstPaye);

    //sommes des montants des colis dont le montant est enregistre
    public decimal MontantTotalPaiements() => _colis.Where(c => c.EstPaye).Sum(c => c.Montant);
}

public class MenuStatistique()
{
    private readonly Statistique _statistique;
    public MenuStatistique(List<Colis> colis)
    {
        _statistique = new Statistique(colis);
    }
    public void Afficher()
    {
        Console.Clear();
        Console.WriteLine("STATISTIQUES DES COLIS");
        Console.WriteLine("======================");
        Console.WriteLine($"Nombre total de colis : {_statistique.NombreTotalColis()}");
        Console.WriteLine($"Nombre de colis en transit : {_statistique.NombreEnTransit()}");
        Console.WriteLine($"Nombre de colis arrivés : {_statistique.NombreArrives()}");
        Console.WriteLine($"Nombre de colis livrés : {_statistique.NombreLivres()}");
        Console.WriteLine($"Nombre de colis non payés : {_statistique.NombreNonPayes()}");
        Console.WriteLine($"Montant total des paiements : {_statistique.MontantTotalPaiements():N0} FCFA");
        Console.WriteLine("Appuyez sur une touche pour revenir au menu principal...");
        Console.ReadKey();
    }
}