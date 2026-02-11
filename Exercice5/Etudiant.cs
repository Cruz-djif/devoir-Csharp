using System;

namespace ExercicesPOO.Exercice5
{
    public class Etudiant
    {
        private string _nom = "";
        private string _prenom = "";
        private float _moyenne;

        public string Nom
        {
            get { return _nom; }
            set { _nom = value; }
        }

        public string Prenom
        {
            get { return _prenom; }
            set { _prenom = value; }
        }

        public float Moyenne
        {
            get { return _moyenne; }
            set
            {
                if (value >= 0 && value <= 20)
                {
                    _moyenne = value;
                }
                else
                {
                    Console.WriteLine($"Erreur : La moyenne {value} n'est pas valide (doit être entre 0 et 20).");
                }
            }
        }

        public Etudiant(string nom, string prenom, float moyenne)
        {
            Nom = nom;
            Prenom = prenom;
            Moyenne = moyenne;
        }

        public void AfficherInfo()
        {
            Console.WriteLine($"Étudiant : {Prenom} {Nom}, Moyenne : {Moyenne}/20");
        }
    }
}
