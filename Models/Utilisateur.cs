namespace GestionTransit.Models;
public sealed class Utilisateur
{
    public int IdUtilisateur { get; set; }
    public string NomUtilisateur { get; set; } = "";
    public string HashMotDePasse { get; set; } = "";
    public string SelMotDePasse { get; set; } = "";
    public RoleUtilisateur Role { get; set; }
    public bool EstApprouve { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.Now;
}
