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
    }
}

