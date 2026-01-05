using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Skladiste
    {
        public int Id { get; set; } = 0;
        public string Naziv { get; set; } = string.Empty;
        public string Lokacija { get; set; } = string.Empty;
        public int MaksimalniBrojAmbalaza { get; set; }

        public Skladiste() { }

        public Skladiste(int id, string naziv, string lokacija, int maksimalniBrojAmbalaza)
        {
            Id = id;
            Naziv = naziv;
            Lokacija = lokacija;
            MaksimalniBrojAmbalaza = maksimalniBrojAmbalaza;
        }
    }
}
