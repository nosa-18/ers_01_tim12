using Domain.BazaPodataka;
using Domain.Enumeracije;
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
            bazaPodataka.Tabele.Ambalaze.Add(ambalaza);
            bazaPodataka.SacuvajPromene();
            return ambalaza;
        }

        public List<Ambalaza> SveAmbalaze()
        {
            return bazaPodataka.Tabele.Ambalaze;
        }

        public Ambalaza? GetSpakovanaAmbalaza()
        {
            return bazaPodataka.Tabele.Ambalaze
                .FirstOrDefault(a => a.Status == StatusAmbalaza.Spakovana);
        }

    }
}
