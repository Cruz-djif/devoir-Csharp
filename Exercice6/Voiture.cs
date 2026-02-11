using System;

namespace ExercicesPOO.Exercice6
{
    public class Voiture
    {
        private string _marque;
        private int _vitesse;
        private bool _estDemarree;

        public Voiture(string marque)
        {
            _marque = marque;
            _vitesse = 0;
            _estDemarree = false;
        }

        public void Demarrer()
        {
            if (!_estDemarree)
            {
                _estDemarree = true;
                Console.WriteLine($"La voiture {_marque} démarre.");
            }
            else
            {
                Console.WriteLine($"La voiture {_marque} est déjà démarrée.");
            }
        }

        public void Accelerer(int increment)
        {
            if (_estDemarree)
            {
                if (increment > 0)
                {
                    _vitesse += increment;
                    Console.WriteLine($"La voiture accélère. Vitesse actuelle : {_vitesse} km/h");
                }
                else
                {
                    Console.WriteLine("L'accélération doit être positive.");
                }
            }
            else
            {
                Console.WriteLine("Impossible d'accélérer : la voiture n'est pas démarrée.");
            }
        }

        public void Freiner(int decrement)
        {
            if (decrement > 0)
            {
                _vitesse -= decrement;
                if (_vitesse < 0) _vitesse = 0;
                Console.WriteLine($"La voiture freine. Vitesse actuelle : {_vitesse} km/h");
            }
            else
            {
                Console.WriteLine("Le freinage doit être positif.");
            }
        }

        public void Arreter()
        {
            if (_estDemarree)
            {
                _vitesse = 0;
                _estDemarree = false;
                Console.WriteLine($"La voiture {_marque} s'arrête.");
            }
            else
            {
                Console.WriteLine($"La voiture {_marque} est déjà à l'arrêt.");
            }
        }
    }
}
