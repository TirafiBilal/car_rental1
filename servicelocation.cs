using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace cars
{
    public static class ServiceLocation
    {
        // --- DATA ---
        public static List<CategorieVoiture> Categories = new List<CategorieVoiture>
        {
            new CategorieVoiture("Economique", 200) { ListeVoitures = new List<Voiture>() },
            new CategorieVoiture("Classique", 400) { ListeVoitures = new List<Voiture>() },
            new CategorieVoiture("Premium", 800) { ListeVoitures = new List<Voiture>() }
        };

        static ServiceLocation()
        {
            foreach (var cat in Categories) foreach (var car in cat.ListeVoitures) car.Categorie = cat;
        }

        // --- PATHS ---
        private static string AppFolder => AppDomain.CurrentDomain.BaseDirectory;
        private static string DossierData => Path.Combine(AppFolder, "Data");
        private static string FichierStock => Path.Combine(DossierData, "stock_models.txt");
        private static string FichierRentals => Path.Combine(DossierData, "rentals.txt");

        // --- LOAD LOGIC ---
        public static void Charger()
        {
            // 1. Clear Lists (Start Empty)
            foreach (var cat in Categories) cat.ListeVoitures.Clear();

            // 2. Setup Data Folder if missing
            if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);

            // 3. CHECK FILE: If missing or empty, STOP HERE.
            // This prevents the app from creating default cars.
            if (!File.Exists(FichierStock)) return;

            // 4. FIND ASSETS (Smart Check)
            string assetsPath = Path.Combine(AppFolder, "assets");
            if (!Directory.Exists(assetsPath)) assetsPath = Path.Combine(AppFolder, "Assets");

            try
            {
                string[] lignes = File.ReadAllLines(FichierStock);

                foreach (string ligne in lignes)
                {
                    if (string.IsNullOrWhiteSpace(ligne)) continue;
                    string[] parts = ligne.Split(';');

                    // Format: Make;Model;Category;Stock
                    if (parts.Length >= 4)
                    {
                        string make = parts[0].Trim();
                        string model = parts[1].Trim();
                        string catName = parts[2].Trim();
                        if (!int.TryParse(parts[3].Trim(), out int dispo)) dispo = 0;

                        var targetCategory = Categories.FirstOrDefault(c => c.Nom.Equals(catName, StringComparison.OrdinalIgnoreCase));

                        if (targetCategory != null)
                        {
                            string imagePath = FindLocalImage(assetsPath, make, model);

                            targetCategory.ListeVoitures.Add(new Voiture
                            {
                                Modele = $"{make} {model}",
                                Disponible = dispo,
                                Categorie = targetCategory,
                                ImageUrl = imagePath,
                                FicheTechnique = "Description automatique."
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erreur chargement: " + ex.Message); }
        }

        private static string FindLocalImage(string folderPath, string make, string model)
        {
            string defaultImg = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/65/No-Image-Placeholder.svg/330px-No-Image-Placeholder.svg.png";

            if (!Directory.Exists(folderPath)) return defaultImg;

            string[] possibleNames = new string[]
            {
                $"{make}{model}".Replace(" ", "").ToLower(),
                $"{make} {model}",
                $"{make}_{model}".ToLower()
            };

            string[] extensions = new string[] { ".jpg", ".png", ".jpeg", ".webp" };

            foreach (string name in possibleNames)
            {
                foreach (string ext in extensions)
                {
                    string fullPath = Path.Combine(folderPath, name + ext);
                    if (File.Exists(fullPath)) return fullPath;
                }
            }
            return defaultImg;
        }

        // --- SAVE / RENT / RETURN ---
        public static void SauvegarderStock()
        {
            try
            {
                if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);
                using (StreamWriter sw = new StreamWriter(FichierStock))
                {
                    foreach (var cat in Categories)
                    {
                        foreach (var v in cat.ListeVoitures)
                        {
                            string[] parts = v.Modele.Split(new[] { ' ' }, 2);
                            string name = parts[0];
                            string model = parts.Length > 1 ? parts[1] : v.Modele;
                            sw.WriteLine($"{name};{model};{cat.Nom};{v.Disponible}");
                        }
                    }
                }
            }
            catch { }
        }

        public static bool Louer(Utilisateur user, Voiture voiture, int jours)
        {
            if (voiture.Disponible > 0)
            {
                voiture.Disponible--;
                SauvegarderStock();
                string line = $"{user.Nom}|{voiture.Modele}|{jours}|{DateTime.Now}|false|{user.Telephone}";
                File.AppendAllText(FichierRentals, line + Environment.NewLine);
                return true;
            }
            try { ModernMsg.Show($"{voiture.Modele} n'est plus disponible.", "Stock épuisé", "warning"); }
            catch { MessageBox.Show("Stock épuisé"); }
            return false;
        }

        public static decimal Retourner(Location loc)
        {
            if (loc.EstRetournee) return 0;
            loc.Voiture.Disponible++;
            SauvegarderStock();
            UpdateRentalFile(loc);
            loc.EstRetournee = true;
            return loc.DureeJours * loc.Voiture.Categorie.PrixParJour;
        }

        private static void UpdateRentalFile(Location locToReturn)
        {
            if (!File.Exists(FichierRentals)) return;
            var lines = File.ReadAllLines(FichierRentals).ToList();
            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 5 && parts[0] == locToReturn.User.Nom && parts[1] == locToReturn.Voiture.Modele && parts[4].ToLower() == "false")
                {
                    string newLine = $"{parts[0]}|{parts[1]}|{parts[2]}|{parts[3]}|true";
                    if (parts.Length > 5) newLine += "|" + parts[5];
                    lines[i] = newLine;
                    break;
                }
            }
            File.WriteAllLines(FichierRentals, lines);
        }

        public static List<Location> GetActiveRentals(Utilisateur u)
        {
            var list = new List<Location>();
            if (!File.Exists(FichierRentals)) return list;
            var lines = File.ReadAllLines(FichierRentals);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 5 && parts[0] == u.Nom && parts[4].ToLower() == "false")
                {
                    var cat = Categories.FirstOrDefault(c => c.ListeVoitures.Any(v => v.Modele == parts[1]));
                    var car = cat?.ListeVoitures.FirstOrDefault(v => v.Modele == parts[1]);
                    if (car != null)
                    {
                        list.Add(new Location { User = u, Voiture = car, DureeJours = int.Parse(parts[2]), DateLocation = DateTime.Parse(parts[3]), EstRetournee = false });
                    }
                }
            }
            return list;
        }
    }
}