using System.Collections.Generic;
using System.Linq; // Make sure this is here for .Sum()

namespace cars
{
    public class CategorieVoiture
    {
        public string Nom { get; set; }
        public decimal PrixParJour { get; set; }

        // This calculates the total sum automatically
        public int Disponible => ListeVoitures.Sum(v => v.Disponible);

        public List<Voiture> ListeVoitures { get; set; } = new List<Voiture>();

        public CategorieVoiture(string nom, decimal prix)
        {
            Nom = nom;
            PrixParJour = prix;
        }
    }
}