using Microsoft.UI.Xaml.Controls;
using Microsoft.WindowsAppSDK.Runtime.Packages;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NomDuProjetBdProg
{
    class SingletonCentreDeLoisire
    {
        //connection BD
        string connectionString;

        //observable connection sur Activite, TypeActivite, Adherent, Seance, Appreciation
        ObservableCollection<Appreciation> listeAppreciation;
        ObservableCollection<Seance> listeSeances;
        ObservableCollection<Activite> listeActivites;
        ObservableCollection<TypeActivite> listeTypeActivites;
        ObservableCollection<Adherent> listeAdherents;

        static SingletonCentreDeLoisire instance = null;

        private SingletonCentreDeLoisire()
        {
            connectionString = "Server=cours.cegep3r.info;Database=a2026_420345ri_gr2_6297525-xabi-chevalier;Uid=6297525;Pwd=6297525;";
            listeAppreciation = new ObservableCollection<Appreciation>();
            listeSeances = new ObservableCollection<Seance>();
            listeActivites = new ObservableCollection<Activite>();
            listeTypeActivites = new ObservableCollection<TypeActivite>();
            listeAdherents = new ObservableCollection<Adherent>();
        }

        //retourne l’instance du singleton
        public static SingletonCentreDeLoisire getInstance()
        {
            if (instance == null) { instance = new SingletonCentreDeLoisire(); }
            return instance;
        }

        //Propriété qui retourne la liste des Activites, Adherents, Seances, Appreciation
        public ObservableCollection<Appreciation> ListeAppreciation => listeAppreciation;
        public ObservableCollection<Seance> ListeSeances => listeSeances;
        public ObservableCollection<TypeActivite> ListeTypeActivites => listeTypeActivites;
        public ObservableCollection<Activite> ListeActivites => listeActivites;
        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

        //charge la liste avec tous les Activites
        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from Activite";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id_ac = r.GetInt32("id_ac");
                string title = r.GetString("titre");
                DateTime date = r.GetDateTime("date");
                Activite evenement = new Activite { Id_ac = id_ac, Titre = title, Date = date };
                tempListe.Add(evenement);
            }
            listeActivites.Clear();
            foreach (Activite activite in tempListe)
            {
                listeActivites.Add(activite);
            }
        }

        //charge la liste avec tous les TypeActivites
        public async Task chargerTypeActivites()
        {
            List<TypeActivite> tempListe = new List<TypeActivite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from TypeActivite";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                string nom = r.GetString("nom");
                TypeActivite typeActivite = new TypeActivite { Nom = nom};
                tempListe.Add(typeActivite);
            }
            listeActivites.Clear();
            foreach (TypeActivite typeActivite in tempListe)
            {
                listeTypeActivites.Add(typeActivite);
            }
        }

        //charge la liste avec tous les Adherents
        public async Task chargerAdherents()
        {
            List<Adherent> tempListe = new List<Adherent>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from Adherent";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id_ad = r.GetInt32("id");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                DateTime dateNaissance = r.GetDateTime("dateNaissance");
                int age = r.GetInt32("age");
                Adherent adherent = new Adherent { Id_ad = id_ad, Nom = nom, Prenom = prenom, Adresse = adresse, DateNaissance = dateNaissance, Age = age };
                tempListe.Add(adherent);
            }
            listeAdherents.Clear();
            foreach (Adherent adherent in tempListe)
            {
                listeAdherents.Add(adherent);
            }
        }

        //charge la liste avec tous les Seances
        public async Task chargerSeances()
        {
            List<Seance> tempListe = new List<Seance>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from Seance";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id_se = r.GetInt32("id_se");
                string title = r.GetString("titre");
                DateTime date = r.GetDateTime("date");
                Seance evenement = new Seance { Id_se = id_se, };
                tempListe.Add(evenement);
            }
            listeSeances.Clear();
            foreach (Seance seance in tempListe)
            {
                listeSeances.Add(seance);
            }
        }

        //charge la liste avec tous les AppreciationSeances
        public async Task chargerAppreciationSeances()
        {
            List<Evenement> tempListe = new List<Evenement>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from evenement";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id = r.GetInt32("id");
                string title = r.GetString("titre");
                DateTime date = r.GetDateTime("date");
                Evenement evenement = new Evenement { Id = id, Titre = title, Date = date };
                tempListe.Add(evenement);
            }
            listeEvenements.Clear();
            foreach (Evenement evenement in tempListe)
            {
                listeEvenements.Add(evenement);
            }
        }











        public async Task<int> nombreEvenements()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from evenement";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }

        //ajoute un evenement dans la liste
        public async Task ajouterEvenement(string title, DateTime date)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into evenement(id, titre, dateEvenement) values(null, @title, @date) ";
            commande.Parameters.AddWithValue("@title", title);
            commande.Parameters.AddWithValue("@date", date);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                int id = Convert.ToInt32(commande.LastInsertedId);
                Evenement evenement = new Evenement { Id = id, Titre = title, Date = date };
                listeEvenements.Add(evenement);
            }
        }

        //modifie un evenement
        public async Task modifierEvenement(int id, string title, DateTime date)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update evenement set titre=@title, dateEvenement=@date where id = @id";
            commande.Parameters.AddWithValue("@id", id);
            commande.Parameters.AddWithValue("@title", title);
            commande.Parameters.AddWithValue("@date", date);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Evenement evenement = listeEvenements.FirstOrDefault(e => e.Id == id);
                if (evenement != null)
                {
                    int index = listeEvenements.IndexOf(evenement);
                    listeEvenements[index] = new Evenement { Id = id, Titre = title, Date = date };
                }
            }
        }

        //supprime un evenement en fonction de son id
        public async Task supprimerEvenement(int id)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from evenement where id = @id";
            commande.Parameters.AddWithValue("@id", id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Evenement evenement = listeEvenements.FirstOrDefault(e => e.Id == id);
                if (evenement != null) { listeEvenements.Remove(evenement); }
            }
        }

        //Search bar by title
        public async Task rechercheParTitre(string recherche)
        {
            List<Evenement> tempListe = new List<Evenement>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM evenement WHERE titre LIKE @recherche";
            commande.Parameters.AddWithValue("@recherche", $"{recherche}%");
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Evenement evenement = new Evenement { Id = r.GetInt32("id"), Titre = r.GetString("titre"), Date = r.GetDateTime("dateEvenement") };
                tempListe.Add(evenement);
            }
            listeEvenements.Clear();
            foreach (Evenement evenement in tempListe)
            {
                listeEvenements.Add(evenement);
            }
        }
    }
}
