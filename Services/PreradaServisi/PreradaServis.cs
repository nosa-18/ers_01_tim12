using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PreradaServisi
{
    public class PreradaServis : IPreradaServis
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly ILoggerServis _logger;
        private readonly IProizvodnjaServis _proizvodnjaServis;

        public PreradaServis(
            IBiljkaRepozitorijum biljkaRepo,
            IParfemRepozitorijum parfemRepo,
            ILoggerServis logger,
            IProizvodnjaServis proizvodnjaServis)
        {
            _biljkaRepo = biljkaRepo;
            _parfemRepo = parfemRepo;
            _logger = logger;
            _proizvodnjaServis = proizvodnjaServis;
        }

        public Parfem PreradiBiljkuUParfem(Guid biljkaId, TipParfema tip)
        {
            try
            {
                var biljka = _biljkaRepo.GetById(biljkaId);

                if (biljka == null)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.ERROR,
                        "Neuspešna prerada – biljka ne postoji."
                    );
                    return new Parfem();
                }

                if (biljka.Stanje != StanjeBiljke.Ubrana)
                {
                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.WARNING,
                        "Neuspešna prerada – biljka nije u stanju Ubrana."
                    );
                    return new Parfem();
                }

                string nazivParfema = $"Parfem od {biljka.OpstiNaziv}";

                var parfem = _parfemRepo.GetByNazivITip(nazivParfema, tip);

                if (parfem != null)
                {
                    parfem.KolicinaNaStanju++;
                    if (parfem.Cena <= 0)
                        parfem.Cena = (tip == TipParfema.Parfem) ? 3500 : 2500;
                    _parfemRepo.Sacuvaj();
                }
                else
                {
                    parfem = new Parfem
                    {
                        Id = Guid.NewGuid(),
                        Naziv = nazivParfema,
                        Tip = tip,
                        NetoKolicinaMl = 50,
                        RokTrajanja = DateTime.Now.AddYears(2),
                        KolicinaNaStanju = 1,
                        Cena = (tip == TipParfema.Parfem) ? 3500 : 2500
                    };

                    _parfemRepo.DodajParfem(parfem);
                    _parfemRepo.Sacuvaj();
                }

                biljka.Stanje = StanjeBiljke.Preradjena;
                _biljkaRepo.Update(biljka);

                _logger.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Biljka {biljka.OpstiNaziv} uspešno prerađena u parfem {parfem.Naziv}."
                );

                return parfem;
            }
            catch
            {
                _logger.EvidentirajDogadjaj(
                    TipEvidencije.ERROR,
                    "Došlo je do greške prilikom prerade biljke u parfem."
                );

                return new Parfem();
            }
        }

        public Parfem PreradiBiljkuUParfem(Guid biljkaId, string nazivParfema, double jacinaMirisa)
        {
            _logger.EvidentirajDogadjaj(
                TipEvidencije.WARNING,
                "Metoda PreradiBiljkuUParfem sa nazivom parfema nije implementirana."
            );

            return new Parfem();
        }
    }
}
