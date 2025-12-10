using System;
using System.Collections.Generic;
using System.IO;

class Bibliotheque
{
    public List<Document> Documents = new List<Document>();

    public void AjouterDocument(Document d)
    {
        Documents.Add(d);
    }

    public void SupprimerDocument(Guid id)
    {
        bool found = false;

        for (int i = 0; i < Documents.Count; i++)
        {
            if (Documents[i].Id == id)
            {
                Documents.RemoveAt(i);
                found = true;
                break;
            }
        }

        if (!found)
            throw new DocumentNonTrouveException("Document non trouvé !");
    }

    public List<Document> Rechercher(string mot)
    {
        List<Document> results = new List<Document>();

        foreach (var d in Documents)
        {
           
            if ((d.Titre != null && d.Titre.Contains(mot)) || 
                (d.Auteur != null && d.Auteur.Contains(mot)))
                results.Add(d);
        }

        if (results.Count == 0)
            throw new DocumentNonTrouveException("Aucun document trouvé !");

        return results;
    }

    public void AfficherTous()
    {
        foreach (var d in Documents)
            Console.WriteLine(d.AfficherDetails());
    }

    public void Sauvegarder(string chemin)
    {
        using (FileStream fs = new FileStream(chemin, FileMode.Create))
        using (StreamWriter sw = new StreamWriter(fs))
        {
            foreach (var d in Documents)
            {
               
                if (d is Livre l)
                    sw.WriteLine($"LIVRE;{l.Titre};{l.Auteur};{l.Annee};{l.NombreDePages};{l.Id}");

             
                if (d is Magazine m)
                    sw.WriteLine($"MAGAZINE;{m.Titre};{m.Auteur};{m.Annee};{m.Numero};{m.Id}");

                if (d is DocumentPDF p)
                    sw.WriteLine($"PDF;{p.Titre};{p.Auteur};{p.Annee};{p.TailleEnMo};{p.Id}");
            }
        }
        Console.WriteLine("Sauvegarde réussie !");
    }

    public void Charger(string chemin)
    {
        if (!File.Exists(chemin))
            throw new FileNotFoundException("Fichier introuvable");

        Documents.Clear();

        using (StreamReader sr = new StreamReader(chemin))
        {
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split(';');

                if (parts.Length < 6)
                    continue; 

                string type = parts[0];
                string titre = parts[1];
                string auteur = parts[2];
                int annee = int.Parse(parts[3]);
                Guid id = Guid.Parse(parts[5]); 

                Document doc = null;

                if (type == "LIVRE")
                {
                    int pages = int.Parse(parts[4]);
                    doc = new Livre(titre, auteur, annee, pages);
                }
                else if (type == "MAGAZINE")
                {
                    int numero = int.Parse(parts[4]);
                    doc = new Magazine(titre, auteur, annee, numero);
                }
                else if (type == "PDF")
                {
                    double taille = double.Parse(parts[4]);
                    doc = new DocumentPDF(titre, auteur, annee, taille);
                }

              
                if (doc != null)
                {
                    doc.Id = id;
                    Documents.Add(doc);
                }
            }
        }
        Console.WriteLine("Chargement terminé !");
    }
}