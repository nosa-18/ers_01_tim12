using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Domain.Enumeracije;

namespace Services.KatalogParfemaServisi
{
    public class KatalogParfemaServis : IKatalogParfemaServis
    {
        private readonly IParfemRepozitorijum parfemRepozitorijum;
        private readonly ILoggerServis loggerServis;

        /*public KatalogParfemaServis()
        {
            parfemRepozitorijum = null;
            loggerServis = null;
        }*/
        public KatalogParfemaServis(
            IParfemRepozitorijum parfemRepozitorijum,
            ILoggerServis loggerServis)
        {
            this.parfemRepozitorijum = parfemRepozitorijum;
            this.loggerServis = loggerServis;
        }

        public List<Parfem> PrikaziKatalog()
        {
            try
            {
                var dostupni = parfemRepozitorijum
                    .SviParfemi()
                    .Where(p => p.KolicinaNaStanju > 0)
                    .ToList();

                loggerServis.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Prikazan katalog parfema. Broj dostupnih parfema: {dostupni.Count}."
                );

                return dostupni;
            }
            catch
            {
                loggerServis.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Greška prilikom prikaza kataloga parfema."
                );

                return new List<Parfem>();
            }
        }
    }
}
