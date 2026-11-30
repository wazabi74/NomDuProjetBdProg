using Google.Protobuf.Collections;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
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
        public TypeActivite Type { get; set; }
        public decimal Cout_organisation_client {
            get => Cout_organisation_client;
            set => Cout_organisation_client = Math.Clamp(value, -9999.99m, 9999.99m);
        }
        public decimal Prix_vente_participation {
            get => Prix_vente_participation;
            set => Prix_vente_participation = Math.Clamp(value, -9999.99m, 9999.99m);
        }
        public int Capacite_par_defaut { get; set; }
        public string Lieu_par_defaut { get; set; }

        public override string ToString()
        {
            return $"ID : {Id_ac}, Nom : {Nom}, Details : {Details}, Type : {Type.Nom}, Cout organisation client : {Cout_organisation_client.ToString("F")}, Prix vente participation : {Prix_vente_participation.ToString("F")}, Capacite par defaut : {Capacite_par_defaut}, Lieu par defaut : {Lieu_par_defaut} ";
        }
    }
}
