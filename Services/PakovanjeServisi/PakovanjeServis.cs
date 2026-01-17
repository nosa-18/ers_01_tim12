using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis : IPakovanjeServis
    {
        private readonly IParfemRepozitorijum parfemRepo;
        private readonly IAmbalazaRepozitorijum ambalazaRepo;
        private readonly ILoggerServis logger;
        private readonly ISkladisteServis skladisteServis;

        public PakovanjeServis(
            IParfemRepozitorijum parfemRepo,
            IAmbalazaRepozitorijum ambalazaRepo,
            ILoggerServis logger,
            ISkladisteServis skladisteServis)
        {
            this.parfemRepo = parfemRepo;
            this.ambalazaRepo = ambalazaRepo;
            this.logger = logger;
            this.skladisteServis = skladisteServis;
        }

        public Ambalaza PosaljiAmbalazuUSkladiste()
        {
            var ambalaza = ambalazaRepo
                .SveAmbalaze()
                .FirstOrDefault(a => a.Status == StatusAmbalaza.Spakovana);

            if (ambalaza == null)
            {
                logger.Log(
                    TipEvidencije.WARNING,
                    "Pokušaj slanja ambalaže, ali nema spakovane ambalaže."
                );

                return new Ambalaza();
            }

            skladisteServis.PrimiAmbalazu(ambalaza);
            ambalaza.Status = StatusAmbalaza.Poslata;

            logger.Log(
                TipEvidencije.INFO,
                $"Ambalaža {ambalaza.Id} poslata u skladište."
            );

            return ambalaza;
        }

        public Ambalaza SpakujParfeme(TipParfema tip, int kolicina)
        {
            if (kolicina <= 0)
            {
                logger.Log(
                    TipEvidencije.ERROR,
                    "Neispravna količina za pakovanje parfema."
                );

                return new Ambalaza();
            }

            var sviParfemi = parfemRepo.SviParfemi();
            var sveAmbalaze = ambalazaRepo.SveAmbalaze();

            var vecSpakovani = new HashSet<Guid>(
                sveAmbalaze.SelectMany(a => a.ParfemiIds)
            );

            List<Parfem> dostupni = new();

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
                logger.Log(
                    TipEvidencije.ERROR,
                    $"Nema dovoljno dostupnih parfema tipa {tip}."
                );

                return new Ambalaza();
            }

            var ambalaza = new Ambalaza
            {
                ParfemiIds = dostupni.Select(p => p.Id).ToList(),
                Status = StatusAmbalaza.Spakovana
            };

            ambalaza = ambalazaRepo.DodajAmbalazu(ambalaza);

            logger.Log(
                TipEvidencije.INFO,
                $"Spakovana ambalaža {ambalaza.Id} sa {dostupni.Count} parfema tipa {tip}."
            );

            return ambalaza;
        }
    }
}
