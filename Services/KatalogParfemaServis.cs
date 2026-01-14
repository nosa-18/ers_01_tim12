using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class KatalogParfemaServis : IKatalogParfemaServis
    {
        private readonly IParfemRepozitorijum parfemRepozitorijum;

       
        public KatalogParfemaServis(IParfemRepozitorijum parfemRepozitorijum)
        {
            this.parfemRepozitorijum = parfemRepozitorijum;
        }

        public List<Parfem> PrikaziKatalog()
        {
            return parfemRepozitorijum.SviParfemi().Where(p=> p.KolicinaNaStanju>0).ToList();
        }

    }
}
