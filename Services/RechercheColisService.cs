using System;
using System.Collections.Generic;
using System.Linq;
using Gestion_transit.Models;

namespace Gestion_transit.Services
{
    public class RechercheColisService
    {
        private readonly List<Colis> _colis;

        // On reçoit la liste partagée du programme (la même que celle des autres modules)
        public RechercheColisService(List<Colis> colis)
        {
            _colis = colis;
        }

        // Recherche exacte par code de suivi (ex. TRK-001). Retourne null si introuvable.
        public Colis RechercherParCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            return _colis.FirstOrDefault(c =>
                string.Equals(c.CodeSuivi, code.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Recherche libre : code, description, nom de l'expéditeur ou du destinataire.
        // Retourne une liste (vide si rien n'est trouvé).
        public List<Colis> Rechercher(string terme)
        {
            if (string.IsNullOrWhiteSpace(terme))
                return new List<Colis>();

            terme = terme.Trim();

            return _colis.Where(c =>
                Contient(c.CodeSuivi, terme) ||
                Contient(c.Description, terme) ||
                CorrespondClient(c.Expediteur, terme) ||
                CorrespondClient(c.Destinataire, terme)
            ).ToList();
        }

        private static bool CorrespondClient(Client client, string terme)
        {
            if (client == null)
                return false;

            return Contient(client.Nom, terme) ||
                   Contient(client.Prenom, terme) ||
                   Contient($"{client.Prenom} {client.Nom}", terme) ||
                   Contient($"{client.Nom} {client.Prenom}", terme);
        }

        private static bool Contient(string source, string terme)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.Contains(terme, StringComparison.OrdinalIgnoreCase);
        }
    }
}