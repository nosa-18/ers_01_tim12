using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Services.LoggerServisi;

namespace Services.Skladiste
{
    public class MagacinServis : ISkladisteServis
    {
        private readonly List<Ambalaza> _ambalaze = new();
        private readonly ILoggerServis _logger;

        public MagacinServis()
        {
            _logger = new LoggerServis();

        }
        public MagacinServis(ILoggerServis logger)
        {
            _logger = logger;
        }

        public void PrimiAmbalazu(Ambalaza ambalaza)
        {
            try
            {
                if (ambalaza == null)
                    return;


                ambalaza.Status = StatusAmbalaza.Poslata;
                _ambalaze.Add(ambalaza);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Ambalaža {ambalaza.Id} primljena u magacin."
                );
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom prijema ambalaže u magacin."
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
                        "Pokušaj slanja ambalaža iz magacina sa nevalidnom količinom."
                    );
                    return new List<Ambalaza>();
                }

                var zaSlanje = _ambalaze
                    .Take(1) // magacin šalje maksimalno 1 ambalažu
                    .ToList();

                _ambalaze.RemoveAll(a => zaSlanje.Contains(a));

                Thread.Sleep(2500); // 2.5 sekunde simulacije

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Poslata {zaSlanje.Count} ambalaža iz magacina."
                );

                return zaSlanje;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom slanja ambalaža iz magacina."
                );
                return new List<Ambalaza>();
            }
        }
    }
}
