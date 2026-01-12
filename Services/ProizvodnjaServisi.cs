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
    public class ProizvodnjaServisi : IProizvodnjaServisi
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly ILoggerServis _logger;
        private readonly Random _random = new Random();


        public ProizvodnjaServisi(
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
            double jacina = automatskaSadnja
            ? Math.Round(_random.NextDouble() * 4 + 1, 2)
            : 3.0; // ili neka default vrijednost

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
            _logger.Log(TipEvidencije.INFO, $"Zasađena nova biljka: {biljka.OpstiNaziv}");

            return biljka;
        }

        public List<Biljka> GetSveBiljke()
        {
            return _biljkaRepo.GetAll();
        }

        public bool PromijeniJacinuAromaticnihUlja(Guid biljkaId, double procenat)
        {
            var biljka = _biljkaRepo.GetById(biljkaId);

            if (biljka == null)
                throw new Exception("Biljka ne postoji.");

            double promjena = biljka.JacinaAromaticnihUlja * (procenat / 100.0);
            double novaJacina = biljka.JacinaAromaticnihUlja + promjena;

            // ograničenja
            if (novaJacina < 1.0)
                novaJacina = 1.0;

            if (novaJacina > 5.0)
                novaJacina = 5.0;

            biljka.JacinaAromaticnihUlja = Math.Round(novaJacina, 2);

            _biljkaRepo.Update(biljka);

            _logger.Log(
                TipEvidencije.INFO, $"Promijenjena jačina ulja biljke {biljka.OpstiNaziv} za {procenat}%"
            );

            return true;
        }

        public bool UberiBiljku(Guid biljkaId)
        {
            var biljka = _biljkaRepo.GetById(biljkaId);
            if (biljka == null)
                return false;

            if (biljka.Stanje != StanjeBiljke.Posadjena)
                return false;

            biljka.Stanje = StanjeBiljke.Ubrana;

            _biljkaRepo.Update(biljka);

            _logger.Log(
                TipEvidencije.INFO,
                $"Biljka '{biljka.OpstiNaziv}' je ubrana."
            );

            return true;

        }

        public Parfem PreradiBiljkuUParfem(Guid biljkaId, string nazivParfema, double jacinaMirisa)
        {
            throw new NotImplementedException();
        }
    }
}

