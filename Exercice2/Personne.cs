using System;

namespace ExercicesPOO.Exercice2
{
    public class Personne
    {
        private string _nom = "";
        private int _age;

        public string Nom
        {
            get { return _nom; }
            set { _nom = value; }
        }

        public int Age
        {
            get { return _age; }
            set 
            {
                if (value >= 0)
                {
                    _age = value;
                }
                else
                {
                    Console.WriteLine("Erreur : L'âge doit être positif.");
                }
            }
        }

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
