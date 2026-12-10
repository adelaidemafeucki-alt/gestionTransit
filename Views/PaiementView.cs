using GestionTransit.Helpers; using GestionTransit.Models;
namespace GestionTransit.Views;
public sealed class PaiementView
{
 public ModePaiement ChoisirMode(){ConsoleUI.Header("Mode de paiement","Simulation académique — aucun transfert réel");Console.WriteLine("  [1] Espèces\n  [2] Virement bancaire\n  [3] Orange Money\n  [4] MTN Mobile Money");return ConsoleUI.Read("Mode").Trim() switch{"1"=>ModePaiement.Especes,"2"=>ModePaiement.VirementBancaire,"3"=>ModePaiement.OrangeMoney,"4"=>ModePaiement.MTNMoney,_=>throw new ArgumentException("Mode de paiement invalide.")};}
}
