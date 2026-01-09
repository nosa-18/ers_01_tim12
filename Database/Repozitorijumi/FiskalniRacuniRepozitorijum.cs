using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class FiskalniRacuniRepozitorijum : IFiskalniRacuniRepozitorijum
    {
        private readonly IBazaPodataka baza;

        public FiskalniRacuniRepozitorijum(IBazaPodataka bazaPodataka)
        {
            baza = bazaPodataka;
        }

        public FiskalniRacun Dodaj(FiskalniRacun racun)
        {
            baza.Tabele.FiskalniRacuni.Add(racun);
            baza.SacuvajPromene();
            return racun;
        }

        public IEnumerable<FiskalniRacun> Svi()
        {
            return baza.Tabele.FiskalniRacuni;
        }
    }
}

