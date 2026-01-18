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
    public class AutentifikacioniServisRegistracijaTests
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

        [Test]
        public void Registracija_IspravniPodaci_VracaTrueIKorisnika()
        {
            // Arrange
            var novi = new Korisnik("maja", "123", "Maja Majic", TipKorisnika.Prodavac);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("maja"))
                .Returns(new Korisnik()); // ne postoji

            _korisniciRepo
                .Setup(x => x.DodajKorisnika(novi))
                .Returns(novi);

            // Act
            var (uspeh, korisnik) = _servis.Registracija(novi);

            // Assert
            Assert.That(uspeh, Is.True);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo("maja"));

            _korisniciRepo.Verify(
                x => x.DodajKorisnika(novi),
                Times.Once
            );
        }

        [Test]
        public void Registracija_PostojiKorisnik_VracaFalse()
        {
            // Arrange
            var novi = new Korisnik("admin", "123", "Admin Adminic", TipKorisnika.MenadzerProdaje);

            _korisniciRepo
                .Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("admin"))
                .Returns(novi); // već postoji

            // Act
            var (uspeh, korisnik) = _servis.Registracija(novi);

            // Assert
            Assert.That(uspeh, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);

            _korisniciRepo.Verify(
                x => x.DodajKorisnika(It.IsAny<Korisnik>()),
                Times.Never
            );
        }

        [Test]
        public void Registracija_NevalidniPodaci_VracaFalse()
        {
            // Arrange
            var nevalidan = new Korisnik("", "", "", TipKorisnika.Prodavac);

            // Act
            var (uspeh, korisnik) = _servis.Registracija(nevalidan);

            // Assert
            Assert.That(uspeh, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);
        }

        [Test]
        public void Registracija_NullKorisnik_VracaFalse()
        {
            // Act
            var (uspeh, korisnik) = _servis.Registracija(null);

            // Assert
            Assert.That(uspeh, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.Empty);
        }
    }
}
