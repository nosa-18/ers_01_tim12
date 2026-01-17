using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis : IProdajaServis
    {
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly IFiskalniRacuniRepozitorijum _fiskalniRacunRepo;
        private readonly ILoggerServis _logger;

        public ProdajaServis(
            IParfemRepozitorijum parfemRepo,
            IFiskalniRacuniRepozitorijum fiskalniRacunRepo,
            ILoggerServis logger)
        {
            _parfemRepo = parfemRepo;
            _fiskalniRacunRepo = fiskalniRacunRepo;
            _logger = logger;
        }

        public List<Parfem> GetKatalog()
        {
            return _parfemRepo.SviParfemi();
        }

        public bool ProdajParfem(Guid parfemId, int kolicina)
        {
            try
            {
                var parfem = _parfemRepo
                    .SviParfemi()
                    .FirstOrDefault(p => p.Id == parfemId);

                if (parfem == null)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        $"Neuspešna prodaja – parfem ne postoji: {parfemId}"
                    );
                    return false;
                }

                if (kolicina <= 0)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        $"Neuspešna prodaja – nevalidna količina ({kolicina}) za parfem {parfemId}"
                    );
                    return false;
                }

                if (parfem.KolicinaNaStanju < kolicina)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        $"Neuspešna prodaja – nema dovoljno na stanju. Traženo {kolicina}, stanje {parfem.KolicinaNaStanju}"
                    );
                    return false;
                }

                parfem.KolicinaNaStanju -= kolicina;
                _parfemRepo.Sacuvaj();

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Uspešna prodaja – parfem {parfem.Naziv}, količina {kolicina}. Novo stanje: {parfem.KolicinaNaStanju}"
                );

                return true;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Došlo je do greške prilikom prodaje parfema."
                );
                return false;
            }
        }

        public FiskalniRacun KreirajFiskalniRacun(
            List<StavkaRacuna> stavke,
            TipProdaje tipProdaje,
            NacinPlacanja nacinPlacanja)
        {
            try
            {
                if (stavke == null || !stavke.Any())
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        "Neuspešno kreiranje računa – nema stavki."
                    );
                    return new FiskalniRacun();
                }

                if (stavke.Any(s => s.Kolicina <= 0))
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        "Neuspešno kreiranje računa – nevalidna količina u stavkama."
                    );
                    return new FiskalniRacun();
                }

                double ukupno = stavke.Sum(s => s.CenaPoKomadu * s.Kolicina);

                var racun = new FiskalniRacun
                {
                    DatumKreiranja = DateTime.Now,
                    TipProdaje = tipProdaje,
                    NacinPlacanja = nacinPlacanja,
                    Stavke = stavke,
                    UkupanIznos = ukupno
                };

                _fiskalniRacunRepo.Dodaj(racun);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Kreiran fiskalni račun – iznos: {ukupno}"
                );

                return racun;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom kreiranja fiskalnog računa."
                );
                return new FiskalniRacun();
            }
        }

        public IEnumerable<FiskalniRacun> SviFiskalniRacuni()
        {
            _logger.EvidentirajDogadjaj(
                TipEvidencije.INFO,
                "Pregled svih fiskalnih računa."
            );

            return _fiskalniRacunRepo.Svi();
        }
    }
}
