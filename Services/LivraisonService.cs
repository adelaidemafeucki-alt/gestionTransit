using GestionTransit.Data; using GestionTransit.Models;
namespace GestionTransit.Services;
public sealed class LivraisonService(DepotMemoire depot,ColisService colisService)
{
    public bool Confirmer(string codeSuivi,string agent,out string message)
    {
        var colis=colisService.Rechercher(codeSuivi);
        if(colis is null){message="Colis introuvable.";return false;}
        if(!colisService.ConfirmerLivraison(colis,agent,out message))return false;
        depot.Livraisons.Add(new Livraison{IdLivraison=depot.Livraisons.Count+1,CodeSuivi=colis.CodeSuivi,DateLivraison=DateTime.Now,StatutConfirmation=true,ConfirmePar=agent});
        return true;
    }
}
