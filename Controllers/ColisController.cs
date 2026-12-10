using GestionTransit.Data;
using GestionTransit.Models;
using GestionTransit.Services;
using GestionTransit.Views;
using GestionTransit.Helpers;

namespace GestionTransit.Controllers;

public sealed class ColisController(
    DepotMemoire depot,
    ClientService clients,
    ColisService service,
    ColisView view,
    DocumentPdfService pdf)
{
    public void Menu()
    {
        while (true)
        {
            ConsoleUI.Header("Gestion des colis");
            Console.WriteLine("  [1] Enregistrer un colis\n  [2] Consulter tous les colis\n  [3] Consulter les détails\n  [4] Générer un bordereau PDF\n  [0] Retour");
            switch (ConsoleUI.Read("Choix"))
            {
                case "1": Enregistrer(); break;
                case "2": view.Liste(depot.Colis); ConsoleUI.Pause(); break;
                case "3": AfficherDetails(); break;
                case "4": Bordereau(); break;
                case "0": return;
                default: ConsoleUI.Error("Choix invalide."); ConsoleUI.Pause(); break;
            }
        }
    }

    private void Enregistrer()
    {
        try
        {
            if (depot.Clients.Count == 0)
                throw new InvalidOperationException("Aucun expéditeur enregistré. Créez d'abord le client expéditeur dans Gestion des clients.");

            ConsoleUI.Section("SÉLECTION DE L'EXPÉDITEUR (CLIENT ENREGISTRÉ)");
            ConsoleUI.Table(["ID", "Nom", "Téléphone"], depot.Clients.Select(c => new[] { c.IdClient.ToString(), c.NomComplet, c.Telephone }));
            var exp = clients.Rechercher(ConsoleUI.ReadInt("ID de l'expéditeur", 1))
                ?? throw new ArgumentException("Expéditeur introuvable.");

            ConsoleUI.Section("SAISIE DU DESTINATAIRE (PAS BESOIN D'ÊTRE CLIENT)");
            ConsoleUI.Info("Saisissez directement les coordonnées de la personne qui recevra le colis.");
            var destinataire = new Destinataire
            {
                Nom = ConsoleUI.Read("Nom du destinataire"),
                Prenom = ConsoleUI.Read("Prénom du destinataire"),
                Telephone = ConsoleUI.Read("Téléphone du destinataire"),
                Adresse = ConsoleUI.Read("Adresse du destinataire"),
                Ville = ConsoleUI.Read("Ville du destinataire")
            };

            ConsoleUI.Section("INFORMATIONS DU COLIS");
            var poids = ConsoleUI.ReadDouble("Poids en kg");
            var dep = ConsoleUI.Read("Ville de départ");
            var des = ConsoleUI.Read("Ville de destination");
            var montant = ConsoleUI.ReadDecimal("Frais en FCFA");
            Console.WriteLine("  [1] Port payé au départ\n  [2] Port dû à destination");
            var port = ConsoleUI.Read("Type de port") switch
            {
                "1" => TypePort.PortPaye,
                "2" => TypePort.PortDu,
                _ => throw new ArgumentException("Type de port invalide.")
            };

            var colis = service.Enregistrer(exp, destinataire, poids, dep, des, montant, port);
            ConsoleUI.Success($"Colis créé. Code de suivi : {colis.CodeSuivi}");
            ConsoleUI.Info("Le destinataire a été enregistré indépendamment des clients.");
            if (ConsoleUI.Read("Générer immédiatement le bordereau PDF ? (O/N)", false).Equals("O", StringComparison.OrdinalIgnoreCase))
            {
                var fichier = pdf.GenererBordereau(colis);
                ConsoleUI.Success("Bordereau PDF créé : " + fichier);
                DocumentLauncher.Ouvrir(fichier);
            }
        }
        catch (Exception e) { ConsoleUI.Error(e.Message); }
        ConsoleUI.Pause();
    }

    private void AfficherDetails()
    {
        var c = service.Rechercher(ConsoleUI.Read("Code de suivi"));
        if (c is null) ConsoleUI.Error("Colis introuvable."); else view.Details(c);
        ConsoleUI.Pause();
    }

    private void Bordereau()
    {
        var c = service.Rechercher(ConsoleUI.Read("Code de suivi"));
        if (c is null) ConsoleUI.Error("Colis introuvable.");
        else try
        {
            var f = pdf.GenererBordereau(c);
            ConsoleUI.Success("Bordereau PDF créé : " + f);
            DocumentLauncher.Ouvrir(f);
        }
        catch (Exception e) { ConsoleUI.Error(e.Message); }
        ConsoleUI.Pause();
    }
}
