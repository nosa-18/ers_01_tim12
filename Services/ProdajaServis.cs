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


        public ProdajaServis(IParfemRepozitorijum parfemRepo,IFiskalniRacuniRepozitorijum fiskalniRacunRepo,ILoggerServis logger)
        {
            _parfemRepo = parfemRepo;
            this.fiskalniRacunRepo = fiskalniRacunRepo;
            _logger = logger;
        }

        public List<Parfem> GetKatalog()
        {
            return _parfemRepo.SviParfemi();
        }

        public bool ProdajParfem(Guid parfemId, int kolicina)
        {
            var parfem = _parfemRepo.SviParfemi().FirstOrDefault(p => p.Id==parfemId);

            if (parfem == null)
            {
                _logger.Log(TipEvidencije.ERROR, $"Neuspešna prodaja - parfem ne postoji: {parfemId}");
                throw new Exception("Parfem ne postoji.");
            }
            if (kolicina <= 0)
            {
                _logger.Log(TipEvidencije.ERROR, $"Neuspešna prodaja - nevalidna količina ({kolicina}) za parfem {parfemId}");
                throw new Exception("Količina mora biti veća od 0.");
            }
            if (parfem.KolicinaNaStanju < kolicina)
            {
                _logger.Log(TipEvidencije.ERROR, $"Neuspešna prodaja - nema dovoljno na stanju. Parfem {parfemId}, traženo {kolicina}, stanje {parfem.KolicinaNaStanju}");
                throw new Exception("Nema dovoljno parfema na stanju.");
            }
            parfem.KolicinaNaStanju -= kolicina;

             _parfemRepo.Sacuvaj();
            _logger.Log(TipEvidencije.INFO, $"Uspešna prodaja - parfem {parfem.Naziv} ({parfem.Id}), količina {kolicina}. Novo stanje: {parfem.KolicinaNaStanju}");
            return true;
        }

        public FiskalniRacun KreirajFiskalniRacun(
            List<StavkaRacuna> stavke,
            TipProdaje tipProdaje,
            NacinPlacanja nacinPlacanja)
        {
            if (stavke == null || !stavke.Any())
                throw new Exception("Račun mora sadržati bar jednu stavku.");

            if (stavke.Any(s => s.Kolicina <= 0))
                throw new Exception("Količina u stavkama mora biti veća od 0.");

            double ukupno = stavke.Sum(s => s.CenaPoKomadu * s.Kolicina);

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

        public IEnumerable<FiskalniRacun> SviFiskalniRacuni()
        {
            _logger.Log(TipEvidencije.INFO, "Menadžer prodaje je pregledao sve fiskalne račune.");
            return fiskalniRacunRepo.Svi();
        }


    }
}
