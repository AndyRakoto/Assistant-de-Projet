using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Tache
{
    public string Nom;
    public string Reference;
    public bool EstTermine = false;

    public Tache(string Nom, string Reference)
    {
        this.Nom = Nom;
        this.Reference = Reference;
        Console.WriteLine("Tache créée : " + Nom + " avec la référence : " + Reference);
    }
}

public class Program
{
    public static void LectureFichier(List<Tache>T)
    {

        string cheminDossier = @"D:\Programmation\C#\Assistant_Projet\";
            string[] fichiersTexte = Directory.GetFiles(cheminDossier, "*.txt");
            foreach (string fichier in fichiersTexte)
            {
                string[] lignes = File.ReadAllLines(fichier);
                foreach (Tache tache in T)
                {
                    string motif = tache.Reference + ": Done";
                    foreach (string ligne in lignes)
                    {
                        if (ligne.Contains(motif, StringComparison.OrdinalIgnoreCase))
                        {
                            tache.EstTermine = true;
                            break;
                        }
                    }
                }
            }
    }

    public static void Input(List<Tache>T){
        Console.WriteLine("Entrer le nombre de Tache :");
        string? saisieNbre = Console.ReadLine();
        int Nbre = int.TryParse(saisieNbre, out int n) ? n : 0;

        for (int i = 0; i < Nbre; i++)
        {
            Console.WriteLine("Nom du Tache " + (i + 1) + ":");
            string Nom = Console.ReadLine() ?? "";

            Console.WriteLine("Reference du Tache " + (i + 1) + ":");
            string Ref = Console.ReadLine() ?? "";

            Tache V = new Tache(Nom, Ref);
            T.Add(V);
            Console.WriteLine("Tache ajoutée avec succès");
        }
    }

    public static void Affichage(List<Tache>T){
        LectureFichier(T);
        int cpt=0;
        foreach (Tache tache in T)
        {
            if(tache.EstTermine == true){
                cpt += 1;
            }
            Console.WriteLine("------------------------------");
            Console.WriteLine("Nom:" + tache.Nom + "| Reference:" + tache.Reference + "| Terminé? : " + tache.EstTermine);
        }
        Console.WriteLine("------------------------------");
        if (T.Count > 0)
        {
            double pourcentage = (double)cpt / T.Count * 100;
            Console.WriteLine($"Avancement : {cpt}/{T.Count} tâches terminées ({pourcentage:F1}%)");
        }
        else
        {
            Console.WriteLine("Avancement : 0/0 tâche (0.0%)");
        }
    }

    public static void ChargerSauvegarde(List<Tache>T)
    {
        string chemin = @"D:\Programmation\C#\Assistant_Projet\data.csv";
        if (File.Exists(chemin))
        {
            Console.WriteLine("Sauvegarde trouvé charger le Fichier ? (0/N)");
            string? reponse = Console.ReadLine();
            if (reponse == "O")
            {
                   string[] Lignes = File.ReadAllLines(chemin);
                   foreach( string Ligne in Lignes)
                   {
                        string[] s = Ligne.Split(',');
                        if (s.Length == 3)
                        {
                            Tache Ts = new Tache(s[0],s[1]);
                            bool.TryParse(s[2] , out bool estTermine);
                            Ts.EstTermine = estTermine;
                            T.Add(Ts);
                        }
                   }
            }
             else 
            {
                Input(T);
            }
        }
        else 
        {
            Input(T);
        }
    }

    public static void Sauvegarde(List<Tache>T)
    {
        List<string> Lignes = [];
        string chemin =  @"D:\Programmation\C#\Assistant_Projet\data.csv";
        File.WriteAllLines(chemin, Lignes);
            Console.WriteLine("Sauvegarde trouvé écrasez?(O/N)");
            string? reponse = Console.ReadLine();
            if (reponse == "O"){
                foreach (Tache tache in T){
                    Lignes.Add(tache.Nom+","+tache.Reference+","+tache.EstTermine);
                }
                File.WriteAllLines(chemin, Lignes);
            }
    }

    public static void Menu(List<Tache>T)
    {
        while (true)
                   {
                        Console.WriteLine("1.Ajouter , 2.Afficher, 3.Sauvegarder,4.exit");
                        int? s = int.Parse(Console.ReadLine());
                        if( s == 1)
                        {
                            Console.WriteLine("Nom du Tache");
                            string a = Console.ReadLine();
                            Console.WriteLine("Nom du Tache");
                            string b = Console.ReadLine();
                            Tache ts = new Tache (a,b);
                            T.Add(ts);

                        }else if( s == 2)
                        {
                            Affichage(T);
                        }else if( s == 3)
                        {
                            Sauvegarde(T);
                        }else
                        {
                            break;
                        }

                   }
    }

    public static void Main(string[] args)
    {
        Console.WriteLine ("Assistant de Projet ");
        List<Tache> T = [];
        ChargerSauvegarde(T);
        Menu(T);
    }
}
