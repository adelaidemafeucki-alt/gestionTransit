// File: gestionTransit/Models/Menus/MenuSuivi.cs
using Gestion_transit.Models;
using Gestion_transit.Services;
using Gestion_transit.Controllers;

namespace Gestion_transit.Menus;
public class MenuSuivi{
    private readonly SuiviColisController _controller;

    public MenuSuivi(SuiviColisController controller){
        _controller = controller;
    } 
     
     public void Afficher (){
        bool retour = false;

        while(!retour){
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("SUIVI DES COLIS"); 
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("1. Rechercher un colis par code");
            Console.WriteLine("2. Modifier le statut d'un colis");
            Console.WriteLine("3. Consulter l'historique");
            Console.WriteLine("0. Retour");
            Console.WriteLine();
            Console.WriteLine("Votre choix: ");

            string choix = Console.ReadLine() ?? string.Empty;

            switch (choix){
                    case "1":
                    AttendreTouche();
                    break;
                case "2":
                    ModifierStatut();
                    break;
                case "3":
                    ConsulterHistorique();
                    break;

                case  "0" :
                    retour = true;
                    break;
                default:
                    Console.WriteLine("\n Choix invalide"); 
                    AttendreTouche();
                    break; 
            }
        }
    }

    private void ModifierStatut(){
        Console.Write("\nCode de suivi : ");
        string code = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("\nNouveau statut :");
        Console.WriteLine("1. Enregistré");
        Console.WriteLine("2. En transit");
        Console.WriteLine("3. Arrivé");
        Console.WriteLine("4. Livré");
        Console.Write("Votre choix : ");
        string choixStatut = Console.ReadLine() ?? string.Empty;

        StatutColis? nouveauStatut = _controller.ConvertirChoixEnStatut(choixStatut);

        if (nouveauStatut == null)
        {
            Console.WriteLine("Choix de statut invalide.");
            AttendreTouche();
            return;
        }

        _controller.ModifierStatut(code, nouveauStatut.Value, out string message);
        Console.WriteLine($"\n{message}");
        AttendreTouche();
    }

        //==========================CONSULTER L'HISTORIQUE================================
    private void ConsulterHistorique(){

        Console.Write("\nCode de suivi : ");
        string code = Console.ReadLine() ?? string.Empty;

        List<HistoriqueStatut>? historique = _controller.ConsulterHistorique(code);

        if (historique == null)
        {
            Console.WriteLine("Aucun colis ne correspond à ce code de suivi.");
        }
        else if (historique.Count == 0)
        {
            Console.WriteLine("Aucun changement de statut enregistré pour ce colis.");
        }
        else
        {
            Console.WriteLine($"\nHistorique du colis {code.Trim()} :\n");

            foreach (HistoriqueStatut ligne in historique)
            {
                Console.WriteLine($"{ligne.DateModification:dd/MM/yyyy HH:mm} : " +
                    $"{SuiviColisService.LibelleStatut(ligne.AncienStatut)} -> " +
                    $"{SuiviColisService.LibelleStatut(ligne.NouveauStatut)}");
            }
        }

        AttendreTouche();
    }

    private static void AttendreTouche(){
        Console.WriteLine("\n Appuyez sur unr touche pour continuer...");
        Console.ReadKey();
    }

}
