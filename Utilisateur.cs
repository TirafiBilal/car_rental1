namespace cars
{
    public class Utilisateur
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Telephone { get; set; }

        public Utilisateur(string nom, string prenom, string tel)
        {
            Nom = nom;
            Prenom = prenom;
            Telephone = tel;
        }
    }
}