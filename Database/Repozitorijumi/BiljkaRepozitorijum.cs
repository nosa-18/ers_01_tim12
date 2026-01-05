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
        IBazaPodataka bazaPodataka;

        public BiljkaRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Biljka DodajBiljku(Biljka biljka)
        {
            return new Biljka();
        }

        public List<Biljka> GetAll()
        {
            return new List<Biljka>();
        }

    }
}
