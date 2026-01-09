using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Skladiste
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Naziv { get; set; } = string.Empty;
        public string Lokacija { get; set; } = string.Empty;
        public int MaksimalniBrojAmbalaza { get; set; }

        public Skladiste() { }

        public Skladiste(string naziv, string lokacija, int maksimalniBrojAmbalaza)
        {
            Id = Guid.NewGuid();
            Naziv = naziv;
            Lokacija = lokacija;
            MaksimalniBrojAmbalaza = maksimalniBrojAmbalaza;
        }
    }
}
