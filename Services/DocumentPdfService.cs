using GestionTransit.Models;
using GestionTransit.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GestionTransit.Services;

public sealed class DocumentPdfService
{
    public DocumentPdfService() => QuestPDF.Settings.License = LicenseType.Community;

    public string GenererBordereau(Colis c)
    {
        var path = Chemin($"Bordereau_{c.CodeSuivi}");
        Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4); page.Margin(38); page.DefaultTextStyle(x => x.FontSize(10));
            page.Header().Column(col => { col.Item().Text("GESTION DE TRANSIT").FontSize(22).Bold().FontColor(Colors.Blue.Darken3); col.Item().Text("BORDEREAU D'EXPÉDITION").FontSize(15).Bold(); col.Item().LineHorizontal(1).LineColor(Colors.Blue.Medium); });
            page.Content().PaddingVertical(20).Column(col =>
            {
                col.Spacing(12);
                col.Item().Background(Colors.Blue.Lighten5).Padding(12).Text($"CODE DE SUIVI : {c.CodeSuivi}").FontSize(17).Bold().FontColor(Colors.Blue.Darken3);
                col.Item().Text($"Date d'enregistrement : {c.DateEnregistrement:dd/MM/yyyy à HH:mm}");
                col.Item().Text("EXPÉDITEUR").Bold().FontColor(Colors.Blue.Darken2);
                col.Item().Text($"{c.Expediteur.NomComplet}\nTéléphone : {c.Expediteur.Telephone}\nAdresse : {c.Expediteur.Adresse}");
                col.Item().Text("DESTINATAIRE").Bold().FontColor(Colors.Blue.Darken2);
                col.Item().Text($"{c.Destinataire.NomComplet}\nTéléphone : {c.Destinataire.Telephone}\nAdresse : {c.Destinataire.Adresse}\nVille : {c.Destinataire.Ville}");
                col.Item().Text("INFORMATIONS DU COLIS").Bold().FontColor(Colors.Blue.Darken2);
                col.Item().Table(t => { t.ColumnsDefinition(x => { x.RelativeColumn(); x.RelativeColumn(); }); Ligne(t, "Poids", $"{c.Poids:N2} kg"); Ligne(t, "Départ", c.VilleDepart); Ligne(t, "Destination", c.VilleDestination); Ligne(t, "Frais", $"{c.Montant:N0} FCFA"); Ligne(t, "Type de port", c.TypePort == TypePort.PortPaye ? "Port payé" : "Port dû"); Ligne(t, "Paiement", c.EstPaye ? "PAYÉ" : "NON PAYÉ"); Ligne(t, "Statut", Libelle(c.Statut)); });
                col.Item().PaddingTop(20).Text("Signature de l'agent : ____________________       Signature du client : ____________________");
                col.Item().PaddingTop(10).Text("Document généré par l'application académique de gestion de transit.").FontSize(8).Italic().FontColor(Colors.Grey.Darken1);
            });
            page.Footer().AlignCenter().Text($"Document généré le {DateTime.Now:dd/MM/yyyy à HH:mm} • {c.CodeSuivi}").FontSize(8);
        })).GeneratePdf(path);
        return path;
    }

    public string GenererRecu(Paiement p, Colis c)
    {
        var path = Chemin($"Recu_{p.IdPaiement:000}_{c.CodeSuivi}");
        Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A5); page.Margin(30); page.DefaultTextStyle(x => x.FontSize(10));
            page.Header().Column(col => { col.Item().Text("GESTION DE TRANSIT").FontSize(19).Bold().FontColor(Colors.Blue.Darken3); col.Item().Text("REÇU DE PAIEMENT").FontSize(15).Bold(); col.Item().LineHorizontal(1).LineColor(Colors.Blue.Medium); });
            page.Content().PaddingVertical(18).Column(col =>
            {
                col.Spacing(10);
                col.Item().Background(Colors.Green.Lighten4).Padding(12).Text("PAIEMENT CONFIRMÉ — SIMULATION").Bold().FontColor(Colors.Green.Darken3);
                col.Item().Text($"N° reçu : REC-{p.IdPaiement:000000}");
                col.Item().Text($"Date : {p.DatePaiement:dd/MM/yyyy à HH:mm}");
                col.Item().Text($"Code colis : {c.CodeSuivi}");
                col.Item().Text($"Payeur : {p.Payeur}");
                col.Item().Text($"Mode : {Libelle(p.Mode)}");
                if (!string.IsNullOrWhiteSpace(p.Reference)) col.Item().Text($"Référence déclarée : {p.Reference}");
                col.Item().PaddingVertical(8).Background(Colors.Blue.Lighten5).Padding(12).Text($"MONTANT REÇU : {p.Montant:N0} FCFA").FontSize(16).Bold().FontColor(Colors.Blue.Darken3);
                col.Item().Text("Ce reçu atteste uniquement d'une simulation de paiement réalisée dans le cadre du projet académique. Aucun transfert financier réel n'a été effectué.").FontSize(8).Italic();
            });
            page.Footer().AlignCenter().Text("Merci pour votre confiance.").FontSize(9);
        })).GeneratePdf(path);
        return path;
    }

    private static void Ligne(TableDescriptor t, string a, string b) { t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(a).SemiBold(); t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(b); }
    private static string Chemin(string nom) { var dir = Path.Combine(AppContext.BaseDirectory, "Documents"); Directory.CreateDirectory(dir); return Path.Combine(dir, nom + ".pdf"); }
    public static string Libelle(StatutColis s) => s switch { StatutColis.Enregistre => "Enregistré", StatutColis.EnTransit => "En transit", StatutColis.Arrive => "Arrivé", _ => "Livré" };
    public static string Libelle(ModePaiement m) => m switch { ModePaiement.Especes => "Espèces", ModePaiement.VirementBancaire => "Virement bancaire", ModePaiement.OrangeMoney => "Orange Money", _ => "MTN Mobile Money" };
}
