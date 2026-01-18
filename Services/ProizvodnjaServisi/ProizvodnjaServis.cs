using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProizvodnjaServisi
{
    public class ProizvodnjaServis : IProizvodnjaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly ILoggerServis _logger;
        private readonly Random _random = new Random();

        public ProizvodnjaServis(
            IBiljkaRepozitorijum biljkaRepository,
            ILoggerServis logger)
        {
            _biljkaRepo = biljkaRepository;
            _logger = logger;
        }

        public Biljka ZasadiNovuBiljku(
            string naziv,
            string latinskiNaziv,
            string zemljaPorekla,
            bool automatskaSadnja)
        {
            try
            {
                double jacina = automatskaSadnja
                    ? Math.Round(_random.NextDouble() * 4 + 1, 2)
                    : 3.0;

                var biljka = new Biljka
                {
                    Id = Guid.NewGuid(),
                    OpstiNaziv = naziv,
                    LatinskiNaziv = latinskiNaziv,
                    ZemljaPorekla = zemljaPorekla,
                    JacinaAromaticnihUlja = jacina,
                    Stanje = StanjeBiljke.Posadjena
                };

                _biljkaRepo.DodajBiljku(biljka);
                _biljkaRepo.Sacuvaj();
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Zasađena nova biljka: {biljka.OpstiNaziv}"
                );

                return biljka;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Neuspešno sađenje nove biljke."
                );
                return new Biljka();
            }
        }

        public List<Biljka> GetSveBiljke()
        {
            return _biljkaRepo.GetAll();
        }

        public bool PromijeniJacinuAromaticnihUlja(Guid biljkaId, double procenat)
        {
            try
            {
                var biljka = _biljkaRepo.GetById(biljkaId);

                if (biljka == null)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        "Neuspešna promena jačine – biljka ne postoji."
                    );
                    return false;
                }

                double promjena = biljka.JacinaAromaticnihUlja * (procenat / 100.0);
                double novaJacina = biljka.JacinaAromaticnihUlja + promjena;

                if (novaJacina < 1.0)
                    novaJacina = 1.0;

                if (novaJacina > 5.0)
                    novaJacina = 5.0;

                biljka.JacinaAromaticnihUlja = Math.Round(novaJacina, 2);

                _biljkaRepo.Update(biljka);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Promijenjena jačina ulja biljke {biljka.OpstiNaziv} za {procenat}%"
                );

                return true;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom promjene jačine aromatičnih ulja."
                );
                return false;
            }
        }

        public bool UberiBiljku(Guid biljkaId)
        {
            try
            {
                var biljka = _biljkaRepo.GetById(biljkaId);

                if (biljka == null)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        "Neuspešno branje – biljka ne postoji."
                    );
                    return false;
                }

                if (biljka.Stanje != StanjeBiljke.Posadjena)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.WARNING,
                        "Neuspešno branje – biljka nije u stanju POSAĐENA."
                    );
                    return false;
                }

                biljka.Stanje = StanjeBiljke.Ubrana;
                _biljkaRepo.Update(biljka);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Biljka '{biljka.OpstiNaziv}' je ubrana."
                );

                return true;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom branja biljke."
                );
                return false;
            }
        }
    }
}
