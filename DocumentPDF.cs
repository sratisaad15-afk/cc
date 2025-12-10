using System;

class DocumentPDF : Document
{
    public double TailleEnMo { get; set; }

    public DocumentPDF(string titre, string auteur, int annee, double taille)
        : base(titre, auteur, annee)
    {
        TailleEnMo = taille;
    }

    public override string AfficherDetails()
    {
        return $"[PDF] {Titre} par {Auteur} ({Annee}) - {TailleEnMo} Mo";
    }
}
