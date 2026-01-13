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
    public class ParfemRepozitorijum : IParfemRepozitorijum
    {
        IBazaPodataka bazaPodataka;

        public ParfemRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Parfem DodajParfem(Parfem parfem)
        {

            parfem.SerijskiBroj = $"PP-2025-{parfem.Id}";

            bazaPodataka.Tabele.Parfemi.Add(parfem);

            bazaPodataka.SacuvajPromene();

            return parfem;
        }

        public List<Parfem> SviParfemi()
        {
            return bazaPodataka.Tabele.Parfemi;
        }
        public Parfem NadjiPoId(Guid id)
        {
            return bazaPodataka.Tabele.Parfemi.FirstOrDefault(p =>p.Id == id);
        }
    }
}
