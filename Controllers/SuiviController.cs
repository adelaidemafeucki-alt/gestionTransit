using GestionTransit.Data;
using GestionTransit.Helpers;
using GestionTransit.Models;
using GestionTransit.Services;
using GestionTransit.Views;

namespace GestionTransit.Controllers;

/// <summary>Contrôleur MVC de recherche, filtrage et suivi des colis.</summary>
public sealed class SuiviController(
    DepotMemoire depot,
    ColisService service,
    SuiviView view,
    DocumentPdfService pdf)
{
    public void Menu()
    {
        while (true)
        {
            view.Menu(depot.Colis.Count,
                depot.Colis.Count(c => c.Statut == StatutColis.Enregistre),
                depot.Colis.Count(c => c.Statut == StatutColis.EnTransit),
                depot.Colis.Count(c => c.Statut == StatutColis.Arrive),
                depot.Colis.Count(c => c.Statut == StatutColis.Livre),
                depot.Colis.Count(c => !c.EstPaye));

            switch (ConsoleUI.Read("Votre choix"))
            {
                case "1": Rechercher(); break;
                case "2": view.Liste(depot.Colis, "Registre complet des colis"); ConsoleUI.Pause(); break;
                case "3": FiltrerParStatut(); break;
                case "4": view.Liste(depot.Colis.Where(c => !c.EstPaye), "Colis non payés"); ConsoleUI.Pause(); break;
                case "5": ChangerStatut(); break;
                case "6": ConsulterHistorique(); break;
                case "7": GenererBordereau(); break;
                case "0": return;
                default: ConsoleUI.Error("Choix invalide. Sélectionnez une option du menu."); ConsoleUI.Pause(); break;
            }
        }
    }

    private void Rechercher()
    {
        ConsoleUI.Header("Recherche d'un colis", "CODE DE SUIVI • CLIENT • DESTINATION");
        var terme = ConsoleUI.Read("Saisir le code, le nom du client ou la destination").Trim();
        var resultats = depot.Colis.Where(c =>
            c.CodeSuivi.Contains(terme, StringComparison.OrdinalIgnoreCase) ||
            c.Expediteur.NomComplet.Contains(terme, StringComparison.OrdinalIgnoreCase) ||
            c.Destinataire.NomComplet.Contains(terme, StringComparison.OrdinalIgnoreCase) ||
            c.VilleDestination.Contains(terme, StringComparison.OrdinalIgnoreCase)).ToList();

        if (resultats.Count == 0)
        {
            ConsoleUI.Error("Aucun colis ne correspond à votre recherche."); ConsoleUI.Pause(); return;
        }
        view.Liste(resultats, "Résultats de recherche");
        if (resultats.Count == 1) { AfficherActions(resultats[0]); return; }

        var code = ConsoleUI.Read("Code du colis à consulter (Entrée pour revenir)", false);
        if (string.IsNullOrWhiteSpace(code)) return;
        var colis = service.Rechercher(code);
        if (colis is null || !resultats.Contains(colis))
        { ConsoleUI.Error("Ce code ne figure pas dans les résultats affichés."); ConsoleUI.Pause(); return; }
        AfficherActions(colis);
    }

    private void FiltrerParStatut()
    {
        ConsoleUI.Header("Filtrer les colis", "SÉLECTIONNER UN STATUT");
        Console.WriteLine("  [1] En attente / Enregistré\n  [2] En transit\n  [3] Arrivé\n  [4] Livré\n  [0] Retour");
        var choix = ConsoleUI.Read("Votre choix");
        if (choix == "0") return;
        StatutColis? statut = choix switch
        {
            "1" => StatutColis.Enregistre, "2" => StatutColis.EnTransit,
            "3" => StatutColis.Arrive, "4" => StatutColis.Livre, _ => null
        };
        if (statut is null) { ConsoleUI.Error("Filtre invalide."); ConsoleUI.Pause(); return; }
        view.Liste(depot.Colis.Where(c => c.Statut == statut.Value), $"Colis : {SuiviView.LibelleStatut(statut.Value)}");
        ConsoleUI.Pause();
    }

    private void ChangerStatut()
    {
        ConsoleUI.Header("Modification du statut", "PROGRESSION CONTRÔLÉE DU COLIS");
        var colis = service.Rechercher(ConsoleUI.Read("Code de suivi"));
        if (colis is null) { ConsoleUI.Error("Colis introuvable."); ConsoleUI.Pause(); return; }
        view.Details(colis);
        if (colis.Statut == StatutColis.Livre)
        { ConsoleUI.Error("Ce colis est déjà livré. Son statut est définitif."); ConsoleUI.Pause(); return; }
        if (colis.Statut == StatutColis.Arrive)
        {
            ConsoleUI.Info("Pour passer à « Livré », utilisez le module Livraisons. Le paiement sera contrôlé.");
            ConsoleUI.Pause(); return;
        }

        var prochain = colis.Statut == StatutColis.Enregistre ? StatutColis.EnTransit : StatutColis.Arrive;
        ConsoleUI.Section("CONFIRMATION DU NOUVEAU STATUT");
        Console.WriteLine($"  Statut actuel : {SuiviView.LibelleStatut(colis.Statut)}");
        Console.WriteLine($"  Statut suivant: {SuiviView.LibelleStatut(prochain)}");
        if (!ConsoleUI.Read("Tapez O pour confirmer").Equals("O", StringComparison.OrdinalIgnoreCase)) return;
        var agent = depot.UtilisateurConnecte?.NomUtilisateur ?? "Agent";
        if (service.ModifierStatut(colis, prochain, agent, out var message)) ConsoleUI.Success(message);
        else ConsoleUI.Error(message);
        ConsoleUI.Pause();
    }

    private void ConsulterHistorique()
    {
        ConsoleUI.Header("Historique d'un colis");
        var colis = service.Rechercher(ConsoleUI.Read("Code de suivi"));
        if (colis is null) ConsoleUI.Error("Colis introuvable."); else view.Details(colis);
        ConsoleUI.Pause();
    }

    private void GenererBordereau()
    {
        ConsoleUI.Header("Bordereau d'expédition PDF");
        var colis = service.Rechercher(ConsoleUI.Read("Code de suivi"));
        if (colis is null) { ConsoleUI.Error("Colis introuvable."); ConsoleUI.Pause(); return; }
        try
        {
            var fichier = pdf.GenererBordereau(colis);
            ConsoleUI.Success($"Bordereau créé : {fichier}"); DocumentLauncher.Ouvrir(fichier);
        }
        catch (Exception ex) { ConsoleUI.Error("Impossible de générer le PDF : " + ex.Message); }
        ConsoleUI.Pause();
    }

    private void AfficherActions(Colis colis)
    {
        while (true)
        {
            view.Details(colis); view.ActionsColis(colis);
            switch (ConsoleUI.Read("Votre choix"))
            {
                case "1": ChangerStatutDepuisFiche(colis); break;
                case "2": view.Historique(colis); ConsoleUI.Pause(); break;
                case "3":
                    try { var fichier = pdf.GenererBordereau(colis); ConsoleUI.Success("Bordereau créé : " + fichier); DocumentLauncher.Ouvrir(fichier); }
                    catch (Exception ex) { ConsoleUI.Error(ex.Message); }
                    ConsoleUI.Pause(); break;
                case "0": return;
                default: ConsoleUI.Error("Choix invalide."); ConsoleUI.Pause(); break;
            }
        }
    }

    private void ChangerStatutDepuisFiche(Colis colis)
    {
        if (colis.Statut == StatutColis.Livre)
        { ConsoleUI.Error("Un colis livré ne peut plus changer de statut."); ConsoleUI.Pause(); return; }
        if (colis.Statut == StatutColis.Arrive)
        { ConsoleUI.Info("Utilisez le module Livraison : le paiement sera contrôlé avant la remise."); ConsoleUI.Pause(); return; }
        var prochain = colis.Statut == StatutColis.Enregistre ? StatutColis.EnTransit : StatutColis.Arrive;
        if (ConsoleUI.Read($"Passer le colis à « {SuiviView.LibelleStatut(prochain)} » ? Tapez O").Equals("O", StringComparison.OrdinalIgnoreCase))
        {
            var agent = depot.UtilisateurConnecte?.NomUtilisateur ?? "Agent";
            if (service.ModifierStatut(colis, prochain, agent, out var message)) ConsoleUI.Success(message);
            else ConsoleUI.Error(message);
        }
        ConsoleUI.Pause();
    }
}
