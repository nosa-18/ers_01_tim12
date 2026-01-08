using Database.BazaPodataka;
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
    public class BiljkaRepozitorijum : IBiljkaRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public BiljkaRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Biljka DodajBiljku(Biljka biljka)
        {

            bazaPodataka.Tabele.Biljke.Add(biljka);
            return biljka;
        }

        public List<Biljka> GetAll()
        {
            return bazaPodataka.Tabele.Biljke;
        }

    }
}
