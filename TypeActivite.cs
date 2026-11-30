using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NomDuProjetBdProg
{
    internal class TypeActivite
    {
        public string Nom { get; set; }
        public override string ToString()
        {
            return $"No : {Nom}";
        }
    }
}
