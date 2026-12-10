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
        //=========================================================================================
        //======================================Connection BD======================================
        //=========================================================================================
        string connectionString;
        //=========================================================================================
        //==================================Observable collections=================================
        //=========================================================================================
        ObservableCollection<Participation> listeParticipations;
        ObservableCollection<Seance> listeSeances;
        ObservableCollection<Activite> listeActivites;
        ObservableCollection<TypeActivite> listeTypeActivites;
        ObservableCollection<Adherent> listeAdherents;
        //=========================================================================================
        //=======================================instance==========================================
        //=========================================================================================
        static SingletonCentreDeLoisire instance = null;
        //=========================================================================================
        //=================================constructeur privé======================================
        //=========================================================================================
        private SingletonCentreDeLoisire()
        {
            connectionString = "Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq13;Uid=6297525;Pwd=6297525;";
            listeParticipations = new ObservableCollection<Participation>();
            listeSeances = new ObservableCollection<Seance>();
            listeActivites = new ObservableCollection<Activite>();
            listeTypeActivites = new ObservableCollection<TypeActivite>();
            listeAdherents = new ObservableCollection<Adherent>();
        }
        //=========================================================================================
        //===================================Instanciation=========================================
        //=========================================================================================
        public static SingletonCentreDeLoisire getInstance()
        {
            if (instance == null) { instance = new SingletonCentreDeLoisire(); }
            return instance;
        }
        //=========================================================================================
        //====================================propriétées==========================================
        //=========================================================================================
        //Propriété qui retourne la liste des TypeActivites, Activites, Adherents, Seances, Participation
        public ObservableCollection<Participation> ListeParticipations => listeParticipations;
        public ObservableCollection<Seance> ListeSeances => listeSeances;
        public ObservableCollection<TypeActivite> ListeTypeActivites => listeTypeActivites;
        public ObservableCollection<Activite> ListeActivites => listeActivites;
        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;
        //=========================================================================================
        //==================================Charger les listes=====================================
        //=========================================================================================
        //charge la liste avec tous les Activites
        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                SELECT
                    a.id_ac,
                    a.nom,
                    a.details,
                    a.type,
                    a.image,
                    a.cout_organisation_client,
                    a.prix_vente_participation,
                    a.capacite_par_defaut,
                    a.lieu_par_defaut,
                    COALESCE(AVG(p.appreciation), 0) AS moyenne,
                    COUNT(p.appreciation) AS nombreEvaluations
                FROM Activite a
                LEFT JOIN Seance s ON s.id_activite = a.id_ac
                LEFT JOIN Participation p ON p.id_seance = s.id_se
                GROUP BY
                    a.id_ac,
                    a.nom,
                    a.details,
                    a.type,
                    a.image,
                    a.cout_organisation_client,
                    a.prix_vente_participation,
                    a.capacite_par_defaut,
                    a.lieu_par_defaut";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Activite evenement = new Activite
                {
                    Id_ac = r.GetInt32("id_ac"),
                    Nom = r.GetString("nom"),
                    Details = r.GetString("details"),
                    Type = new TypeActivite{Nom = r.GetString("type")},
                    Image = r.GetString("image"),
                    Cout_organisation_client = r.GetDecimal("cout_organisation_client"),
                    Prix_vente_participation = r.GetDecimal("prix_vente_participation"),
                    Capacite_par_defaut = r.GetInt32("capacite_par_defaut"),
                    Lieu_par_defaut = r.GetString("lieu_par_defaut"),
                    MoyenneAppreciation = r.GetDecimal("moyenne"),
                    NombreEvaluations = r.GetInt32("nombreEvaluations")
                };
                tempListe.Add(evenement);
            }
            listeActivites.Clear();
            foreach (Activite activite in tempListe)
            {
                listeActivites.Add(activite);
            }
            foreach (Activite activite in listeActivites)
            {
                activite.Seances.Clear();

                foreach (Seance seance in listeSeances)
                {
                    if (seance.Id_activite == activite.Id_ac)
                    {
                        activite.Seances.Add(seance);
                    }
                }
            }
        }
        // Charge les activités nécessaires à la création d'une séance
        public async Task<List<Activite>> chargerActivitesPourSeance()
        {
            List<Activite> tempListe = new List<Activite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT id_ac, nom FROM Activite";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                tempListe.Add(new Activite {Id_ac = r.GetInt32("id_ac"), Nom = r.GetString("nom")});
            }
            return tempListe;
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
            listeTypeActivites.Clear();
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
                int id_ad = r.GetInt32("id_ad");
                string nom = r.GetString("nom");
                string numero_id = r.GetString("numero_id");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                DateTime dateNaissance = r.GetDateTime("dateNaissance");
                Adherent adherent = new Adherent { Id_ad = id_ad, Numero_id = numero_id, Nom = nom, Prenom = prenom, Adresse = adresse, DateNaissance = dateNaissance };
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
                int id_activite = r.GetInt32("id_activite");
                string lieu = r.GetString("lieu");
                DateTime datetime_start = r.GetDateTime("datetime_start");
                DateTime datetime_end = r.GetDateTime("datetime_end");
                int capacite = r.GetInt32("capacite");
                Seance seance = new Seance { Id_se = id_se, Id_activite = id_activite, Lieu = lieu, Datetime_start = datetime_start, Datetime_end = datetime_end, Capacite = capacite };
                tempListe.Add(seance);
            }
            listeSeances.Clear();
            foreach (Seance seances in tempListe)
            {
                listeSeances.Add(seances);
            }
        }
        //charge la liste avec tous les Appreciations
        public async Task chargerParticipations()
        {
            List<Participation> tempListe = new List<Participation>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from Participation";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id_pa = r.GetInt32("id_pa");
                int id_seance = r.GetInt32("id_seance");
                int id_adherent = r.GetInt32("id_adherent");
                Int16 appreciation = r.GetInt16("appreciation");
                string commentaire = r.GetString("commentaire");
                Participation participation = new Participation { Id_pa = id_pa, Id_seance = id_seance, Id_adherent = id_adherent, Appreciation = appreciation, Commentaire = commentaire};
                tempListe.Add(participation);
            }
            listeParticipations.Clear();
            foreach (Participation participation in tempListe)
            {
                listeParticipations.Add(participation);
            }
        }
        //=========================================================================================
        //==================================Chercher le nombre=====================================
        //=========================================================================================
        // nombre de TypeActivites
        public async Task<int> nombreTypeActivites()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from TypeActivite ";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }
        // nombre d'Activites
        public async Task<int> nombreActivites()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from Activite ";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }
        // nombre d'Adherents
        public async Task<int> nombreAdherents()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from Adherent ";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }
        // nombre de Seances
        public async Task<int> nombreSeances()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from Seance";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }
        // nombre d'Appreciations
        public async Task<int> nombreAppreciations()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from Appreciation";
            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            if (res is not null) { return Convert.ToInt32(res); } else { return 0; }
        }
        //=========================================================================================
        //=========================================Ajouter=========================================
        //=========================================================================================
        //ajoute un TypeActivite dans la liste
        public async Task ajouterTypeActivite(string Nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into TypeActivite(nom) values(@nom)";
            commande.Parameters.AddWithValue("@nom", Nom);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                TypeActivite typeActivite = new TypeActivite { Nom = Nom };
                listeTypeActivites.Add(typeActivite);
            }
        }
        //ajoute une Activite dans la liste
        public async Task ajouterActivite(string Nom, string Details, TypeActivite Type, string Image, decimal Cout_organisation_client, decimal Prix_vente_participation, int Capacite_par_defaut, string Lieu_par_defaut)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into Activite(id_ac, nom, details, type, cout_organisation_client, prix_vente_participation, capacite_par_defaut, lieu_par_defaut) values(null, @nom, @details, @type, @cout_organisation_client, @prix_vente_participation, @capacite_par_defaut, @lieu_par_defaut)";
            commande.Parameters.AddWithValue("@nom", Nom);
            commande.Parameters.AddWithValue("@details", Details);
            commande.Parameters.AddWithValue("@type", Type.Nom);
            commande.Parameters.AddWithValue("@image", Image);
            commande.Parameters.AddWithValue("@cout_organisation_client", Cout_organisation_client);
            commande.Parameters.AddWithValue("@prix_vente_participation", Prix_vente_participation);
            commande.Parameters.AddWithValue("@capacite_par_defaut", Capacite_par_defaut);
            commande.Parameters.AddWithValue("@lieu_par_defaut", Lieu_par_defaut);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                int Id_ac = Convert.ToInt32(commande.LastInsertedId);
                Activite activite = new Activite { Id_ac = Id_ac, Nom = Nom, Details = Details, Type = Type, Image = Image, Cout_organisation_client = Cout_organisation_client, Prix_vente_participation = Prix_vente_participation, Capacite_par_defaut = Capacite_par_defaut, Lieu_par_defaut = Lieu_par_defaut };
                listeActivites.Add(activite);
            }
        }
        //ajoute un Adherent dans la liste
        public async Task ajouterAdherent(string Numero_id, string Nom, string Prenom, string Adresse, DateTime DateNaissance, bool Admin)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into Adherent(id_ad, numero_id, nom, prenom, adresse, dateNaissance, admin) values(null, @numero_id, @nom, @prenom, @adresse, @dateNaissance, @admin)";
            commande.Parameters.AddWithValue("@numero_id", Numero_id);
            commande.Parameters.AddWithValue("@nom", Nom);
            commande.Parameters.AddWithValue("@prenom", Prenom);
            commande.Parameters.AddWithValue("@adresse", Adresse);
            commande.Parameters.AddWithValue("@dateNaissance", DateNaissance);
            commande.Parameters.AddWithValue("@admin", Admin);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                int Id_ad = Convert.ToInt32(commande.LastInsertedId);
                Adherent adherent = new Adherent { Id_ad = Id_ad, Numero_id = Numero_id, Nom = Nom, Prenom = Prenom, Adresse = Adresse, DateNaissance = DateNaissance };
                listeAdherents.Add(adherent);
            }
        }
        //ajoute une Seance dans la liste
        public async Task ajouterSeance(int  Id_activite, string Lieu, DateTime Datetime_start, DateTime Datetime_end, int Capacite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into Seance(id_se, id_activite, lieu, datetime_start, datetime_end, capacite) values(null, @id_activite, @lieu, @datetime_start, @datetime_end, @capacite)";
            commande.Parameters.AddWithValue("@id_activite", Id_activite);
            commande.Parameters.AddWithValue("@lieu", Lieu);
            commande.Parameters.AddWithValue("@datetime_start", Datetime_start);
            commande.Parameters.AddWithValue("@datetime_end", Datetime_end);
            commande.Parameters.AddWithValue("@capacite", Capacite);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                int Id_se = Convert.ToInt32(commande.LastInsertedId);
                Seance seance = new Seance { Id_se = Id_se, Id_activite = Id_activite, Lieu = Lieu, Datetime_start = Datetime_start, Datetime_end = Datetime_end, Capacite = Capacite };
                listeSeances.Add(seance);
            }
        }
        //ajoute une Participation dans la liste
        public async Task ajouterParticipation(int Id_seance, int Id_adherent, Int16 Appreciation, string Commentaire)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into Participation(id_pa, id_seance, id_adherent, appreciation, commentaire) values(null, @id_seance, @id_adherent, @appreciation, @commentaire)";
            commande.Parameters.AddWithValue("@id_seance", Id_seance);
            commande.Parameters.AddWithValue("@id_adherent", Id_adherent);
            commande.Parameters.AddWithValue("@appreciation", Appreciation);
            commande.Parameters.AddWithValue("@commentaire", Commentaire);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                int Id_pa = Convert.ToInt32(commande.LastInsertedId);
                Participation participation = new Participation { Id_pa = Id_pa, Id_seance = Id_seance, Id_adherent = Id_adherent, Appreciation = Appreciation, Commentaire = Commentaire, };
                listeParticipations.Add(participation);
            }
        }
        //=========================================================================================
        //=========================================Modifier========================================
        //=========================================================================================
        //modifie un TypeActivite dans la liste
        public async Task modifierTypeActivites(string ancienNom, string newNom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update TypeActivite set nom = @newNom where nom = @ancienNom";
            commande.Parameters.AddWithValue("@newNom", newNom);
            commande.Parameters.AddWithValue("@ancienNom", ancienNom);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                TypeActivite typeActivite = listeTypeActivites.FirstOrDefault(t => t.Nom == ancienNom);
                if (typeActivite != null)
                {
                    int index = listeTypeActivites.IndexOf(typeActivite);
                    listeTypeActivites[index] = new TypeActivite { Nom = newNom };
                }
            }
        }
        //modifie un Activite dans la liste
        public async Task modifierActivite(Activite newActivite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update Activite set nom = @nom, details = @details, type = @type, cout_organisation_client = @cout_organisation_client, prix_vente_participation = @prix_vente_participation, capacite_par_defaut = @capacite_par_defaut, lieu_par_defaut = @lieu_par_defaut where id_ac = @id_ac";
            commande.Parameters.AddWithValue("@id_ac", newActivite.Id_ac);
            commande.Parameters.AddWithValue("@nom", newActivite.Nom);
            commande.Parameters.AddWithValue("@details", newActivite.Details);
            commande.Parameters.AddWithValue("@type", newActivite.Type.Nom);
            commande.Parameters.AddWithValue("@image", newActivite.Image);
            commande.Parameters.AddWithValue("@cout_organisation_client", newActivite.Cout_organisation_client);
            commande.Parameters.AddWithValue("@prix_vente_participation", newActivite.Prix_vente_participation);
            commande.Parameters.AddWithValue("@capacite_par_defaut", newActivite.Capacite_par_defaut);
            commande.Parameters.AddWithValue("@lieu_par_defaut", newActivite.Lieu_par_defaut);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Activite changeActivite = listeActivites.FirstOrDefault(e => e.Id_ac == newActivite.Id_ac);
                if (changeActivite != null)
                {
                    int index = listeActivites.IndexOf(changeActivite);
                    listeActivites[index] = new Activite { Id_ac = newActivite.Id_ac, Nom = newActivite.Nom, Details = newActivite.Details, Type = newActivite.Type, Image = newActivite.Image, Cout_organisation_client = newActivite.Cout_organisation_client, Prix_vente_participation = newActivite.Prix_vente_participation, Capacite_par_defaut = newActivite.Capacite_par_defaut, Lieu_par_defaut = newActivite.Lieu_par_defaut };
                }
            }
        }
        //modifie un Adherent dans la liste
        public async Task modifierAdherent(Adherent newAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update Adherent set nom = @nom, prenom = @prenom, adresse = @adresse, dateNaissance = @dateNaissance, numero_id = @numero_id where id_ad = @id_ad";
            commande.Parameters.AddWithValue("@id_ad", newAdherent.Id_ad);
            commande.Parameters.AddWithValue("@nom", newAdherent.Nom);
            commande.Parameters.AddWithValue("@prenom", newAdherent.Prenom);
            commande.Parameters.AddWithValue("@adresse", newAdherent.Adresse);
            commande.Parameters.AddWithValue("@dateNaissance", newAdherent.DateNaissance);
            commande.Parameters.AddWithValue("@numero_id", newAdherent.Numero_id);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Adherent changeAdherent = listeAdherents.FirstOrDefault(e => e.Id_ad == newAdherent.Id_ad);
                if (changeAdherent != null)
                {
                    int index = listeAdherents.IndexOf(changeAdherent);
                    listeAdherents[index] = new Adherent { Id_ad = newAdherent.Id_ad, Nom = newAdherent.Nom, Prenom = newAdherent.Prenom, Adresse = newAdherent.Adresse, DateNaissance = newAdherent.DateNaissance, Numero_id = newAdherent.Numero_id, Admin = newAdherent.Admin };
                }
            }
        }
        //modifie un Adherent non admin dans la liste pour le rendre admin
        public async Task modifierAdherentAdmin(Adherent newAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update Adherent set admin = @admin where id_ad = @id_ad";
            commande.Parameters.AddWithValue("@id_ad", newAdherent.Id_ad);
            commande.Parameters.AddWithValue("@admin", newAdherent.Admin);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Adherent changeAdherent = listeAdherents.FirstOrDefault(e => e.Id_ad == newAdherent.Id_ad);
                if (changeAdherent != null)
                {
                    int index = listeAdherents.IndexOf(changeAdherent);
                    listeAdherents[index] = new Adherent { Id_ad = newAdherent.Id_ad, Nom = newAdherent.Nom, Prenom = newAdherent.Prenom, Adresse = newAdherent.Adresse, DateNaissance = newAdherent.DateNaissance, Numero_id = newAdherent.Numero_id, Admin = newAdherent.Admin };
                }
            }
        }
        //modifie un Seance dans la liste
        public async Task modifierSeance(Seance newseance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update Seance set id_activite = @id_activite, lieu = @lieu, datetime_start = @datetime_start, datetime_end = @datetime_end, capacite = @capacite where id_se = @id_se";
            commande.Parameters.AddWithValue("@id_se", newseance.Id_se);
            commande.Parameters.AddWithValue("@id_activite", newseance.Id_activite);
            commande.Parameters.AddWithValue("@lieu", newseance.Lieu);
            commande.Parameters.AddWithValue("@datetime_start", newseance.Datetime_start);
            commande.Parameters.AddWithValue("@datetime_end", newseance.Datetime_end);
            commande.Parameters.AddWithValue("@capacite", newseance.Capacite);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Seance changeSeance = listeSeances.FirstOrDefault(s => s.Id_se == newseance.Id_se);
                if (changeSeance != null)
                {
                    int index = listeSeances.IndexOf(changeSeance);
                    listeSeances[index] = new Seance { Id_se = newseance.Id_se, Id_activite = newseance.Id_activite, Lieu = newseance.Lieu, Datetime_start = newseance.Datetime_start, Datetime_end = newseance.Datetime_end, Capacite = newseance.Capacite };
                }
            }
        }
        //modifie un Participation dans la liste
        public async Task modifierParticipation(Participation newParticipation)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update participation set id_seance = @id_seance, id_adherent = @id_adherent, appreciation = @appreciation, commentaire = @commentaire where id_pa = @id_pa";
            commande.Parameters.AddWithValue("@id_pa", newParticipation.Id_pa);
            commande.Parameters.AddWithValue("@id_seance", newParticipation.Id_seance);
            commande.Parameters.AddWithValue("@id_adherent", newParticipation.Id_adherent);
            commande.Parameters.AddWithValue("@appreciation", newParticipation.Appreciation);
            commande.Parameters.AddWithValue("@commentaire", newParticipation.Commentaire);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Participation changeParticipation = listeParticipations.FirstOrDefault(p => p.Id_pa == newParticipation.Id_pa);
                if (changeParticipation != null)
                {
                    int index = listeParticipations.IndexOf(changeParticipation);
                    listeParticipations[index] = new Participation { Id_pa = newParticipation.Id_pa, Id_seance = newParticipation.Id_seance, Id_adherent = newParticipation.Id_adherent, Appreciation = newParticipation.Appreciation, Commentaire = newParticipation.Commentaire };
                }
            }
        }
        //=========================================================================================
        //========================================Supprimer========================================
        //=========================================================================================
        //supprime un TypeActivite en fonction de son nom
        public async Task supprimerTypeActivite(string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from TypeActivite where nom = @nom";
            commande.Parameters.AddWithValue("@nom", nom);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                TypeActivite typeActivite = listeTypeActivites.FirstOrDefault(t => t.Nom == nom);
                if (typeActivite != null)
                {
                    listeTypeActivites.Remove(typeActivite);
                }
            }
        }
        //supprime un Activite en fonction de son id
        public async Task supprimerActivite(int id_ac)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from Activite where id_ac = @id_ac";
            commande.Parameters.AddWithValue("@id_ac", id_ac);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Activite activite = listeActivites.FirstOrDefault(a => a.Id_ac == id_ac);
                if (activite != null) { listeActivites.Remove(activite); }
            }
        }
        //supprime un Adherents en fonction de son id
        public async Task supprimerAdherent(int id_ad)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from Adherent where id_ad = @id_ad";
            commande.Parameters.AddWithValue("@id_ad", id_ad);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Adherent adherent = listeAdherents.FirstOrDefault(a => a.Id_ad == id_ad);
                if (adherent != null) { listeAdherents.Remove(adherent); }
            }
        }
        //supprime une Seances en fonction de son id
        public async Task supprimerSeances(int id_se)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from Seance where id_se = @id_se";
            commande.Parameters.AddWithValue("@id_se", id_se);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Seance seance = listeSeances.FirstOrDefault(s => s.Id_se == id_se);
                if (seance != null) { listeSeances.Remove(seance); }
            }
        }
        //supprime une Participation en fonction de son id
        public async Task supprimerParticipation(int id_pa)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from Participation where id_pa = @id_pa";
            commande.Parameters.AddWithValue("@id_pa", id_pa);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Participation participation = listeParticipations.FirstOrDefault(p => p.Id_pa == id_pa);
                if (participation != null) { listeParticipations.Remove(participation); }
            }
        }

        //=========================================================================================
        //==================================bar de recherche=======================================
        //=========================================================================================
        //search bar pour les TypeActivites par nom
        public async Task rechercheTypeActivitesParNom(string recherche)
        {
            List<TypeActivite> tempListe = new List<TypeActivite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM TypeActivite WHERE nom LIKE @recherche";
            commande.Parameters.AddWithValue("@recherche", $"%{recherche}%");
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                TypeActivite typeActivite = new TypeActivite { Nom = r.GetString("nom") };
                tempListe.Add(typeActivite);
            }
            listeTypeActivites.Clear();
            foreach (TypeActivite typeActivite in tempListe)
            {
                listeTypeActivites.Add(typeActivite);
            }
        }
        //search bar pour les Activites par nom
        public async Task rechercheActivitesParNom(string recherche)
        {
            List<Activite> tempListe = new List<Activite>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Activite WHERE nom LIKE @recherche";
            commande.Parameters.AddWithValue("@recherche", $"%{recherche}%");
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Activite activite = new Activite { Id_ac = r.GetInt32("id_ac"), Nom = r.GetString("nom"), Details = r.GetString("details"), Type = new TypeActivite{ Nom = r.GetString("type") }, Cout_organisation_client = r.GetDecimal("cout_organisation_client"), Prix_vente_participation = r.GetDecimal("prix_vente_participation"), Capacite_par_defaut = r.GetInt32("capacite_par_defaut"), Lieu_par_defaut = r.GetString("lieu_par_defaut") };
                tempListe.Add(activite);
            }
            listeActivites.Clear();
            foreach (Activite activite in tempListe)
            {
                listeActivites.Add(activite);
            }
        }
        //search bar pour les Adherents par numero_id
        public async Task rechercheAdherentsParNumero_id(string recherche)
        {
            List<Adherent> tempListe = new List<Adherent>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM adherent WHERE numero_id LIKE @recherche";
            commande.Parameters.AddWithValue("@recherche", $"%{recherche}%");
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Adherent adherent = new Adherent { Id_ad = r.GetInt32("id_ad"), Nom = r.GetString("nom"), Prenom = r.GetString("prenom"), Adresse = r.GetString("adresse"), DateNaissance = r.GetDateTime("dateNaissance"), Numero_id = r.GetString("numero_id") };
                tempListe.Add(adherent);
            }
            listeAdherents.Clear();
            foreach (Adherent adherent in tempListe)
            {
                listeAdherents.Add(adherent);
            }
        }
        //search bar pour les Seances par temps
        public async Task rechercheSeancesParTemps(DateTime recherche)
        {
            List<Seance> tempListe = new List<Seance>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Seance WHERE @recherche BETWEEN datetime_start AND datetime_end";
            commande.Parameters.AddWithValue("@recherche", recherche);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Seance seance = new Seance { Id_se = r.GetInt32("id_se"), Id_activite = r.GetInt32("id_activite"), Lieu = r.GetString("lieu"), Datetime_start = r.GetDateTime("datetime_start"), Datetime_end = r.GetDateTime("datetime_end"), Capacite = r.GetInt32("capacite") };
                tempListe.Add(seance);
            }
            listeSeances.Clear();
            foreach (Seance seance in tempListe)
            {
                listeSeances.Add(seance);
            }
        }
        //search bar pour les Seances par lieux
        public async Task rechercheSeancesParLieu(string recherche)
        {
            List<Seance> tempListe = new List<Seance>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Seance WHERE lieu like @recherche";
            commande.Parameters.AddWithValue("@recherche", $"%{recherche}%");
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Seance seance = new Seance { Id_se = r.GetInt32("id_se"), Id_activite = r.GetInt32("id_activite"), Lieu = r.GetString("lieu"), Datetime_start = r.GetDateTime("datetime_start"), Datetime_end = r.GetDateTime("datetime_end"), Capacite = r.GetInt32("capacite") };
                tempListe.Add(seance);
            }
            listeSeances.Clear();
            foreach (Seance seance in tempListe)
            {
                listeSeances.Add(seance);
            }
        }
        //search bar pour les Participations par appreciation(1 à 5)
        public async Task rechercheParticipationsParAppreciation(string recherche)
        {
            List<Participation> tempListe = new List<Participation>();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Participation WHERE appreciation = @appreciation";
            commande.Parameters.AddWithValue("@appreciation", recherche);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Participation participation = new Participation { Id_pa = r.GetInt32("id_pa"), Id_seance = r.GetInt32("id_seance"), Id_adherent = r.GetInt32("id_adherent"), Appreciation = r.GetInt16("appreciation"), Commentaire = r.GetString("commentaire") };
                tempListe.Add(participation);
            }
            listeParticipations.Clear();
            foreach (Participation participation in tempListe)
            {
                listeParticipations.Add(participation);
            }
        }
    }
}
