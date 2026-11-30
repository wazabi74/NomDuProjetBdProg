using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NomDuProjetBdProg
{
    class Activite
    {
        public int id_ac { get; set; }
        public string nom { get; set; }
        public TypeActivite type { get; set; }
        public deciDECIMALmal(6,2) Cout_organisation_client { get; set; }
        public decimal(6,2) Prix_vente_participation { get; set; }
        public int capacite { get; set; }

    }
}
