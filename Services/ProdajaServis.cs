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
            var parfem = _parfemRepo.SviParfemi().FirstOrDefault(p => p.Id==parfemId);

            if (parfem == null)
                throw new Exception("Parfem ne postoji.");

            if (kolicina <= 0)
                throw new Exception("Količina mora biti veća od 0.");

            if (parfem.KolicinaNaStanju < kolicina)
                throw new Exception("Nema dovoljno parfema na stanju.");

            parfem.KolicinaNaStanju -= kolicina;

             _parfemRepo.Sacuvaj();
            return true;
        }

    }
}
