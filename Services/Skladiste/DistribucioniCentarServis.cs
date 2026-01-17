using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Services.LoggerServisi;

namespace Services.Skladiste
{
    public class DistribucioniCentarServis : ISkladisteServis
    {
        private readonly List<Ambalaza> _ambalaze = new();
        private readonly ILoggerServis _logger;

        public DistribucioniCentarServis()
        {
            _logger = new LoggerServis();
        }
        public DistribucioniCentarServis(ILoggerServis logger)
        {
            _logger = logger;
        }

        public void PrimiAmbalazu(Ambalaza ambalaza)
        {
            try
            {
                ambalaza.Status = StatusAmbalaza.Poslata;
                _ambalaze.Add(ambalaza);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Ambalaža {ambalaza.Id} primljena u distributivni centar."
                );
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom prijema ambalaže u distributivni centar."
                );
            }
        }

        public List<Ambalaza> PosaljiAmbalaze(int kolicina)
        {
            try
            {
                if (kolicina <= 0)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.WARNING,
                        "Pokušaj slanja ambalaža sa nevalidnom količinom."
                    );
                    return new List<Ambalaza>();
                }

                var zaSlanje = _ambalaze
                    .Take(Math.Min(3, kolicina))
                    .ToList();

                _ambalaze.RemoveAll(a => zaSlanje.Contains(a));

                Thread.Sleep(500); // simulacija rada

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Poslato {zaSlanje.Count} ambalaža iz distributivnog centra."
                );

                return zaSlanje;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom slanja ambalaža iz distributivnog centra."
                );
                return new List<Ambalaza>();
            }
        }
    }
}
