using System;

class Livre : Document
{
    public int NombreDePages { get; set; }

    public Livre(string titre, string auteur, int annee, int nombreDePages)
        : base(titre, auteur, annee)
    {
        NombreDePages = nombreDePages;
    }

    public override string AfficherDetails()
    {
        return $"[LIVRE] {Titre} par {Auteur} ({Annee}) - {NombreDePages} pages";
    }
}
