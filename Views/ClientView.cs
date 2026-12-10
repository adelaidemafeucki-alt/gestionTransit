using GestionTransit.Helpers; using GestionTransit.Models;
namespace GestionTransit.Views;
public sealed class ClientView
{
 public (string nom,string prenom,string tel,string adresse) Saisie(string titre){ConsoleUI.Header(titre);return(ConsoleUI.Read("Nom"),ConsoleUI.Read("Prénom"),ConsoleUI.Read("Téléphone"),ConsoleUI.Read("Adresse"));}
 public void Liste(IEnumerable<Client> cs){ConsoleUI.Header("Liste des clients");ConsoleUI.Table(["ID","Nom complet","Téléphone","Adresse"],cs.Select(c=>new[]{c.IdClient.ToString(),c.NomComplet,c.Telephone,c.Adresse}));}
}
