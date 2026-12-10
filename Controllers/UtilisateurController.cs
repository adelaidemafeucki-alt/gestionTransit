using GestionTransit.Data;
using GestionTransit.Models;
using GestionTransit.Services;
using GestionTransit.Helpers;

namespace GestionTransit.Controllers;
public sealed class UtilisateurController(DepotMemoire depot, AuthentificationService service)
{
    public void Menu()
    {
        while (true)
        {
            ConsoleUI.Header("Administration des utilisateurs", "ESPACE RÉSERVÉ À L'ADMINISTRATEUR");
            ConsoleUI.Section("COMPTES ACTIFS");
            ConsoleUI.Table(["ID", "IDENTIFIANT", "RÔLE", "CRÉÉ LE"],
                depot.Utilisateurs.Where(u => u.EstApprouve).Select(u =>
                    new[] { u.IdUtilisateur.ToString(), u.NomUtilisateur, u.Role.ToString(), u.DateCreation.ToString("dd/MM/yyyy") }));
            var demandes = service.DemandesAdministrateur().ToList();
            ConsoleUI.Section($"DEMANDES ADMINISTRATEUR EN ATTENTE : {demandes.Count}");
            ConsoleUI.Table(["ID", "IDENTIFIANT", "DATE DE DEMANDE"],
                demandes.Select(u => new[] { u.IdUtilisateur.ToString(), u.NomUtilisateur, u.DateCreation.ToString("dd/MM/yyyy HH:mm") }));
            Console.WriteLine("\n  [1] Créer un compte Agent");
            Console.WriteLine("  [2] Créer directement un compte Administrateur");
            Console.WriteLine("  [3] Approuver une demande Administrateur");
            Console.WriteLine("  [0] Retour au menu principal");
            switch (ConsoleUI.Read("Votre choix"))
            {
                case "1": Creer(RoleUtilisateur.Agent); break;
                case "2": Creer(RoleUtilisateur.Administrateur); break;
                case "3": Approuver(); break;
                case "0": return;
                default: ConsoleUI.Error("Choix invalide."); ConsoleUI.Pause(); break;
            }
        }
    }

    private void Creer(RoleUtilisateur role)
    {
        try
        {
            ConsoleUI.Header("Création d'un compte", role.ToString().ToUpperInvariant());
            var nom = ConsoleUI.Read("Identifiant");
            var mdp = ConsoleUI.ReadPassword("Mot de passe");
            var confirmation = ConsoleUI.ReadPassword("Confirmer le mot de passe");
            if (mdp != confirmation) throw new ArgumentException("Les mots de passe ne correspondent pas.");
            service.AjouterUtilisateurParAdmin(nom, mdp, role);
            ConsoleUI.Success($"Compte {role} créé et activé.");
        }
        catch (Exception ex) { ConsoleUI.Error(ex.Message); }
        ConsoleUI.Pause();
    }

    private void Approuver()
    {
        var demandes = service.DemandesAdministrateur().ToList();
        if (demandes.Count == 0) { ConsoleUI.Info("Aucune demande en attente."); ConsoleUI.Pause(); return; }
        ConsoleUI.Table(["ID", "IDENTIFIANT", "DATE"],
            demandes.Select(u => new[] { u.IdUtilisateur.ToString(), u.NomUtilisateur, u.DateCreation.ToString("dd/MM/yyyy HH:mm") }));
        try
        {
            service.ApprouverAdministrateur(ConsoleUI.ReadInt("ID de la demande à approuver", 1));
            ConsoleUI.Success("Demande approuvée. Le nouvel administrateur peut se connecter.");
        }
        catch (Exception ex) { ConsoleUI.Error(ex.Message); }
        ConsoleUI.Pause();
    }
}
