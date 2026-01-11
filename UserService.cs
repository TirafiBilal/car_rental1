using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace cars
{
    public static class UserService
    {
        // 1. Point to the SAME folder as ServiceLocation (bin/Debug/Data)
        private static string AppFolder => AppDomain.CurrentDomain.BaseDirectory;
        private static string DossierData => Path.Combine(AppFolder, "Data");

        // 2. Define the file path
        private static string FichierUsers => Path.Combine(DossierData, "users.txt");

        public static bool AuthenticateUser(string username, string password, out Utilisateur user)
        {
            user = null;
            if (!File.Exists(FichierUsers)) return false;

            var lines = File.ReadAllLines(FichierUsers);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 3 && parts[0] == username && parts[1] == password)
                {
                    user = new Utilisateur(parts[0], parts[1], parts[2]);
                    return true;
                }
            }
            return false;
        }

        public static bool RegisterUser(string username, string password, string phone)
        {
            // Auto-create folder if missing (Safety Check)
            if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);

            // Check if user already exists
            if (File.Exists(FichierUsers))
            {
                var lines = File.ReadAllLines(FichierUsers);
                if (lines.Any(l => l.StartsWith(username + "|"))) return false;
            }

            // Append new user
            File.AppendAllText(FichierUsers, $"{username}|{password}|{phone}{Environment.NewLine}");
            return true;
        }
    }
}