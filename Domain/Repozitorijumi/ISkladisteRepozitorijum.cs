using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface ISkladisteRepozitorijum
    {
        public Skladiste DodajSkladiste(Skladiste skladiste);
        List<Skladiste> SvaSkladista();
    }
}
