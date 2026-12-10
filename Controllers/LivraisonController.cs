using GestionTransit.Data; using GestionTransit.Services; using GestionTransit.Helpers;
namespace GestionTransit.Controllers;
public sealed class LivraisonController(LivraisonService service,DepotMemoire depot)
{
 public void Menu(){ConsoleUI.Header("Confirmation de livraison");var code=ConsoleUI.Read("Code de suivi");var ok=service.Confirmer(code,depot.UtilisateurConnecte?.NomUtilisateur??"Agent",out var msg);if(ok)ConsoleUI.Success(msg);else ConsoleUI.Error(msg);ConsoleUI.Pause();}
}
