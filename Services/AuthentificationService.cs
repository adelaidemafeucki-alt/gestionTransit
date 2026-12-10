using System.Security.Cryptography;
using GestionTransit.Data;
using GestionTransit.Models;

namespace GestionTransit.Services;

/// <summary>Authentification PBKDF2 et inscriptions des profils Agent/Administrateur.</summary>
public sealed class AuthentificationService(DepotMemoire depot)
{
    private const int Iterations = 210_000;
    private const int TailleSel = 16;
    private const int TailleHash = 32;

    public Utilisateur? SeConnecter(string nom, string motDePasse)
    {
        var utilisateur = depot.Utilisateurs.FirstOrDefault(u => u.EstApprouve &&
            string.Equals(u.NomUtilisateur, nom.Trim(), StringComparison.OrdinalIgnoreCase));
        if (utilisateur is null || !VerifierMotDePasse(motDePasse, utilisateur.SelMotDePasse, utilisateur.HashMotDePasse))
            return null;
        return utilisateur;
    }

    public void Deconnecter() => depot.UtilisateurConnecte = null;

    public Utilisateur CreerPremierAdministrateur(string nom, string motDePasse)
    {
        if (depot.PremierAdministrateurCree)
            throw new InvalidOperationException("Un administrateur principal existe déjà.");
        ValiderIdentifiants(nom, motDePasse);
        return CreerUtilisateur(nom, motDePasse, RoleUtilisateur.Administrateur, true);
    }

    public Utilisateur InscrireAgent(string nom, string motDePasse)
    {
        ValiderIdentifiants(nom, motDePasse);
        return CreerUtilisateur(nom, motDePasse, RoleUtilisateur.Agent, true);
    }

    public Utilisateur DemanderCompteAdministrateur(string nom, string motDePasse)
    {
        ValiderIdentifiants(nom, motDePasse);
        return CreerUtilisateur(nom, motDePasse, RoleUtilisateur.Administrateur, false);
    }

    public Utilisateur AjouterUtilisateurParAdmin(string nom, string motDePasse, RoleUtilisateur role)
    {
        ValiderIdentifiants(nom, motDePasse);
        return CreerUtilisateur(nom, motDePasse, role, true);
    }

    public void ApprouverAdministrateur(int id)
    {
        var utilisateur = depot.Utilisateurs.FirstOrDefault(u => u.IdUtilisateur == id)
            ?? throw new ArgumentException("Demande de compte introuvable.");
        if (utilisateur.Role != RoleUtilisateur.Administrateur || utilisateur.EstApprouve)
            throw new InvalidOperationException("Cette demande n'est pas en attente.");
        utilisateur.EstApprouve = true;
    }

    public IEnumerable<Utilisateur> DemandesAdministrateur() =>
        depot.Utilisateurs.Where(u => u.Role == RoleUtilisateur.Administrateur && !u.EstApprouve);

    private Utilisateur CreerUtilisateur(string nom, string motDePasse, RoleUtilisateur role, bool approuve)
    {
        byte[] sel = RandomNumberGenerator.GetBytes(TailleSel);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleHash);
        var utilisateur = new Utilisateur
        {
            IdUtilisateur = depot.ProchainIdUtilisateur,
            NomUtilisateur = nom.Trim(),
            SelMotDePasse = Convert.ToBase64String(sel),
            HashMotDePasse = Convert.ToBase64String(hash),
            Role = role,
            EstApprouve = approuve,
            DateCreation = DateTime.Now
        };
        depot.Utilisateurs.Add(utilisateur);
        return utilisateur;
    }

    private static bool VerifierMotDePasse(string motDePasse, string selBase64, string hashBase64)
    {
        try
        {
            var sel = Convert.FromBase64String(selBase64);
            var attendu = Convert.FromBase64String(hashBase64);
            var obtenu = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, attendu.Length);
            return CryptographicOperations.FixedTimeEquals(attendu, obtenu);
        }
        catch (FormatException) { return false; }
    }

    private void ValiderIdentifiants(string nom, string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length < 3 || nom.Trim().Length > 30 || nom.Any(char.IsWhiteSpace))
            throw new ArgumentException("L'identifiant doit contenir 3 à 30 caractères, sans espace.");
        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 8 ||
            !motDePasse.Any(char.IsUpper) || !motDePasse.Any(char.IsLower) || !motDePasse.Any(char.IsDigit))
            throw new ArgumentException("Le mot de passe doit contenir au moins 8 caractères, une majuscule, une minuscule et un chiffre.");
        if (depot.Utilisateurs.Any(u => u.NomUtilisateur.Equals(nom.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Cet identifiant est déjà utilisé.");
    }
}
