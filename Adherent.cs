using Google.Protobuf.Collections;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NomDuProjetBdProg
{
    class Adherent {
        public int Id_ad { get; set; }
        public string Numero_id { get; set; }
        public required string Nom { get; set; } 
        public required string Prenom { get; set; } 
        public required string Adresse { get; set; } 
        public required DateTime DateNaissance { get; set; } 
        public int Age { get {
                int age = DateTime.Now.Year - DateNaissance.Year;
                if (DateTime.Now < DateNaissance.AddYears(age))
                {
                    age--;
                }
                return age;
            }
        }
        public bool Admin { get => Admin; set => Admin = false; }

        public override string ToString()
        {
            return $"ID : {Id_ad}, Numéro d'identité : {Numero_id}, Nom : {Nom}, Prenom : {Prenom}, Adresse : {Adresse}, Date de naissance : {DateNaissance.ToString("F")}, Age : {Age} ";
        }
    }
}
