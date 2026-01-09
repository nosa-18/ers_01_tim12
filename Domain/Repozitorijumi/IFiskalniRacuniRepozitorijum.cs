using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IFiskalniRacuniRepozitorijum
    {
        FiskalniRacun Dodaj(FiskalniRacun racun);
        IEnumerable<FiskalniRacun> Svi();
    }
}

