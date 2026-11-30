using Google.Protobuf.Collections;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NomDuProjetBdProg
{
    class Adherent {
        public int Id_ad { get; set; }
        public string Nom { get; set; } required
        public string Prenom { get; set; } required
        public string Adresse { get; set; } required
        public DateTime DateNaissance { get; set; } required
        public int Age { get; set; }

        public override string ToString()
        {
            return $"ID : {Id_ad}, Nom : {Nom}, Prenom : {Prenom}, Adresse : {Adresse}, Date de naissance : {DateNaissance.ToString("F")}, Age : {Age} ";
        }
    }
}
