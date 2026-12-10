//Services/ConsultationColisService.cs
using System;
using System.Collections.Generic;
using Gestion_transit.Models;

namespace Gestion_transit.Services
{
    public class ConsultationColisService
    {
        private readonly RechercheColisService _recherche;

        public ConsultationColisService(RechercheColisService recherche)
        {
            _recherche = recherche;
        }

        // Point d'entrée à appeler depuis les menus (MenuColis, MenuSuivi)
        public void LancerRecherche()
        {
            Console.WriteLine("================================");
            Console.WriteLine("       RECHERCHER UN COLIS");
            Console.WriteLine("================================");
            Console.Write("Code, description ou nom (expéditeur/destinataire) : ");
            string saisie = Console.ReadLine() ?? "";

            List<Colis> resultats = _recherche.Rechercher(saisie);

            if (resultats.Count == 0)
            {
                Console.WriteLine("\nAucun colis trouvé pour : \"" + saisie.Trim() + "\".");
                return;
            }

            if (resultats.Count == 1)
            {
                AfficherDetails(resultats[0]);
                return;
            }

            // Plusieurs résultats : on affiche une liste et l'agent choisit
            Console.WriteLine($"\n{resultats.Count} colis trouvés :\n");
            AfficherListe(resultats);

            Console.Write("\nNuméro du colis à consulter (0 pour annuler) : ");
            if (int.TryParse(Console.ReadLine(), out int choix) &&
                choix >= 1 && choix <= resultats.Count)
            {
                AfficherDetails(resultats[choix - 1]);
            }
        }

        // Liste résumée
        public void AfficherListe(List<Colis> colis)
        {
            Console.WriteLine($"{"N°",-4}{"Code",-10}{"Description",-22}{"Expéditeur",-20}{"Destinataire",-20}{"Statut",-12}");
            Console.WriteLine(new string('-', 88));

            for (int i = 0; i < colis.Count; i++)
            {
                Colis c = colis[i];
                Console.WriteLine(
                    $"{i + 1,-4}{c.CodeSuivi,-10}{Couper(c.Description, 20),-22}" +
                    $"{Couper(NomComplet(c.Expediteur), 18),-20}{Couper(NomComplet(c.Destinataire), 18),-20}" +
                    $"{LibelleStatut(c.Statut),-12}");
            }
        }

        // Détails complets d'un colis
        public void AfficherDetails(Colis c)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine($"   DÉTAILS DU COLIS {c.CodeSuivi}");
            Console.WriteLine("================================");
            Console.WriteLine($"Description        : {c.Description}");
            Console.WriteLine($"Poids              : {c.Poids} kg");
            Console.WriteLine($"Date enregistrement: {c.DateEnregistrement:dd/MM/yyyy HH:mm}");

            Console.WriteLine("\n--- Expéditeur ---");
            AfficherClient(c.Expediteur);

            Console.WriteLine("\n--- Destinataire ---");
            AfficherClient(c.Destinataire);

            Console.WriteLine("\n--- Transport ---");
            Console.WriteLine($"Ville de départ    : {c.VilleDepart}");
            Console.WriteLine($"Ville de destination: {c.VilleDestination}");
            Console.WriteLine($"Statut actuel      : {LibelleStatut(c.Statut)}");

            Console.WriteLine("\n--- Paiement ---");
            Console.WriteLine($"Montant            : {c.Montant:N0} FCFA");
            Console.WriteLine($"Paiement           : {(c.EstPaye ? "Payé" : "Non payé")}");
        }

        private static void AfficherClient(Client client)
        {
            if (client == null)
            {
                Console.WriteLine("Information non disponible");
                return;
            }
            Console.WriteLine($"Nom                : {client.Nom} {client.Prenom}");
            Console.WriteLine($"Téléphone          : {client.Telephone}");
            Console.WriteLine($"Adresse            : {client.Adresse}");
        }

        private static string NomComplet(Client client)
        {
            return client == null ? "-" : $"{client.Prenom} {client.Nom}";
        }

        private static string Couper(string texte, int max)
        {
            if (string.IsNullOrEmpty(texte)) return "";
            return texte.Length <= max ? texte : texte.Substring(0, max - 1) + ".";
        }

        private static string LibelleStatut(StatutColis statut)
        {
            switch (statut)
            {
                case StatutColis.Enregistre: return "Enregistré";
                case StatutColis.EnTransit:  return "En transit";
                case StatutColis.Arrive:     return "Arrivé";
                case StatutColis.Livre:      return "Livré";
                default:                     return statut.ToString();
            }
        }
    }
}