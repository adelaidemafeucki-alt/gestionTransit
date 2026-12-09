using Gestion_transit.Models;

namespace Gestion_transit.Services;

public class Authentification
{
    private readonly List<Utilisateur> _utilisateurs;
    public Authentification()
    {
      _utilisateurs = new List<Utilisateur>
     {
        new Utilisateur
        {
            IdUtilisateur = 1,
            NomUtilisateur = "KAMGA",
            MotDePasse = "1234",
            Role = "Admin",
        },
        
        new Utilisateur
        {
            IdUtilisateur = 2,
            NomUtilisateur = "EBANE",
            MotDePasse = "1234",
            Role = "Agent"
        }
     };
    }
    //retourne les utilisateurs si les informations sont correctes sinon null
    public Utilisateur? SeConnecter(string nomUtilisateur, string motDePasse)
    {
        return _utilisateurs.FirstOrDefault(u =>
        u.NomUtilisateur.Equals(nomUtilisateur, StringComparison.OrdinalIgnoreCase) && u.MotDePasse == motDePasse);
    }
    public void Deconnecter()
    {
        UtilisateurConnecte = null;
    }
}
