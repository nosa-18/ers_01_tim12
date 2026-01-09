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

            Parfem.Add(parfem);

            bazaPodataka.SacuvajPromene();

            return parfem;
        }

        List<Parfem> IParfemRepozitorijum.SviParfemi()
        {
            return new List<Parfem>();
        }
    }
}
