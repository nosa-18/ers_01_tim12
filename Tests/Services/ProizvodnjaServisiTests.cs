using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.ProizvodnjaServisi;
using System;
using System.Collections.Generic;

namespace Tests.Services
{
    [TestFixture]
    public class ProizvodnjaServisiTests
    {
        private Mock<IBiljkaRepozitorijum> _biljkaRepo;
        private Mock<ILoggerServis> _logger;
        private ProizvodnjaServis _proizvodnjaServis;

        [SetUp]
        public void Setup()
        {
            _biljkaRepo = new Mock<IBiljkaRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _proizvodnjaServis = new ProizvodnjaServis(
                _biljkaRepo.Object,
                _logger.Object
            );
        }

        #region ZasadiNovuBiljku

        [Test]
        public void ZasadiNovuBiljku_AutomatskaSadnja_KreiraBiljku()
        {
            var biljka = _proizvodnjaServis.ZasadiNovuBiljku(
                "Lavanda",
                "Lavandula",
                "Francuska",
                true
            );

            Assert.That(biljka, Is.Not.Null);
            Assert.That(biljka.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(biljka.Stanje, Is.EqualTo(StanjeBiljke.Posadjena));
            Assert.That(biljka.JacinaAromaticnihUlja, Is.InRange(1.0, 5.0));

            _biljkaRepo.Verify(
                x => x.DodajBiljku(It.IsAny<Biljka>()),
                Times.Once
            );

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        #endregion

        #region GetSveBiljke

        [Test]
        public void GetSveBiljke_VracaListuBiljaka()
        {
            var biljke = new List<Biljka>
            {
                new Biljka { OpstiNaziv = "Biljka1" },
                new Biljka { OpstiNaziv = "Biljka2" }
            };

            _biljkaRepo.Setup(x => x.GetAll()).Returns(biljke);

            var rezultat = _proizvodnjaServis.GetSveBiljke();

            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        #endregion

        #region PromijeniJacinuAromaticnihUlja

        [Test]
        public void PromijeniJacinuAromaticnihUlja_BiljkaNePostoji_VracaFalse()
        {
            _biljkaRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
                .Returns((Biljka)null);

            var rezultat = _proizvodnjaServis
                .PromijeniJacinuAromaticnihUlja(Guid.NewGuid(), 20);

            Assert.That(rezultat, Is.False);
        }

        [Test]
        public void PromijeniJacinuAromaticnihUlja_PovecanjeJacine_Uspesno()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Ruzmarin",
                JacinaAromaticnihUlja = 3.0
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            var rezultat = _proizvodnjaServis
                .PromijeniJacinuAromaticnihUlja(biljka.Id, 20);

            Assert.That(rezultat, Is.True);
            Assert.That(biljka.JacinaAromaticnihUlja, Is.GreaterThan(3.0));

            _biljkaRepo.Verify(x => x.Update(biljka), Times.Once);
            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void PromijeniJacinuAromaticnihUlja_DonjaGranica()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                JacinaAromaticnihUlja = 1.2
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            _proizvodnjaServis.PromijeniJacinuAromaticnihUlja(biljka.Id, -50);

            Assert.That(biljka.JacinaAromaticnihUlja, Is.EqualTo(1.0));
        }

        [Test]
        public void PromijeniJacinuAromaticnihUlja_GornjaGranica()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                JacinaAromaticnihUlja = 4.8
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            _proizvodnjaServis.PromijeniJacinuAromaticnihUlja(biljka.Id, 50);

            Assert.That(biljka.JacinaAromaticnihUlja, Is.EqualTo(5.0));
        }

        #endregion

        #region UberiBiljku

        [Test]
        public void UberiBiljku_BiljkaNePostoji_VracaFalse()
        {
            _biljkaRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
                .Returns((Biljka)null);

            var rezultat = _proizvodnjaServis.UberiBiljku(Guid.NewGuid());

            Assert.That(rezultat, Is.False);
        }

        [Test]
        public void UberiBiljku_PogresnoStanje_VracaFalse()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                Stanje = StanjeBiljke.Ubrana
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            var rezultat = _proizvodnjaServis.UberiBiljku(biljka.Id);

            Assert.That(rezultat, Is.False);
        }

        [Test]
        public void UberiBiljku_PosadjenaBiljka_Uspesno()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Kamilica",
                Stanje = StanjeBiljke.Posadjena
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            var rezultat = _proizvodnjaServis.UberiBiljku(biljka.Id);

            Assert.That(rezultat, Is.True);
            Assert.That(biljka.Stanje, Is.EqualTo(StanjeBiljke.Ubrana));

            _biljkaRepo.Verify(x => x.Update(biljka), Times.Once);
            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        #endregion
    }
}
