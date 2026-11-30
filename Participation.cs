using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NomDuProjetBdProg
{
    class Participation
    {
        public int Id_pa { get; set; }
        public int Id_seance { get; set; }
        public int Id_adherent { get; set; }
        public Int16 Appreciation { get; set; }
        public string Commentaire { get; set; }
        public override string ToString()
        {
            return $"ID : {Id_pa}, ID Seance : {Id_seance}, ID Adherent : {Id_adherent}, Appreciation : {Appreciation}, Commentaire : {Commentaire}";
        }
    }
}
