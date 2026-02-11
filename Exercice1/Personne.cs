using System;

namespace ExercicesPOO.Exercice1
{
    public class Personne
    {
        public string Nom;
        public int Age;

        public Personne(string nom, int age)
        {
            Nom = nom;
            Age = age;
        }

        public void AfficherInfo()
        {
            Console.WriteLine($"Nom : {Nom}, Âge : {Age} ans");
        }
    }
}
