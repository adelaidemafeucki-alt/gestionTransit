// File: gestionTransit/Controllers/SuiviColisController.cs
// File: Controllers/SuiviColisController.cs
using Gestion_transit.Models;
using Gestion_transit.Services;

namespace Gestion_transit.Controllers;

public class SuiviColisController{
    private readonly SuiviColisService _service;

    public SuiviColisController(SuiviColisService service){
        _service = service;
    }
    

    //==========================MODIFIER LE STATUT================================

    public bool ModifierStatut(string codeSuivi, StatutColis nouveauStatut, out string message){
        if(string.IsNullOrWhiteSpace(codeSuivi)){
            message = "le code de suivi est obligatoire";
            return false;
        }
        return _service.ModifierStatut(codeSuivi, nouveauStatut, out message);
    }

    //=====================HISTORIQUE DU STATUT====================================

    public List<HistoriqueStatut>?ConsulterHistorique(string codeSuivi){
        if(string.IsNullOrWhiteSpace(codeSuivi)){
            return null;
        }
        return _service.ConsulterHistorique(codeSuivi);
    }


    

    public StatutColis? ConvertirChoixEnStatut(string choix){
        return choix switch{
            "1" =>StatutColis.Enregistre,
            "2" =>StatutColis.EnTransit,
            "3" =>StatutColis.Arrive,
            "4" =>StatutColis.Livre,
            _=> null
        } ;
    }
}