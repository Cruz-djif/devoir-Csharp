using System;

namespace ExercicesPOO.Exercice4
{
    public class CompteBancaire
    {
        private decimal _solde;

        public CompteBancaire(decimal soldeInitial)
        {
            _solde = soldeInitial;
        }

        public void Deposer(decimal montant)
        {
            if (montant > 0)
            {
                _solde += montant;
                Console.WriteLine($"Dépôt de {montant} effectué. Nouveau solde : {_solde}");
            }
            else
            {
                Console.WriteLine("Le montant du dépôt doit être positif.");
            }
        }

        public void Retirer(decimal montant)
        {
            if (montant > 0)
            {
                if (_solde >= montant)
                {
                    _solde -= montant;
                    Console.WriteLine($"Retrait de {montant} effectué. Nouveau solde : {_solde}");
                }
                else
                {
                    Console.WriteLine("Solde insuffisant pour ce retrait.");
                }
            }
            else
            {
                Console.WriteLine("Le montant du retrait doit être positif.");
            }
        }

        public decimal ObtenirSolde()
        {
            return _solde;
        }
    }
}
