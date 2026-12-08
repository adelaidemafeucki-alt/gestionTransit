namespace  Gestion_transit.Models;
public class Utilisateur
{
    public int IdUtilisateur{get; set;}
    public string NomUtilisateur{get; set;} = string.Empty;//permet de stocker le nom d'utilisateur
    public string MotDePasse{get; set;} = string.Empty;
    public string Role{get; set;} = "agent";

}