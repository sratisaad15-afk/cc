using System;

class Program
{
    static void Main()
    {
        Bibliotheque b = new Bibliotheque();

        while (true)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Ajouter document");
            Console.WriteLine("2. Afficher tous");
            Console.WriteLine("3. Rechercher");
            Console.WriteLine("4. Supprimer");
            Console.WriteLine("5. Sauvegarder");
            Console.WriteLine("6. Charger");
            Console.WriteLine("7. Quitter");

            Console.Write("Choix : ");
            string choix = Console.ReadLine();

            try
            {
                if (choix == "1")
                {
                    Console.WriteLine("1= Livre | 2= Magazine | 3= PDF");
                    string type = Console.ReadLine();

                    Console.Write("Titre : ");
                    string t = Console.ReadLine();

                    Console.Write("Auteur : ");
                    string a = Console.ReadLine();

                    Console.Write("Annee : ");
                    int an = int.Parse(Console.ReadLine());

                    if (type == "1")
                    {
                        Console.Write("Nombre pages : ");
                        int p = int.Parse(Console.ReadLine());
                        b.AjouterDocument(new Livre(t, a, an, p));
                    }
                    else if (type == "2")
                    {
                        Console.Write("Numero : ");
                        int n = int.Parse(Console.ReadLine());
                        b.AjouterDocument(new Magazine(t, a, an, n));
                    }
                    else if (type == "3")
                    {
                        Console.Write("Taille (Mo) : ");
                        double mo = double.Parse(Console.ReadLine());
                        b.AjouterDocument(new DocumentPDF(t, a, an, mo));
                    }
                }
                else if (choix == "2")
                    b.AfficherTous();

                else if (choix == "3")
                {
                    Console.Write("Mot clé : ");
                    string m = Console.ReadLine();

                    var res = b.Rechercher(m);
                    foreach (var d in res)
                        Console.WriteLine(d.AfficherDetails());
                }
                else if (choix == "4")
                {
                    Console.Write("ID : ");
                    Guid id = Guid.Parse(Console.ReadLine());
                    b.SupprimerDocument(id);
                }
                else if (choix == "5")
                {
                    Console.Write("Chemin : ");
                    b.Sauvegarder(Console.ReadLine());
                }
                else if (choix == "6")
                {
                    Console.Write("Chemin : ");
                    b.Charger(Console.ReadLine());
                }
                else if (choix == "7")
                    break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
    }
}
