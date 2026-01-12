using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;


namespace Services
{
    public class PakovanjeServis : IPakovanjeServis
    {
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly IAmbalazaRepozitorijum _ambalazaRepo;
        private readonly ILoggerServis _logger;
        private readonly ISkladisteServis _skladisteServis;


        public PakovanjeServis(IParfemRepozitorijum parfemRepo,IAmbalazaRepozitorijum ambalazaRepo,ILoggerServis logger, ISkladisteServis skladisteServis)
        {
            _parfemRepo = parfemRepo;
            _ambalazaRepo = ambalazaRepo;
            _logger = logger;
            _skladisteServis = skladisteServis;
        }

        public Ambalaza PoslajiAmbalazuUSkladiste()
        {
            var ambalaza = _ambalazaRepo
                .SveAmbalaze()
                .FirstOrDefault(a => a.Status == StatusAmbalaza.Spakovana);

            if (ambalaza == null)
            {
                _logger.Log(
                    TipEvidencije.WARNING,
                    "Pokušaj slanja ambalaže, ali nema spakovane ambalaže."
                );

                throw new Exception(
                    "Nema spakovane ambalaže. Potrebno je prvo spakovati parfeme."
                );
            }

            _skladisteServis.PrimiAmbalazu(ambalaza);
            ambalaza.Status = StatusAmbalaza.Poslata;

            _logger.Log(
                TipEvidencije.INFO,
                $"Ambalaža {ambalaza.Id} poslata u skladište."
            );

            return ambalaza;
        }


        public Ambalaza SpakujParfeme(TipParfema tip, int kolicina)
        {
            if (kolicina <= 0)
                throw new Exception("Količina mora biti > 0");

            var sviParfemi = _parfemRepo.SviParfemi();
            var sveAmbalaze = _ambalazaRepo.SveAmbalaze();

            var vecSpakovani = new HashSet<Guid>(
                sveAmbalaze.SelectMany(a => a.ParfemiIds ?? new List<Guid>())
            );

            List<Parfem> dostupni = new List<Parfem>();

            foreach (var parfem in sviParfemi)
            {
                if (parfem.Tip == tip && !vecSpakovani.Contains(parfem.Id))
                {
                    dostupni.Add(parfem);

                    if (dostupni.Count == kolicina)
                        break;
                }
            }

            if (dostupni.Count < kolicina)
            {
                _logger.Log(TipEvidencije.ERROR,
                    $"Nema dovoljno dostupnih parfema tipa {tip}. Traženo={kolicina}, dostupno={dostupni.Count}.");
                throw new Exception("Nema dovoljno dostupnih parfema za pakovanje.");
            }

            var ambalaza = new Ambalaza();
            ambalaza.ParfemiIds = new List<Guid>();
            ambalaza.Status = StatusAmbalaza.Spakovana;

            foreach (var parfem in dostupni)
            {
                ambalaza.ParfemiIds.Add(parfem.Id);
            }

            ambalaza = _ambalazaRepo.DodajAmbalazu(ambalaza);

            _logger.Log(TipEvidencije.INFO,
                $"Spakovana ambalaža {ambalaza.Id} sa {dostupni.Count} parfema tipa {tip}.");

            return ambalaza;


        }
    }
}
