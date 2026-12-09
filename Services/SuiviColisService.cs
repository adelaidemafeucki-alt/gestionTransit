// File: gestionTransit/Services/SuiviColisService.cs
// File: gestionTransit/Models/SuiviColisService.cs
// File: Services/SuiviColisService.cs

using Gestion_transit.Models;

namespace Gestion_transit.Services;
public class SuiviColisService{

    private readonly List<Colis> _listeColis;

    private readonly Dictionary<string, List<HistoriqueStatut>> _historiques = new();

    public  SuiviColisService(List<Colis> listeColis){

        _listeColis = listeColis;
      }


    private Colis ? RechercherColisParCode(string codeSuivi){
        foreach (Colis colis in _listeColis){
            if(colis.CodeSuivi.Equals(codeSuivi.Trim(), StringComparison.OrdinalIgnoreCase)){
                return colis;
            }
        }
        return null;
    }

    public static string LibelleStatut(StatutColis statut){
        return statut switch{
            StatutColis.Enregistre => "Enregistré",
            StatutColis.EnTransit => "En transit",
            StatutColis.Arrive => "Arrivé",
            StatutColis.Livre => "Livré",
            _=> statut.ToString()
        } ;
    }

    public bool VerifierChangementStatut(Colis colis, StatutColis nouveauStatut, out string message){
        if(colis.Statut == StatutColis.Livre){
            message = "Ce colis est déja livré : son statut ne peut plus etre modifié";
            return false;
        } 
        StatutColis StatutAttendu = (StatutColis)((int)colis.Statut + 1);

        if(nouveauStatut != StatutAttendu){
            message =$"Changement refusé : apres <<{(LibelleStatut(colis.Statut))}>> ," + $"Le statut suivant doit etre<<{(LibelleStatut(StatutAttendu))}>>.";
            return false; 
        } 
        if(nouveauStatut == StatutColis.Livre && !colis.EstPaye){
        message = "Livraison impossible : le paiement n'est pas effectué.";
        return false;
        }

        message = "";
        return true;
    }

        public bool ModifierStatut(string codeSuivi, StatutColis nouveauStatut, out string message)
    {
        Colis? colis = RechercherColisParCode(codeSuivi);

        if (colis == null)
        {
            message = "Aucun colis ne correspond à ce code de suivi.";
            return false;
        }

        if (!VerifierChangementStatut(colis, nouveauStatut, out message))
        {
            return false;
        }

        StatutColis ancienStatut = colis.Statut;
        colis.Statut = nouveauStatut;

        if (!_historiques.ContainsKey(colis.CodeSuivi))
        {
            _historiques[colis.CodeSuivi] = new List<HistoriqueStatut>();
        }
        _historiques[colis.CodeSuivi].Add(new HistoriqueStatut(ancienStatut, nouveauStatut));

        message = $"Statut modifié : « {LibelleStatut(ancienStatut)} » → « {LibelleStatut(nouveauStatut)} ».";
        return true;
    }

        public List<HistoriqueStatut>? ConsulterHistorique(string codeSuivi)
    {
        Colis? colis = RechercherColisParCode(codeSuivi);

        if (colis == null)
        {
            return null;
        }

        if (!_historiques.ContainsKey(colis.CodeSuivi))
        {
            return new List<HistoriqueStatut>();
        }

        return new List<HistoriqueStatut>(_historiques[colis.CodeSuivi]);
    }
    
}
