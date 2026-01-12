using Domain.Servisi;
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
    public class PreradaServisi : IPreradaServisi
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly ILoggerServis _logger;

        public PreradaServisi(IBiljkaRepozitorijum biljkaRepo,IParfemRepozitorijum parfemRepo, ILoggerServis logger)
        {
            _biljkaRepo = biljkaRepo;
            _parfemRepo = parfemRepo;
            _logger = logger;
        }

        public Parfem PreradiBiljkuUParfem(Guid biljkaId, TipParfema tip)
        {
            var biljka = _biljkaRepo.GetById(biljkaId);

            if (biljka == null)
                throw new Exception("Biljka ne postoji.");

            if (biljka.Stanje != StanjeBiljke.Ubrana)
                throw new Exception("Biljka mora biti ubrana da bi se preradila.");

            var parfem = new Parfem
            {
                Id = Guid.NewGuid(),
                Naziv = $"Parfem od {biljka.OpstiNaziv}",
                Tip = tip,
                NetoKolicinaMl = 50,
                BiljkaId = biljka.Id.GetHashCode(),
                RokTrajanja = DateTime.Now.AddYears(2)
            };

            _parfemRepo.DodajParfem(parfem);

            biljka.Stanje = StanjeBiljke.Preradjenja;
            _biljkaRepo.Update(biljka);

            _logger.Log( TipEvidencije.INFO,
                $"Biljka {biljka.OpstiNaziv} prerađena u parfem ({parfem.Naziv})."
            );

            return parfem;
        }

    }
}
