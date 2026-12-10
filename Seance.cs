using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NomDuProjetBdProg
{
    class Seance
    {
        public int Id_se { get; set; }
        public int Id_activite { get; set; }
        public int Id_activity => Id_activite;
        public string Lieu { get; set; }
        public required DateTime Datetime_start { get; set; }
        public required DateTime Datetime_end { get; set; }
        public int Capacite { get; set; }
        public override string ToString()
        {
            return $"ID : {Id_se}, ID Activite : {Id_activite}, Lieu : {Lieu}, Date et heure de début : {Datetime_start.ToString("F")}, Date et heure de fin : {Datetime_end.ToString("F")}, Capacité : {Capacite} ";
        }

    }
}
