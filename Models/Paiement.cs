namespace GestionTransit.Models;

public sealed class Paiement
{
    public int IdPaiement { get; set; }
    public string CodeSuivi { get; set; } = "";
    public decimal Montant { get; set; }
    public ModePaiement Mode { get; set; }
    public DateTime DatePaiement { get; set; } = DateTime.Now;
    public string Reference { get; set; } = "";
    public string Payeur { get; set; } = "";
}
