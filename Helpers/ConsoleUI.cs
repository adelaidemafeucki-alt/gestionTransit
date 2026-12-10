using System.Text;
namespace GestionTransit.Helpers;

public static class ConsoleUI
{
    public static int Width { get { try { return Math.Clamp(Console.WindowWidth, 72, 180); } catch { return 100; } } }
    public static void Init()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try { Console.Title = "GESTION DE TRANSIT | .NET 10 | MVC"; Console.CursorVisible = false; } catch { }
        try { if (!Console.IsOutputRedirected) Console.SetWindowSize(Math.Min(120, Console.LargestWindowWidth), Math.Min(38, Console.LargestWindowHeight)); } catch { }
    }
    public static void Clear() { try { Console.Clear(); } catch { } }
    public static void Header(string title, string? subtitle = null)
    {
        Clear(); var w = Width; Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔" + new string('═', w - 2) + "╗");
        Center("GESTION DE TRANSIT  •  SUIVI DES COLIS", w);
        Console.ForegroundColor = ConsoleColor.DarkCyan; Center(title.ToUpperInvariant(), w);
        if (!string.IsNullOrWhiteSpace(subtitle)) { Console.ForegroundColor = ConsoleColor.Gray; Center(subtitle, w); }
        Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("╚" + new string('═', w - 2) + "╝"); Console.ResetColor(); Console.WriteLine();
    }
    public static void Center(string s, int w) { int pad = Math.Max(0, (w - s.Length) / 2); Console.WriteLine("║" + new string(' ', pad) + s + new string(' ', Math.Max(0, w - 2 - pad - s.Length)) + "║"); }
    public static void Section(string s) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n  ◆ " + s); Console.ResetColor(); Console.WriteLine("  " + new string('─', Math.Max(20, Width - 6))); }
    public static void Success(string s) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n  ✓ " + s); Console.ResetColor(); }
    public static void Error(string s) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n  ✕ " + s); Console.ResetColor(); }
    public static void Info(string s) { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  » " + s); Console.ResetColor(); }
    public static string Read(string label, bool required = true)
    {
        while (true) { Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("  » " + label + " : "); Console.ResetColor(); Console.CursorVisible = true; string v = Console.ReadLine()?.Trim() ?? ""; Console.CursorVisible = false; if (!required || !string.IsNullOrWhiteSpace(v)) return v; Error("Ce champ est obligatoire."); }
    }
    public static string ReadPassword(string label)
    {
        Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("  » " + label + " : "); Console.ResetColor(); var b = new StringBuilder(); Console.CursorVisible = true;
        while (true) { var k = Console.ReadKey(true); if (k.Key == ConsoleKey.Enter) break; if (k.Key == ConsoleKey.Backspace && b.Length > 0) { b.Length--; Console.Write("\b \b"); } else if (!char.IsControl(k.KeyChar)) { b.Append(k.KeyChar); Console.Write('•'); } }
        Console.CursorVisible = false; Console.WriteLine(); return b.ToString();
    }
    public static int ReadInt(string label, int min = 0) { while (true) if (int.TryParse(Read(label), out int n) && n >= min) return n; else Error("Veuillez saisir un nombre valide."); }
    public static decimal ReadDecimal(string label, decimal min = 0) { while (true) if (decimal.TryParse(Read(label), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.GetCultureInfo("fr-FR"), out var n) && n >= min) return n; else Error("Montant/valeur invalide."); }
    public static double ReadDouble(string label, double min = 0) { while (true) if (double.TryParse(Read(label).Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var n) && n > min) return n; else Error("Valeur invalide."); }
    public static void Pause() { Console.ForegroundColor = ConsoleColor.DarkGray; Console.WriteLine("\n  Appuyez sur une touche pour continuer..."); Console.ResetColor(); Console.ReadKey(true); }
    public static void Table(string[] headers, IEnumerable<string[]> rows)
    {
        var data = rows.ToList(); int[] widths = headers.Select((h,i) => Math.Min(Math.Max(h.Length, data.Select(r => i < r.Length ? r[i].Length : 0).DefaultIfEmpty().Max()), Math.Max(8, (Width - headers.Length * 3) / headers.Length))).ToArray();
        string line = "  ┌" + string.Join("┬", widths.Select(x => new string('─', x + 2))) + "┐";
        Console.ForegroundColor = ConsoleColor.DarkCyan; Console.WriteLine(line); Console.ResetColor();
        PrintRow(headers, widths, true); Console.ForegroundColor = ConsoleColor.DarkCyan; Console.WriteLine("  ├" + string.Join("┼", widths.Select(x => new string('─', x + 2))) + "┤"); Console.ResetColor();
        foreach (var r in data) PrintRow(r, widths, false);
        Console.ForegroundColor = ConsoleColor.DarkCyan; Console.WriteLine("  └" + string.Join("┴", widths.Select(x => new string('─', x + 2))) + "┘"); Console.ResetColor();
        if (data.Count == 0) Info("Aucun enregistrement.");
    }
    private static void PrintRow(string[] cells, int[] widths, bool header) { Console.Write("  │"); for(int i=0;i<widths.Length;i++){ string v=i<cells.Length?cells[i]:""; if(v.Length>widths[i]) v=v[..Math.Max(1,widths[i]-1)]+"…"; Console.ForegroundColor=header?ConsoleColor.Yellow:ConsoleColor.Gray; Console.Write(" "+v.PadRight(widths[i])+" │"); } Console.ResetColor(); Console.WriteLine(); }
}
