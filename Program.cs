using GestionTransit.Controllers;
using GestionTransit.Data;
using GestionTransit.Helpers;
using GestionTransit.Models;
using GestionTransit.Services;
using GestionTransit.Views;

namespace GestionTransit;
internal static class Program
{
    private static void Main()
    {
        ConsoleUI.Init();
        var depot = new DepotMemoire();
        var authService = new AuthentificationService(depot);
        var clientService = new ClientService(depot);
        var colisService = new ColisService(depot);
        var paiementService = new PaiementService(depot);
        var livraisonService = new LivraisonService(depot, colisService);
        var statsService = new StatistiquesService(depot);
        var pdfService = new DocumentPdfService();

        var accueil = new AccueilView();
        var auth = new AuthController(depot, authService, accueil);
        var menu = new MenuPrincipalView();
        var clientController = new ClientController(clientService, new ClientView());
        var colisController = new ColisController(depot, clientService, colisService, new ColisView(), pdfService);
        var suiviController = new SuiviController(depot, colisService, new SuiviView(), pdfService);
        var paiementController = new PaiementController(depot, colisService, paiementService, new PaiementView(), pdfService);
        var livraisonController = new LivraisonController(livraisonService, depot);
        var statsController = new StatistiquesController(statsService, new StatistiquesView());
        var utilisateurController = new UtilisateurController(depot, authService);

        bool quitter = false;
        while (!quitter)
        {
            bool premierAdmin = !depot.PremierAdministrateurCree;
            accueil.Splash(premierAdmin);
            var choix = ConsoleUI.Read("Votre choix");
            if (choix == "0") break;

            if (premierAdmin)
            {
                if (choix == "1") auth.ConfigurerPremierAdministrateur();
                else { ConsoleUI.Error("Veuillez d'abord créer le compte administrateur principal."); ConsoleUI.Pause(); }
                continue;
            }

            if (choix == "2") { auth.Inscription(); continue; }
            if (choix != "1") { ConsoleUI.Error("Choix invalide."); ConsoleUI.Pause(); continue; }
            if (!auth.Connexion()) continue;

            bool deconnecter = false;
            while (!deconnecter && !quitter)
            {
                var u = depot.UtilisateurConnecte!;
                var action = menu.Afficher(u, depot.Colis.Count, depot.Clients.Count, depot.Colis.Count(c => !c.EstPaye));
                switch (action)
                {
                    case "1": statsController.Afficher(); break;
                    case "2": clientController.Menu(); break;
                    case "3": colisController.Menu(); break;
                    case "4": suiviController.Menu(); break;
                    case "5": paiementController.Menu(); break;
                    case "6": livraisonController.Menu(); break;
                    case "7": colisController.Menu(); break;
                    case "8":
                        if (u.Role == RoleUtilisateur.Administrateur) utilisateurController.Menu();
                        else { ConsoleUI.Error("Accès réservé à l'administrateur."); ConsoleUI.Pause(); }
                        break;
                    case "D": auth.Deconnexion(); deconnecter = true; break;
                    case "0": quitter = true; break;
                    default: ConsoleUI.Error("Option inconnue."); ConsoleUI.Pause(); break;
                }
            }
        }

        ConsoleUI.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        ConsoleUI.Center("Merci d'avoir utilisé GESTION DE TRANSIT !", ConsoleUI.Width);
        Console.ResetColor();
        ConsoleUI.Center("Fin de session — les données en mémoire seront perdues.", ConsoleUI.Width);
        try { Console.CursorVisible = true; } catch { }
    }
}
