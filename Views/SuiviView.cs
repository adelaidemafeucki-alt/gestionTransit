using GestionTransit.Helpers;
using GestionTransit.Models;
using GestionTransit.Services;

namespace GestionTransit.Views;

/// <summary>Écrans de recherche, de filtrage et de suivi des colis.</summary>
public sealed class SuiviView
{
    public void Menu(int total, int enAttente, int enTransit, int arrives, int livres, int nonPayes)
    {
        ConsoleUI.Header("Suivi et recherche des colis", "ESPACE DE GESTION DES COLIS");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  ★ COLIS ENREGISTRÉS : {total}   •   NON PAYÉS : {nonPayes} ★");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  TABLEAU DE BORD  •  SUIVI ET ENREGISTREMENT DES ENVOIS");
        Console.ResetColor();
        ConsoleUI.Section("RÉPARTITION DES COLIS");
        Console.WriteLine($"  En attente : {enAttente}    En transit : {enTransit}    Arrivés : {arrives}    Livrés : {livres}");
        ConsoleUI.Section("MENU PRINCIPAL");
        Option("1", "RECHERCHER UN COLIS", "Par code de suivi, client ou destination", ConsoleColor.Cyan);
        Option("2", "CONSULTER TOUS LES COLIS", "Afficher le registre complet", ConsoleColor.Yellow);
        Option("3", "FILTRER PAR STATUT", "En attente, en transit, arrivé ou livré", ConsoleColor.Cyan);
        Option("4", "COLIS NON PAYÉS", "Afficher les envois dont les frais restent à régler", ConsoleColor.Yellow);
        Option("5", "MODIFIER LE STATUT", "Faire évoluer le colis selon les règles de transit", ConsoleColor.Cyan);
        Option("6", "CONSULTER L'HISTORIQUE", "Voir les changements de statut et leurs dates", ConsoleColor.Yellow);
        Option("7", "GÉNÉRER UN BORDEREAU PDF", "Créer le document d'expédition d'un colis", ConsoleColor.Cyan);
        Option("0", "RETOUR AU MENU PRINCIPAL", "Quitter cet espace de gestion", ConsoleColor.Red);
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("\n  " + new string('═', Math.Max(24, ConsoleUI.Width - 6)));
        Console.ResetColor();
    }

    public void Liste(IEnumerable<Colis> colis, string titre)
    {
        var liste = colis.ToList();
        ConsoleUI.Header(titre, $"{liste.Count} résultat(s)");
        ConsoleUI.Table(["CODE", "EXPÉDITEUR", "DESTINATAIRE", "DESTINATION", "STATUT", "PAIEMENT"],
            liste.Select(c => new[] { c.CodeSuivi, c.Expediteur.NomComplet, c.Destinataire.NomComplet,
                c.VilleDestination, LibelleStatut(c.Statut), c.EstPaye ? "PAYÉ" : "NON PAYÉ" }));
    }

    public void Details(Colis c)
    {
        ConsoleUI.Header("Fiche détaillée du colis", $"CODE DE SUIVI : {c.CodeSuivi}");
        ConsoleUI.Section("EXPÉDITEUR");
        Console.WriteLine($"  Nom       : {c.Expediteur.NomComplet}\n  Téléphone : {c.Expediteur.Telephone}\n  Adresse   : {c.Expediteur.Adresse}");
        ConsoleUI.Section("DESTINATAIRE");
        Console.WriteLine($"  Nom       : {c.Destinataire.NomComplet}\n  Téléphone : {c.Destinataire.Telephone}\n  Adresse   : {c.Destinataire.Adresse}");
        ConsoleUI.Section("INFORMATIONS DU TRANSPORT");
        Console.WriteLine($"  Trajet       : {c.VilleDepart}  →  {c.VilleDestination}");
        Console.WriteLine($"  Poids        : {c.Poids:N2} kg");
        Console.WriteLine($"  Frais        : {c.Montant:N0} FCFA");
        Console.WriteLine($"  Type de port : {(c.TypePort == TypePort.PortPaye ? "Port payé au départ" : "Port dû à destination")}");
        Console.WriteLine($"  Statut       : {LibelleStatut(c.Statut)}");
        Console.WriteLine($"  Paiement     : {(c.EstPaye ? "PAYÉ" : "NON PAYÉ")}");
        Console.WriteLine($"  Enregistré le: {c.DateEnregistrement:dd/MM/yyyy à HH:mm}");
        Historique(c);
    }

    public void Historique(Colis c)
    {
        ConsoleUI.Section("HISTORIQUE DES STATUTS");
        if (c.Historique.Count == 0) { ConsoleUI.Info("Aucun historique disponible."); return; }
        ConsoleUI.Table(["DATE", "ANCIEN STATUT", "NOUVEAU STATUT", "AGENT"],
            c.Historique.Select(h => new[] { h.DateModification.ToString("dd/MM/yyyy HH:mm"),
                LibelleStatut(h.AncienStatut), LibelleStatut(h.NouveauStatut), h.ModifiePar }));
    }

    public void ActionsColis(Colis c)
    {
        ConsoleUI.Section("ACTIONS DISPONIBLES");
        Console.WriteLine("  [1] Modifier le statut\n  [2] Consulter l'historique\n  [3] Générer le bordereau PDF\n  [0] Retour");
    }

    public static string LibelleStatut(StatutColis statut) => statut switch
    {
        StatutColis.Enregistre => "En attente",
        StatutColis.EnTransit => "En transit",
        StatutColis.Arrive => "Arrivé",
        StatutColis.Livre => "Livré",
        _ => "Inconnu"
    };

    private static void Option(string numero, string titre, string description, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.Write($"  [{numero}]  {titre}");
        Console.ResetColor();
        Console.WriteLine($"\n       {description}\n");
    }
}
