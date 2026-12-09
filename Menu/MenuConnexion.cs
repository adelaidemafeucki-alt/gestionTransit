using Gestion_transit.Models; // Permet d'utiliser la classe Utilisateur
using Gestion_transit.Services; // Permet d'utiliser la classe Authentification
using System.Text;

namespace Gestion_transit.Menus; 

public class MenuConnexion
{
    private readonly Authentification _auth;

    // Constructeur qui prend une instance d'Authentification en paramètre
    public MenuConnexion(Authentification auth)
    {
        _auth = auth;
    }
    public void Connexion()
    {
        bool quitter = false;

      while (!quitter)
    {
    Console.Clear();
    Console.WriteLine("---GESTION DES TRANSIT---");
    Console.WriteLine("1. Se connecter");
    Console.WriteLine("0. Quitter");
    Console.WriteLine("Votre choix : entre 1 et 0, puis appuyez sur Entrée");
    string? choix = Console.ReadLine();

    if (choix == "0")
    {
        quitter = true;
        Console.WriteLine("Merci d'être venue");
        break;
    }

    if (choix == "1")
    {
        Console.WriteLine("Nom d'utilisateur : ");
        string nomUtilisateur = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Mot de passe : ");
        string motDePasse = LireMotDePasse();

        Utilisateur? utilisateurConnecte = _auth.SeConnecter(nomUtilisateur, motDePasse);
        if (utilisateurConnecte == null)
        {
            Console.WriteLine("Nom d'utilisateur ou mot de passe incorrect");
            Console.WriteLine("Appuyez sur une touche pour continuer");
            Console.ReadKey();  
        }
        else
        {
            Console.WriteLine($"Bienvenue, {utilisateurConnecte.NomUtilisateur} ({utilisateurConnecte.Role})");
            new MenuPrincipal().Afficher(utilisateurConnecte);
            _auth.Deconnecter();
        }
    }
    else
    {
        Console.WriteLine("Choix invalide.");
        Console.WriteLine("Appuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
   }

    }

    //saisie du mot de passe avec * à l'écran
   private static string LireMotDePasse()
   {
    var sb = new StringBuilder();
    ConsoleKeyInfo touche;
    while ((touche = Console.ReadKey(true)).Key != ConsoleKey.Enter)
    {
        if (touche.Key == ConsoleKey.Backspace && sb.Length > 0)
        {
            sb.Length--;
            Console.Write("\b \b");
        }
        else if (!char.IsControl(touche.KeyChar))
        {
            sb.Append(touche.KeyChar);
            Console.Write("*");
        }
    }
    Console.WriteLine();
    return sb.ToString();
  }
}
