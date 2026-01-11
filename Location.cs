
using System;

namespace cars
{
    public class Location
    {
        public Utilisateur User { get; set; }

        // CORRECTION : On utilise 'Voiture' (le modèle précis) et non plus 'CategorieVoiture'
        public Voiture Voiture { get; set; }

        public int DureeJours { get; set; }
        public DateTime DateLocation { get; set; }
        public bool EstRetournee { get; set; }

        // Aides à l'affichage pour la liste
        public string DisplayText => $"{Voiture?.Modele} - {DureeJours} Jours";
        public string DisplayDate => $"Loué le: {DateLocation.ToShortDateString()}";
    }
}
