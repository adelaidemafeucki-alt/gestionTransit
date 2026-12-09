using GestionTransit.Controllers;
using GestionTransit.Services;
using GestionTransit.Views;

namespace GestionTransit;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Gestion de Transit - Module Gestion des colis";

        var service = new ColisService();
        var controller = new ColisController(service);
        var menu = new MenuColis(controller);

        menu.Afficher();
    }
}
