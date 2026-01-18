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
        public bool Sacuvaj()
        {
            try
            {
                bazaPodataka.SacuvajPromene();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Parfem? GetByNazivITip(string naziv, TipParfema tip)
        {
            return SviParfemi()
                .FirstOrDefault(p => p.Naziv == naziv && p.Tip == tip);
        }

        public Parfem? GetById(Guid id)
        {
            return SviParfemi().FirstOrDefault(p => p.Id == id);
        }

        public List<Parfem> GetDostupniParfemi()
        {
            return SviParfemi()
                .Where(p => p.KolicinaNaStanju > 0)
                .ToList();
        }




    }
}
