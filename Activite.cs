using Google.Protobuf.Collections;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NomDuProjetBdProg
{
    class Activite
    {
        public int Id_ac { get; set; }
        public string Nom { get; set; }
        public string Details { get; set; }
        public string Image { get; set; }
        public decimal MoyenneAppreciation { get; set; }
        public int NombreEvaluations { get; set; }
        public TypeActivite Type { get; set; }
        private decimal CoutOrganisationClient;
        private decimal PrixVenteParticipation;
        public decimal Cout_organisation_client
        {
            get => CoutOrganisationClient;
            set => CoutOrganisationClient = Math.Clamp(value, -9999.99m, 9999.99m);
        }

        public decimal Prix_vente_participation
        {
            get => PrixVenteParticipation;
            set => PrixVenteParticipation = Math.Clamp(value, -9999.99m, 9999.99m);
        }
        public int Capacite_par_defaut { get; set; }
        public string Lieu_par_defaut { get; set; }
        public ObservableCollection<Seance> Seances { get; set; } = new ObservableCollection<Seance>();

        public override string ToString()
        {
            return $"ID : {Id_ac}, Nom : {Nom}, Details : {Details}, Type : {Type.Nom}, Cout organisation client : {Cout_organisation_client.ToString("F")}, Prix vente participation : {Prix_vente_participation.ToString("F")}, Capacite par defaut : {Capacite_par_defaut}, Lieu par defaut : {Lieu_par_defaut} ";
        }
    }
}
