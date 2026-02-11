using System;

namespace ExercicesPOO.Exercice3
{
    public class Rectangle
    {
        private int _largeur;
        private int _hauteur;

        public Rectangle(int largeur, int hauteur)
        {
            _largeur = largeur;
            _hauteur = hauteur;
        }

        public int CalculerAire()
        {
            return _largeur * _hauteur;
        }

        public int CalculerPerimetre()
        {
            return 2 * (_largeur + _hauteur);
        }
    }
}
