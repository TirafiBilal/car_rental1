namespace cars
{
    public class Voiture
    {
        // ==========================================
        // THESE MUST BE PROPERTIES { get; set; }
        // ==========================================
        public string Modele { get; set; }
        public int Disponible { get; set; }

        // This is what shows the image. 
        // If you don't have { get; set; }, it stays blank.
        public string ImageUrl { get; set; }

        public string FicheTechnique { get; set; }
        public CategorieVoiture Categorie { get; set; }

        public string DisplayStock => $"{Disponible} Dispo";
    }
}