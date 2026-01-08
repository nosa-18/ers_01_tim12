using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loger_Bloger
{
    public class PocetniPodaci
    {
        private readonly IKorisniciRepozitorijum _korisniciRepo;
        private readonly ISkladisteRepozitorijum _skladisteRepo;
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly ILoggerServis _logger;

        public PocetniPodaci(
            IKorisniciRepozitorijum korisniciRepo,
            ISkladisteRepozitorijum skladisteRepo,
            IBiljkaRepozitorijum biljkaRepo,
            ILoggerServis logger)
        {
            _korisniciRepo = korisniciRepo;
            _skladisteRepo = skladisteRepo;
            _biljkaRepo = biljkaRepo;
            _logger = logger;
        }

        public void Pokreni()
        {
            UbaciPocetneKorisnike();
            UbaciPocetnaSkladista();
            UbaciPocetneBiljke();
        }

        private void UbaciPocetneKorisnike()
        {
            if (_korisniciRepo.SviKorisnici().Count() == 0)
            {
                _korisniciRepo.DodajKorisnika(
                    new Korisnik("menadzer", "123", "Menadžer Prodaje", TipKorisnika.MenadzerProdaje));

                _korisniciRepo.DodajKorisnika(
                    new Korisnik("prodavac", "123", "Prodavac 1", TipKorisnika.Prodavac));

                _logger.Log(TipEvidencije.INFO, "Inicijalizator: dodati početni korisnici.");
            }
        }

        private void UbaciPocetnaSkladista()
        {
            if (_skladisteRepo.SvaSkladista().Count() == 0)
            {
                _skladisteRepo.DodajSkladiste(
                    new Skladiste(1, "Centralno skladište", "Pariz", 50));

                _skladisteRepo.DodajSkladiste(
                    new Skladiste(2, "Pomoćno skladište", "Lion", 30));

                _logger.Log(TipEvidencije.INFO, "Inicijalizator: dodata početna skladišta.");
            }
        }

        private void UbaciPocetneBiljke()
        {
            if (_biljkaRepo.GetAll().Count() == 0)
            {
                _biljkaRepo.DodajBiljku(
                    new Biljka(1, "Lavanda", 3.5, "Lavandula angustifolia", "Francuska", StanjeBiljke.Posadjena));

                _biljkaRepo.DodajBiljku(
                    new Biljka(2, "Ruža", 4.2, "Rosa damascena", "Bugarska", StanjeBiljke.Posadjena));

                _biljkaRepo.DodajBiljku(
                    new Biljka(3, "Jasmin", 4.8, "Jasminum officinale", "Indija", StanjeBiljke.Posadjena));

                _logger.Log(TipEvidencije.INFO, "Inicijalizator: dodate početne biljke.");
            }
        }
    }
}

