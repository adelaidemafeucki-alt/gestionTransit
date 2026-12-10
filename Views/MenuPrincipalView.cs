using GestionTransit.Helpers;
using GestionTransit.Models;
namespace GestionTransit.Views;

/// <summary>Menu principal inspiré de la maquette fournie : cadre bleu, titres espacés, options colorées.</summary>
public sealed class MenuPrincipalView
{
    public string Afficher(Utilisateur u, int nbColis, int nbClients, int nonPayes)
    {
        ConsoleUI.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ╔" + new string('═', Math.Max(60, ConsoleUI.Width - 4)) + "╗");
        ConsoleUI.Center("★  G E S T I O N   T R A N S I T  ★", ConsoleUI.Width);
        ConsoleUI.Center("ESPACE DE GESTION DES COLIS", ConsoleUI.Width);
        Console.WriteLine("  ╚" + new string('═', Math.Max(60, ConsoleUI.Width - 4)) + "╝");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n  TABLEAU DE BORD  •  {DateTime.Now:dd/MM/yyyy HH:mm}");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  ★ COLIS : {nbColis}   •   CLIENTS : {nbClients}   •   NON PAYÉS : {nonPayes} ★");
        Console.ResetColor();
        ConsoleUI.Section($"MENU PRINCIPAL — {u.Role.ToString().ToUpperInvariant()} : {u.NomUtilisateur}");
        Option("1", "TABLEAU DE BORD ET STATISTIQUES", "Vue générale de l'activité", ConsoleColor.Cyan);
        Option("2", "GESTION DES CLIENTS", "Créer, rechercher, modifier et consulter les clients", ConsoleColor.Yellow);
        Option("3", "ENREGISTRER ET CONSULTER LES COLIS", "Créer un envoi et éditer son bordereau", ConsoleColor.Cyan);
        Option("4", "RECHERCHE ET SUIVI DES COLIS", "Rechercher, filtrer, modifier les statuts et consulter l'historique", ConsoleColor.Yellow);
        Option("5", "PAIEMENTS ET REÇUS PDF", "Espèces, virement, Orange Money et MTN Mobile Money (simulation)", ConsoleColor.Cyan);
        Option("6", "GESTION DES LIVRAISONS", "Confirmer la remise après contrôle du paiement", ConsoleColor.Yellow);
        Option("7", "BORDEREAUX ET DOCUMENTS PDF", "Accéder à la génération des documents", ConsoleColor.Cyan);
        if (u.Role == RoleUtilisateur.Administrateur)
            Option("8", "ADMINISTRATION DES UTILISATEURS", "Comptes et validation des demandes administrateur", ConsoleColor.Magenta);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n  [D]  DÉCONNEXION");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("  [0]  QUITTER L'APPLICATION");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("\n  " + new string('═', Math.Max(30, ConsoleUI.Width - 6)));
        Console.ResetColor();
        return ConsoleUI.Read("Votre choix").Trim().ToUpperInvariant();
    }

    private static void Option(string n, string titre, string description, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.WriteLine($"\n  [{n}]  {titre}");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"       {description}");
        Console.ResetColor();
    }
}
