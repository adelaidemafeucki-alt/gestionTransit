using Gestion_transit.Models; // Permet d'utiliser la classe Utilisateur

namespace Gestion_transit.Menus; 

public class MenuPrincipal
{
    // Méthode appelée après la connexion, en passant l'utilisateur connecté en paramètre
    public void Afficher(Utilisateur utilisateur)
    {
        bool deconnecte = false; // Reste à "false" tant que l'utilisateur ne se déconnecte pas

        while (!deconnecte) // Boucle du menu principal
        {
            Console.Clear(); // Efface l'écran pour garder l'affichage propre
            Console.WriteLine("MENU PRINCIPAL"); 
            Console.WriteLine("==============="); 
            Console.WriteLine($"Connecté : {utilisateur.NomUtilisateur} ({utilisateur.Role})");
            Console.WriteLine("1. Gestion des clients"); 
            Console.WriteLine("2. Gestion des colis");
            Console.WriteLine("3. Suivi des colis"); 
            Console.WriteLine("4. Gestion des paiements");
            Console.WriteLine("5. Gestion des livraisons");
            Console.WriteLine("6. Statistiques"); 
            Console.WriteLine("0. Déconnexion"); 
            Console.Write("Votre choix : "); // Invite l'utilisateur à entrer son choix

            // Lit ce que l'utilisateur tape au clavier (ou chaîne vide si null)
            string choix = Console.ReadLine() ?? string.Empty;

            // "switch" compare la valeur de "choix" à chaque cas ("case") possible
            switch (choix)
            {
                case "1":
                    AfficherMessageAttente("Gestion des clients"); 
                    break; // Sort du switch et revient au début de la boucle "while"

                case "2":
                    AfficherMessageAttente("Gestion des colis"); 
                    break;

                case "3":
                    AfficherMessageAttente("Suivi des colis"); 
                    break;

                case "4":
                    AfficherMessageAttente("Gestion des paiements"); 
                    break;

                case "5":
                    AfficherMessageAttente("Gestion des livraisons"); 
                    break;

                case "6":
                    // Instancie le menu des statistiques en passant la liste des colis
                    var menuStatistiques = new MenuStatistique(_colis);
                    // Appelle la méthode pour afficher les statistiques
                    menuStatistiques.Afficher();
                    break;

                case "0":
                    deconnecte = true; // Fait sortir de la boucle "while" -> retour à la connexion
                    break;

                default:
                    // Exécuté si l'utilisateur tape autre chose que 0, 1, 2, 3, 4, 5 ou 6
                    Console.WriteLine("\nChoix invalide. Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Petite méthode utilitaire pour les fonctionnalités pas encore codées
    private static void AfficherMessageAttente(string nomModule)
    {
        Console.WriteLine($"\nLa fonctionnalité '{nomModule}' sera ajoutée prochainement.");
        Console.WriteLine("Appuyez sur une touche pour revenir au menu principal...");
        Console.ReadKey(); // Attend qu'on appuie sur une touche avant de réafficher le menu
    }
}
