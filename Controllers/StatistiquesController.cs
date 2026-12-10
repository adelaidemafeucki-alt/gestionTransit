using GestionTransit.Services; using GestionTransit.Views; using GestionTransit.Helpers;
namespace GestionTransit.Controllers;
public sealed class StatistiquesController(StatistiquesService service,StatistiquesView view){public void Afficher(){view.Afficher(service);ConsoleUI.Pause();}}
