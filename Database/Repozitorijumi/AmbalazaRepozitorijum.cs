using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Repozitorijumi
{
    public class AmbalazaRepozitorijum : IAmbalazaRepozitorijum
    {
        IBazaPodataka bazaPodataka;

        public AmbalazaRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Ambalaza DodajAmbalazu(Ambalaza ambalaza)
        {
            return new Ambalaza();
        }

        public List<Ambalaza> SveAmbalaze()
        {
            return new List<Ambalaza>();
        }

    }
}
