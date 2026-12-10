using GestionTransit.Models;
using GestionTransit.Data;

namespace GestionTransit.Services;

public sealed class ClientService(DepotMemoire depot)
{
    public Client Ajouter(string nom, string prenom, string telephone, string adresse)
    {
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(telephone) || string.IsNullOrWhiteSpace(adresse))
            throw new ArgumentException("Tous les champs du client sont obligatoires.");
        if (depot.Clients.Any(c => c.Telephone == telephone.Trim())) throw new ArgumentException("Ce numéro de téléphone est déjà enregistré.");
        var c = new Client { IdClient = depot.ProchainIdClient, Nom = nom.Trim(), Prenom = prenom.Trim(), Telephone = telephone.Trim(), Adresse = adresse.Trim() };
        depot.Clients.Add(c); return c;
    }
    public IEnumerable<Client> Lister() => depot.Clients.OrderBy(c => c.IdClient);
    public Client? Rechercher(int id) => depot.Clients.FirstOrDefault(c => c.IdClient == id);
    public IEnumerable<Client> Rechercher(string terme) => depot.Clients.Where(c => $"{c.Nom} {c.Prenom} {c.Telephone}".Contains(terme, StringComparison.OrdinalIgnoreCase));
    public void Modifier(Client client, string nom, string prenom, string telephone, string adresse)
    {
        if (new[] { nom, prenom, telephone, adresse }.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("Tous les champs sont obligatoires.");
        if (depot.Clients.Any(c => c.IdClient != client.IdClient && c.Telephone == telephone.Trim())) throw new ArgumentException("Téléphone déjà utilisé.");
        client.Nom = nom.Trim(); client.Prenom = prenom.Trim(); client.Telephone = telephone.Trim(); client.Adresse = adresse.Trim();
    }
}
