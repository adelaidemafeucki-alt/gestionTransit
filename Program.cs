//programme de connexion
using Gestion_transit.Models;
using Gestion_transit.Services;

var auth = new Authentification();
bool quitter = false;

while (!quitter)
{
    Console.Clear();
    Console.WriteLine("---GESTION DES TRANSIT---");
    Console.WriteLine("Se connecter");
    Console.WriteLine("Quitter");
    Console.WriteLine("Votre choix : entre 1 et 0, 1 pour se connecter et 0 pour quitter");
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
        string motDePasse = Console.ReadLine() ?? string.Empty;

        Utilisateur? utilisateurConnecte = auth.SeConnecter(nomUtilisateur, motDePasse);
        if (utilisateurConnecte == null)
        {
            Console.WriteLine("Nom d'utilisateur ou mot de passe incorrect");
            Console.WriteLine("Appuyez sur une touche pour continuer");
            Console.ReadKey();  
        }
        else
        {
            Console.WriteLine($"Bienvenue, {utilisateurConnecte.NomUtilisateur} ({utilisateurConnecte.Role})");
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
    }
    else
    {
        Console.WriteLine("Choix invalide.");
        Console.WriteLine("Appuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}
