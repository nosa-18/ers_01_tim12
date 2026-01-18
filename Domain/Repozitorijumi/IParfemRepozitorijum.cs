using Domain.Enumeracije;
using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface IParfemRepozitorijum
    {
        public Parfem DodajParfem(Parfem parfem);
        List<Parfem> SviParfemi();
        void Sacuvaj();
        Parfem? GetByNazivITip(string naziv, TipParfema tip);
        Parfem? GetById(Guid id);
        List<Parfem> GetDostupniParfemi();


    }
}
