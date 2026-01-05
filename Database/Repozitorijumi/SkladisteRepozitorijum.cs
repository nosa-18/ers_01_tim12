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
    public class SkladisteRepozitorijum : ISkladisteRepozitorijum
    {
        IBazaPodataka bazaPodataka;

        public SkladisteRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Skladiste DodajSkladiste(Skladiste skladiste)
        {
            return new Skladiste();
        }

        public List<Skladiste> SvaSkladista()
        {
            return new List<Skladiste>();
        }
    }
}
