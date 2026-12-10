using GestionTransit.Data;
using GestionTransit.Helpers;
using GestionTransit.Services;
using GestionTransit.Views;

namespace GestionTransit.Controllers;
public sealed class AuthController(DepotMemoire depot, AuthentificationService service, AccueilView view)
{
    public bool Connexion()
    {
        var (nom, mdp) = view.Connexion();
        var utilisateur = service.SeConnecter(nom, mdp);
        if (utilisateur is null)
        {
            ConsoleUI.Error("Identifiants incorrects, compte inexistant ou compte administrateur non approuvé.");
            ConsoleUI.Pause();
            return false;
        }
        depot.UtilisateurConnecte = utilisateur;
        ConsoleUI.Success($"Bienvenue {utilisateur.NomUtilisateur} ! Profil : {utilisateur.Role}.");
        ConsoleUI.Pause();
        return true;
    }

    public void Inscription()
    {
        try
        {
            var (nom, mdp, confirmation, role) = view.Inscription();
            if (mdp != confirmation) throw new ArgumentException("Les deux mots de passe ne correspondent pas.");
            if (role == "1")
            {
                var u = service.InscrireAgent(nom, mdp);
                ConsoleUI.Success($"Compte Agent « {u.NomUtilisateur} » créé. Vous pouvez vous connecter.");
            }
            else
            {
                var u = service.DemanderCompteAdministrateur(nom, mdp);
                ConsoleUI.Success($"Demande Administrateur enregistrée (ID {u.IdUtilisateur}). Elle devra être approuvée par un administrateur existant.");
            }
        }
        catch (Exception ex) { ConsoleUI.Error(ex.Message); }
        ConsoleUI.Pause();
    }

    public void ConfigurerPremierAdministrateur()
    {
        while (!depot.PremierAdministrateurCree)
        {
            try
            {
                var (nom, mdp, confirmation) = view.PremierAdministrateur();
                if (mdp != confirmation) throw new ArgumentException("Les deux mots de passe ne correspondent pas.");
                var admin = service.CreerPremierAdministrateur(nom, mdp);
                ConsoleUI.Success($"Compte administrateur principal « {admin.NomUtilisateur} » créé.");
                ConsoleUI.Pause();
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); ConsoleUI.Pause(); }
        }
    }

    public void Deconnexion() => service.Deconnecter();
}
