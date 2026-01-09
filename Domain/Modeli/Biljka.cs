using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Biljka
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string OpstiNaziv { get; set; } = string.Empty;
        public double JacinaAromaticnihUlja { get; set; } 
        public string LatinskiNaziv { get; set; } = string.Empty;
        public string ZemljaPorekla { get; set; } = string.Empty;
        public StanjeBiljke Stanje { get; set; }

        public Biljka() { }

        public Biljka(string opstiNaziv, double jacinaAromaticnihUlja, string latinskiNaziv, string zemljaPorekla, StanjeBiljke stanje)
        {
            Id = Guid.NewGuid();
            OpstiNaziv = opstiNaziv;
            JacinaAromaticnihUlja = jacinaAromaticnihUlja;
            LatinskiNaziv = latinskiNaziv;
            ZemljaPorekla = zemljaPorekla;
            Stanje = stanje;
        }
    }
}
