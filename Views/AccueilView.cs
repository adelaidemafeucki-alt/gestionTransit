using GestionTransit.Helpers;
namespace GestionTransit.Views;
public sealed class AccueilView
{
    public void Splash(bool premierAdminAConfigurer)
    {
        ConsoleUI.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        ConsoleUI.Center("╔════════════════════════════════════════════════════════════════════════════╗", ConsoleUI.Width);
        ConsoleUI.Center("║                                                                            ║", ConsoleUI.Width);
        ConsoleUI.Center("║                      ★  G E S T I O N   T R A N S I T  ★                  ║", ConsoleUI.Width);
        ConsoleUI.Center("║                                                                            ║", ConsoleUI.Width);
        ConsoleUI.Center("║                 APPLICATION DE GESTION ET SUIVI DES COLIS                 ║", ConsoleUI.Width);
        ConsoleUI.Center("║                                                                            ║", ConsoleUI.Width);
        ConsoleUI.Center("║                         C#  •  .NET 10  •  MVC                            ║", ConsoleUI.Width);
        ConsoleUI.Center("║                                                                            ║", ConsoleUI.Width);
        ConsoleUI.Center("╚════════════════════════════════════════════════════════════════════════════╝", ConsoleUI.Width);
        Console.ResetColor();
        Console.WriteLine();
        ConsoleUI.Center("BIENVENUE SUR VOTRE ESPACE DE GESTION DE TRANSIT", ConsoleUI.Width);
        Console.WriteLine();
        if (premierAdminAConfigurer)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            ConsoleUI.Center("PREMIÈRE CONFIGURATION : CRÉATION DU COMPTE ADMINISTRATEUR PRINCIPAL", ConsoleUI.Width);
            Console.ResetColor();
            ConsoleUI.Center("[1] Créer le premier compte administrateur     [0] Quitter", ConsoleUI.Width);
        }
        else
        {
            ConsoleUI.Center("Que souhaitez-vous faire ?", ConsoleUI.Width);
            Console.ForegroundColor = ConsoleColor.Cyan;
            ConsoleUI.Center("[1] Se connecter", ConsoleUI.Width);
            ConsoleUI.Center("[2] Créer un compte Agent / demander un compte Administrateur", ConsoleUI.Width);
            Console.ForegroundColor = ConsoleColor.Red;
            ConsoleUI.Center("[0] Quitter l'application", ConsoleUI.Width);
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    public (string Nom, string MotDePasse) Connexion()
    {
        ConsoleUI.Header("Authentification", "ACCÈS À VOTRE ESPACE DE TRAVAIL");
        return (ConsoleUI.Read("Nom d'utilisateur"), ConsoleUI.ReadPassword("Mot de passe"));
    }

    public (string Nom, string MotDePasse, string Confirmation, string Role) Inscription()
    {
        ConsoleUI.Header("Création d'un compte", "INSCRIPTION PERSONNELLE");
        Console.WriteLine("  [1] Créer un compte Agent (activation immédiate)");
        Console.WriteLine("  [2] Demander un compte Administrateur (validation requise)");
        Console.WriteLine();
        var role = ConsoleUI.Read("Votre profil souhaité");
        if (role is not ("1" or "2")) throw new ArgumentException("Profil invalide.");
        var nom = ConsoleUI.Read("Choisir un identifiant (3 à 30 caractères, sans espace)");
        var mdp = ConsoleUI.ReadPassword("Choisir un mot de passe");
        var confirmation = ConsoleUI.ReadPassword("Confirmer le mot de passe");
        return (nom, mdp, confirmation, role);
    }

    public (string Nom, string MotDePasse, string Confirmation) PremierAdministrateur()
    {
        ConsoleUI.Header("Première configuration", "CRÉATION DU COMPTE ADMINISTRATEUR PRINCIPAL");
        ConsoleUI.Info("Aucun administrateur n'existe encore. Créez le compte principal pour sécuriser l'application.");
        return (ConsoleUI.Read("Identifiant administrateur"),
                ConsoleUI.ReadPassword("Mot de passe"),
                ConsoleUI.ReadPassword("Confirmer le mot de passe"));
    }
}
