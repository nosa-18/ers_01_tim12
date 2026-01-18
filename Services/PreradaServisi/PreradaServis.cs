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

        private const double GRANICA_JACINE = 4.00;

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

                if (biljka.JacinaAromaticnihUlja > GRANICA_JACINE)
                {
                    double odstupanje = biljka.JacinaAromaticnihUlja - GRANICA_JACINE; 
                    double procenatOdstupanja = odstupanje * 100.0;                    

                    
                    double faktor = procenatOdstupanja / 100.0;                        
                    if (faktor < 0) faktor = 0;
                    if (faktor > 1) faktor = 1;

                    _logger.EvidentirajDogadjaj(
                        TipEvidencije.WARNING,
                        $"Prekoračena jačina ulja ({biljka.JacinaAromaticnihUlja:F2} > {GRANICA_JACINE:F2}). " +
                        $"Pokrećem balansiranje (odstupanje ~ {procenatOdstupanja:F0}%)."
                    );

                    
                    var novaBiljka = _proizvodnjaServis.ZasadiNovuBiljku(
                        biljka.OpstiNaziv,
                        biljka.LatinskiNaziv,
                        biljka.ZemljaPorekla,
                        true
                    );

                    
                    if (!string.IsNullOrWhiteSpace(novaBiljka.OpstiNaziv))
                    {
                        
                        double procenatPromene = (faktor - 1.0) * 100.0;

                        _proizvodnjaServis.PromijeniJacinuAromaticnihUlja(novaBiljka.Id, procenatPromene);

                        _logger.EvidentirajDogadjaj(
                            TipEvidencije.INFO,
                            $"Balansiranje: zasađena nova biljka ({novaBiljka.Id}) i promenjena jačina za {procenatPromene:F2}%."
                        );
                    }
                    else
                    {
                        _logger.EvidentirajDogadjaj(
                            TipEvidencije.ERROR,
                            "Balansiranje nije uspelo jer sadnja nove biljke nije uspela."
                        );
                    }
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
