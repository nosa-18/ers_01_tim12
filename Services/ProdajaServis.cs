using Domain.Enumeracije;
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
        private readonly IFiskalniRacuniRepozitorijum fiskalniRacunRepo;
        private readonly ILoggerServis _logger;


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

        public FiskalniRacun KreirajFiskalniRacun(
            Dictionary<Parfem, int> stavke,
            TipProdaje tipProdaje,
            NacinPlacanja nacinPlacanja)
        {
            double ukupno = 0;

            foreach (var s in stavke)
                ukupno += s.Key.Cena * s.Value;

            var racun = new FiskalniRacun
            {
                DatumKreiranja = DateTime.Now,
                TipProdaje = tipProdaje,
                NacinPlacanja = nacinPlacanja,
                Stavke = stavke,
                UkupanIznos = ukupno
            };

            fiskalniRacunRepo.Dodaj(racun);

            _logger.Log(
                TipEvidencije.INFO,
                $"Kreiran fiskalni račun – iznos: {ukupno}"
            );

            return racun;
        }

    }
}
