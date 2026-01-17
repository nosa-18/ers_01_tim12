using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.AutenftikacioniServisi;

namespace Tests.Services.AutenftikacioniServisi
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

        // ===================== PRIJAVA =====================

        [Test]
        [TestCase("ana", "123")]
        [TestCase("marko", "pass")]
        public void Prijava_IspravniPodaci_VracaTrueIKorisnika(string korisnickoIme, string lozinka)
        {
            // Arrange
            var korisnik = new Korisnik(korisnickoIme, lozinka, "Test User", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme))
                .Returns(korisnik);

            // Act
            var (uspesno, prijavljen) = _servis.Prijava(korisnickoIme, lozinka);

            // Assert
            Assert.That(uspesno, Is.True);
            Assert.That(prijavljen, Is.Not.Null);
            Assert.That(prijavljen.KorisnickoIme, Is.EqualTo(korisnickoIme));

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.INFO,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        [Test]
        [TestCase("ana", "pogresna")]
        [TestCase("marko", "123")]
        public void Prijava_PogresnaLozinka_VracaFalseIPraznogKorisnika(string korisnickoIme, string pogresnaLozinka)
        {
            // Arrange
            var korisnik = new Korisnik(korisnickoIme, "ispravna", "Test", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme))
                .Returns(korisnik);

            // Act
            var (uspesno, rezultat) = _servis.Prijava(korisnickoIme, pogresnaLozinka);

            // Assert
            Assert.That(uspesno, Is.False);
            Assert.That(rezultat.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.WARNING,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        [Test]
        [TestCase("neko", "123")]
        [TestCase("test", "pass")]
        public void Prijava_NepostojeciKorisnik_VracaFalseIPraznogKorisnika(string korisnickoIme, string lozinka)
        {
            // Arrange
            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme))
                .Returns(new Korisnik());

            // Act
            var (uspesno, korisnik) = _servis.Prijava(korisnickoIme, lozinka);

            // Assert
            Assert.That(uspesno, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.WARNING,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        [Test]
        public void Prijava_PrazniPodaci_VracaFalseIPraznogKorisnika()
        {
            // Arrange
            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(""))
                .Returns(new Korisnik());

            // Act
            var (uspesno, korisnik) = _servis.Prijava("", "");

            // Assert
            Assert.That(uspesno, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.WARNING,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _korisniciRepo = null;
            _logger = null;
            _servis = null;
        }
    }
}
