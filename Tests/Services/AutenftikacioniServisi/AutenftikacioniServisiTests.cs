using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.AutenftikacioniServisi;

namespace Tests.Services.AutentifikacioniServisi
{
    [TestFixture]
    public class AutentifikacioniServisTests
    {
        private Mock<IKorisniciRepozitorijum> _korisniciRepo;
        private Mock<ILoggerServis> _logger;
        private AutentifikacioniServis _servis;

        [SetUp]
        public void Setup()
        {
            _korisniciRepo = new Mock<IKorisniciRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _servis = new AutentifikacioniServis(
                _korisniciRepo.Object,
                _logger.Object
            );
        }

        // ================= PRIJAVA =================

        [Test]
        public void Prijava_IspravniPodaci_VracaTrueIKorisnika()
        {
            var korisnik = new Korisnik("ana", "123", "Ana Anic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("ana"))
                .Returns(korisnik);

            var (uspesno, prijavljen) = _servis.Prijava("ana", "123");

            Assert.That(uspesno, Is.True);
            Assert.That(prijavljen, Is.Not.Null);
            Assert.That(prijavljen.KorisnickoIme, Is.EqualTo("ana"));

            _logger.Verify(
                x => x.Log(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void Prijava_PogresnaLozinka_VracaFalse()
        {
            var korisnik = new Korisnik("ana", "123", "Ana Anic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("ana"))
                .Returns(korisnik);

            var (uspesno, prijavljen) = _servis.Prijava("ana", "pogresna");

            Assert.That(uspesno, Is.False);
            Assert.That(prijavljen.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(TipEvidencije.ERROR, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void Prijava_NepostojeciKorisnik_VracaFalse()
        {
            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("neko"))
                .Returns((Korisnik?)null);

            var (uspesno, korisnik) = _servis.Prijava("neko", "123");

            Assert.That(uspesno, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(TipEvidencije.ERROR, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void Prijava_PrazniPodaci_VracaFalse()
        {
            var (uspesno, korisnik) = _servis.Prijava("", "");

            Assert.That(uspesno, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(TipEvidencije.WARNING, It.IsAny<string>()),
                Times.Once
            );
        }

        // ================= REGISTRACIJA =================

        [Test]
        public void Registracija_IspravniPodaci_VracaTrue()
        {
            var novi = new Korisnik("marko", "123", "Marko Markovic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("marko"))
                .Returns((Korisnik?)null);

            _korisniciRepo
                .Setup(x => x.DodajKorisnika(novi))
                .Returns(novi);

            var (uspesno, korisnik) = _servis.Registracija(novi);

            Assert.That(uspesno, Is.True);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo("marko"));
        }

        [Test]
        public void Registracija_PostojiKorisnik_VracaFalse()
        {
            var postojeci = new Korisnik("ana", "123", "Ana Anic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("ana"))
                .Returns(postojeci);

            var (uspesno, korisnik) = _servis.Registracija(postojeci);

            Assert.That(uspesno, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);
        }
    }
}
