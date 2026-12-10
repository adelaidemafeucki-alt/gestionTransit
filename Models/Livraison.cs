namespace GestionTransit.Models;
public sealed class Livraison
{
    public int IdLivraison { get; set; }
    public string CodeSuivi { get; set; } = "";
    public DateTime DateLivraison { get; set; } = DateTime.Now;
    public bool StatutConfirmation { get; set; }
    public string ConfirmePar { get; set; } = "";
}
