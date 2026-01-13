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
    public class ProdajaServis : IProdajaServis
        {
        private readonly IParfemRepozitorijum _parfemRepo;
       

        public ProdajaServis(IParfemRepozitorijum repo)
        {
            _parfemRepo = repo;
        }
        public List<Parfem> GetKatalog()
        {
            return _parfemRepo.SviParfemi();
        }

        public bool ProdajParfem(Guid parfemId, int kolicina)
        {
            var parfem = _parfemRepo.NadjiPoId(parfemId);

            if (parfem == null)
                return false;

            if (parfem.KolicinaNaStanju < kolicina)
                return false;

            parfem.KolicinaNaStanju -= kolicina;
            return true;
        }

    }
}
