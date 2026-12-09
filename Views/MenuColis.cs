using System.Globalization;
using GestionTransit.Controllers;
using GestionTransit.Models;

namespace GestionTransit.Views;

public sealed class MenuColis
{
    private readonly ColisController _controller;
    private const int Largeur = 76;

    public MenuColis(ColisController controller)
    {
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    public void Afficher()
    {
        bool continuer = true;
        while (continuer)
        {
            Console.Clear();
            AfficherEntete();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("   ✦  MENU PRINCIPAL");
            Console.WriteLine();
            Option("1", "📦", "ENREGISTRER UN COLIS", "Ajouter un nouvel envoi au système", ConsoleColor.Cyan);
            Option("2", "📋", "CONSULTER LES COLIS", "Afficher tous les colis enregistrés", ConsoleColor.Yellow);
            Option("0", "↩", "QUITTER LE MODULE", "Fermer la console de gestion", ConsoleColor.Red);
            Console.WriteLine();
            Ligne('═', ConsoleColor.DarkCyan);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Votre choix : ");
            Console.ResetColor();

            switch (Console.ReadLine()?.Trim())
            {
                case "1": EnregistrerColis(); break;
                case "2": AfficherListeColis(); break;
                case "0":
                    continuer = false;
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n   ★ Merci d'avoir utilisé GestionTransit. À bientôt !");
                    Console.ResetColor();
                    break;
                default:
                    Message("Choix invalide. Veuillez choisir 1, 2 ou 0.", ConsoleColor.Red);
                    Pause();
                    break;
            }
        }
    }

    private void AfficherEntete()
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("╔" + new string('═', Largeur - 2) + "╗");
        Console.WriteLine("║" + Centrer("★  G E S T I O N   T R A N S I T  ★", Largeur - 2) + "║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║" + Centrer("📦  ESPACE DE GESTION DES COLIS  📦", Largeur - 2) + "║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("╚" + new string('═', Largeur - 2) + "╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("   TABLEAU DE BORD  •  SUIVI ET ENREGISTREMENT DES ENVOIS");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"      ★  COLIS ENREGISTRÉS : {_controller.NombreTotal()}  ★");
        Console.ResetColor();
        Console.WriteLine();
        Ligne('─', ConsoleColor.DarkGray);
        Console.WriteLine();
    }

    private static void Option(string numero, string symbole, string titre, string description, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.Write($"   [{numero}] {symbole}  {titre}");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n        {description}");
        Console.ResetColor();
        Console.WriteLine();
    }

    private void EnregistrerColis()
    {
        Console.Clear();
        Titre("📦  NOUVEL ENREGISTREMENT DE COLIS");
        try
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("   Renseignez les informations de l'expédition ci-dessous.");
            Console.ResetColor();
            Console.WriteLine();
            string expediteur = LireTexte("   👤 Nom de l'expéditeur          : ");
            string destinataire = LireTexte("   🎯 Nom du destinataire          : ");
            decimal poids = LireDecimal("   ⚖  Poids du colis (kg)          : ", true);
            decimal montant = LireDecimal("   💰 Montant du transport (FCFA)  : ", false);

            Console.WriteLine();
            Ligne('─', ConsoleColor.DarkGray);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   ★  RÉCAPITULATIF AVANT VALIDATION");
            Console.ResetColor();
            Console.WriteLine($"   Expéditeur   : {expediteur}");
            Console.WriteLine($"   Destinataire : {destinataire}");
            Console.WriteLine($"   Poids        : {poids:N2} kg");
            Console.WriteLine($"   Montant      : {montant:N0} FCFA");
            Ligne('─', ConsoleColor.DarkGray);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Confirmer l'enregistrement ? (O/N) : ");
            Console.ResetColor();
            if (!string.Equals(Console.ReadLine()?.Trim(), "O", StringComparison.OrdinalIgnoreCase))
            {
                Message("Enregistrement annulé.", ConsoleColor.Yellow);
                Pause();
                return;
            }
            AfficherSucces(_controller.Enregistrer(expediteur, destinataire, poids, montant));
        }
        catch (ArgumentException ex) { Message(ex.Message, ConsoleColor.Red); }
        catch (Exception)
        {
            Message("Une erreur inattendue est survenue. L'enregistrement n'a pas pu être effectué.", ConsoleColor.Red);
        }
        Pause();
    }

    private void AfficherSucces(Colis colis)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Ligne('═', ConsoleColor.Green);
        Console.WriteLine("   ★  COLIS ENREGISTRÉ AVEC SUCCÈS !  ★");
        Ligne('═', ConsoleColor.Green);
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"   📦 CODE DE SUIVI : {colis.CodeSuivi}");
        Console.ResetColor();
        Console.WriteLine($"   Identifiant       : {colis.IdColis}");
        Console.WriteLine($"   Expéditeur        : {colis.NomExpediteur}");
        Console.WriteLine($"   Destinataire      : {colis.NomDestinataire}");
        Console.WriteLine($"   Poids             : {colis.Poids:N2} kg");
        Console.WriteLine($"   Montant           : {colis.Montant:N0} FCFA");
        Console.WriteLine($"   Date              : {colis.DateEnregistrement:dd/MM/yyyy HH:mm}");
        Console.WriteLine();
        Message("Conservez précieusement le code de suivi de ce colis.", ConsoleColor.Yellow);
        Ligne('═', ConsoleColor.DarkCyan);
    }

    private void AfficherListeColis()
    {
        Console.Clear();
        Titre("📋  REGISTRE DES COLIS");
        IReadOnlyList<Colis> colis = _controller.AfficherTous();
        Console.WriteLine($"   ★ Nombre total d'envois : {colis.Count}");
        Console.WriteLine();
        if (colis.Count == 0)
        {
            Message("Aucun colis enregistré pour le moment.", ConsoleColor.Yellow);
            Pause();
            return;
        }
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("   {0,-5} {1,-13} {2,-12} {3,-12} {4,8} {5,12}",
            "ID", "CODE", "EXPÉDITEUR", "DESTINATAIRE", "POIDS", "MONTANT");
        Console.ResetColor();
        Console.WriteLine("   " + new string('─', 68));
        foreach (Colis c in colis)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("   {0,-5} {1,-13} ", c.IdColis, c.CodeSuivi);
            Console.ResetColor();
            Console.WriteLine("{0,-12} {1,-12} {2,8:N2} {3,12:N0}",
                Limiter(c.NomExpediteur, 12), Limiter(c.NomDestinataire, 12), c.Poids, c.Montant);
        }
        Console.WriteLine("   " + new string('─', 68));
        Message($"Affichage terminé : {colis.Count} colis.", ConsoleColor.Green);
        Pause();
    }

    private static string LireTexte(string message)
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(message);
            Console.ResetColor();
            string valeur = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(valeur)) { Message("Ce champ est obligatoire.", ConsoleColor.Red); continue; }
            if (valeur.Length > 50) { Message("Maximum 50 caractères autorisés.", ConsoleColor.Red); continue; }
            return valeur;
        }
    }

    private static decimal LireDecimal(string message, bool strictementPositif)
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(message);
            Console.ResetColor();
            string saisie = Console.ReadLine()?.Trim() ?? "";
            string normalisee = saisie.Replace(" ", "").Replace(',', '.');
            bool valide = decimal.TryParse(normalisee,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal resultat);
            if (!valide) { Message("Entrez un nombre valide (ex. 2,5 ou 2.5).", ConsoleColor.Red); continue; }
            if (strictementPositif && resultat <= 0) { Message("Le poids doit être supérieur à zéro.", ConsoleColor.Red); continue; }
            if (!strictementPositif && resultat < 0) { Message("Le montant ne peut pas être négatif.", ConsoleColor.Red); continue; }
            return resultat;
        }
    }

    private static void Titre(string titre)
    {
        Console.WriteLine();
        Ligne('═', ConsoleColor.Cyan);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("   " + titre);
        Console.ResetColor();
        Ligne('═', ConsoleColor.Cyan);
        Console.WriteLine();
    }

    private static void Ligne(char caractere, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.WriteLine("   " + new string(caractere, Largeur - 6));
        Console.ResetColor();
    }

    private static string Centrer(string texte, int largeur)
    {
        int espaces = Math.Max(0, (largeur - texte.Length) / 2);
        return new string(' ', espaces) + texte + new string(' ', Math.Max(0, largeur - texte.Length - espaces));
    }

    private static string Limiter(string texte, int longueur) =>
        texte.Length <= longueur ? texte : texte[..(longueur - 3)] + "...";

    private static void Message(string texte, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.WriteLine($"\n   ✦ {texte}");
        Console.ResetColor();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("   Appuyez sur ENTRÉE pour continuer...");
        Console.ResetColor();
        Console.ReadLine();
    }
}
