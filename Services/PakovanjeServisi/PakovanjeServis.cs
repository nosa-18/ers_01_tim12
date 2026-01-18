using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis : IPakovanjeServis
    {
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly IAmbalazaRepozitorijum _ambalazaRepo;
        private readonly ILoggerServis _logger;
        private readonly ISkladisteServis _skladisteServis;

        public PakovanjeServis(
            IParfemRepozitorijum parfemRepo,
            IAmbalazaRepozitorijum ambalazaRepo,
            ILoggerServis logger,
            ISkladisteServis skladisteServis)
        {
            _parfemRepo = parfemRepo;
            _ambalazaRepo = ambalazaRepo;
            _logger = logger;
            _skladisteServis = skladisteServis;
        }

        public Ambalaza SpakujParfeme(TipParfema tip, int kolicina)
        {
            // Nevalidna količina
            if (kolicina <= 0)
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Neispravna količina za pakovanje parfema."
                );

                return new Ambalaza { Id = Guid.Empty };
            }

            var sviParfemi = _parfemRepo.SviParfemi();
            var sveAmbalaze = _ambalazaRepo.SveAmbalaze();

            var vecSpakovaniParfemi = new HashSet<Guid>(
                sveAmbalaze.SelectMany(a => a.ParfemiIds)
            );

            var dostupniParfemi = new List<Parfem>();

            foreach (var parfem in sviParfemi)
            {
                if (parfem.Tip == tip && !vecSpakovaniParfemi.Contains(parfem.Id))
                {
                    dostupniParfemi.Add(parfem);

                    if (dostupniParfemi.Count == kolicina)
                        break;
                }
            }

            // Nema dovoljno parfema
            if (dostupniParfemi.Count < kolicina)
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    $"Nema dovoljno dostupnih parfema tipa {tip}."
                );

                return new Ambalaza { Id = Guid.Empty };
            }

            var ambalaza = new Ambalaza
            {
                ParfemiIds = dostupniParfemi.Select(p => p.Id).ToList(),
                Status = StatusAmbalaza.Spakovana
            };

            ambalaza = _ambalazaRepo.DodajAmbalazu(ambalaza);

            _logger.EvidentirajDogadjaj(
                TipEvidencije.INFO,
                $"Spakovana ambalaža {ambalaza.Id} sa {ambalaza.ParfemiIds.Count} parfema tipa {tip}."
            );

            return ambalaza;
        }

        public Ambalaza PosaljiAmbalazuUSkladiste()
        {
            var ambalaza = _ambalazaRepo.GetSpakovanaAmbalaza();

            if (ambalaza == null)
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.WARNING,
                    "Pokušaj slanja ambalaže, ali nema spakovane ambalaže."
                );

                return new Ambalaza { Id = Guid.Empty };
            }

            _skladisteServis.PrimiAmbalazu(ambalaza);
            ambalaza.Status = StatusAmbalaza.Poslata;

            _logger.EvidentirajDogadjaj(
                TipEvidencije.INFO,
                $"Ambalaža {ambalaza.Id} poslata u skladište."
            );

            return ambalaza;
        }
    }
}
