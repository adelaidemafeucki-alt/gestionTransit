using System.Diagnostics;
namespace GestionTransit.Helpers;
public static class DocumentLauncher
{
    public static void Ouvrir(string chemin)
    {
        try { Process.Start(new ProcessStartInfo { FileName = chemin, UseShellExecute = true }); }
        catch { ConsoleUI.Info("Ouvrez manuellement le fichier PDF depuis le chemin indiqué."); }
    }
}
