using System;
using ExercicesPOO.Exercice1;
using ExercicesPOO.Exercice3;
using ExercicesPOO.Exercice4;
using ExercicesPOO.Exercice5;
using ExercicesPOO.Exercice6;

namespace ExercicesPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" EXERCICES DE PROGRAMMATION ORIENTÉE OBJET \n");

            // Exercice 1
            Ex1_Demo();

            // Exercice 2
            Ex2_Demo();

            // Exercice 3
            Ex3_Demo();

            // Exercice 4
            Ex4_Demo();

            // Exercice 5
            Ex5_Demo();

            // Exercice 6
            Ex6_Demo();

            Console.WriteLine("\n FIN DES EXERCICES ");
        }

        static void Ex1_Demo()
        {
            Console.WriteLine(" EXERCICE 1 : ");
            Exercice1.Personne p1 = new Exercice1.Personne("Alice", 25);
            p1.AfficherInfo();

            Exercice1.Personne p2 = new Exercice1.Personne("Bob", 30);
            p2.AfficherInfo();
            Console.WriteLine();
        }

        static void Ex2_Demo()
        {
            Console.WriteLine(" EXERCICE 2 : ");
            Exercice2.Personne p = new Exercice2.Personne("Charlie", 20);
            p.AfficherInfo();

            Console.WriteLine("Tentative de mettre un âge négatif (-5) :");
            p.Age = -5;
            p.AfficherInfo();
            Console.WriteLine();
        }

        static void Ex3_Demo()
        {
            Console.WriteLine(" EXERCICE 3 : ");
            Rectangle rect = new Rectangle(5, 10);
            Console.WriteLine($"Rectangle de 5x10");
            Console.WriteLine($"Aire : {rect.CalculerAire()}");
            Console.WriteLine($"Périmètre : {rect.CalculerPerimetre()}");
            Console.WriteLine();
        }

        static void Ex4_Demo()
        {
            Console.WriteLine(" EXERCICE 4 : ");
            CompteBancaire compte = new CompteBancaire(100);
            Console.WriteLine($"Solde initial : {compte.ObtenirSolde()}");
            
            compte.Deposer(50);
            compte.Retirer(30);
            compte.Retirer(200);
            Console.WriteLine();
        }

        static void Ex5_Demo()
        {
            Console.WriteLine(" EXERCICE 5 : ");
            Etudiant e1 = new Etudiant("Dupont", "Jean", 15);
            e1.AfficherInfo();

            Console.WriteLine("Tentative de mettre une moyenne à 25 :");
            e1.Moyenne = 25;
            e1.AfficherInfo();
            Console.WriteLine();
        }

        static void Ex6_Demo()
        {
            Console.WriteLine(" EXERCICE 6 : ");
            Voiture v = new Voiture("Ferrari");
            
            v.Accelerer(50);
            v.Demarrer();
            v.Accelerer(50);
            v.Freiner(20);
            v.Arreter();
            Console.WriteLine();
        }
    }
}
