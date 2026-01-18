using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services;
using Services.PreradaServisi;
using System;
using System.Collections.Generic;

namespace Tests.Services
{
    [TestFixture]
    public class PreradaServisiTests
    {
        private Mock<IBiljkaRepozitorijum> _biljkaRepo;
        private Mock<IParfemRepozitorijum> _parfemRepo;
        private Mock<ILoggerServis> _logger;
        private Mock<IProizvodnjaServis> _proizvodnjaServis;

        private PreradaServis _preradaServis;

        [SetUp]
        public void Setup()
        {
            _biljkaRepo = new Mock<IBiljkaRepozitorijum>();
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _proizvodnjaServis = new Mock<IProizvodnjaServis>();

            _preradaServis = new PreradaServis(
                _biljkaRepo.Object,
                _parfemRepo.Object,
                _logger.Object,
                _proizvodnjaServis.Object
            );
        }

        [Test]
        public void PreradiBiljku_BiljkaNePostoji_VracaPrazanParfem()
        {
            var id = Guid.NewGuid();
            _biljkaRepo.Setup(x => x.GetById(id)).Returns((Biljka)null);

            var rezultat = _preradaServis.PreradiBiljkuUParfem(id, TipParfema.Parfem);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.ERROR, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void PreradiBiljku_BiljkaNijeUbrana_VracaPrazanParfem()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Lavanda",
                Stanje = StanjeBiljke.Posadjena
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            var rezultat = _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.Parfem);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
        }

        [Test]
        public void PreradiBiljku_ParfemPostoji_PovecavaKolicinu()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Lavanda",
                Stanje = StanjeBiljke.Ubrana
            };

            var parfem = new Parfem
            {
                Naziv = "Parfem od Lavanda",
                Tip = TipParfema.Parfem,
                KolicinaNaStanju = 3
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);
            _parfemRepo.Setup(x =>
                x.GetByNazivITip("Parfem od Lavanda", TipParfema.Parfem))
                .Returns(parfem);

            var rezultat = _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.Parfem);

            Assert.That(rezultat.KolicinaNaStanju, Is.EqualTo(4));
            Assert.That(biljka.Stanje, Is.EqualTo(StanjeBiljke.Preradjena));

            _parfemRepo.Verify(x => x.Sacuvaj(), Times.Once);
            _biljkaRepo.Verify(x => x.Update(biljka), Times.Once);
        }

        [Test]
        public void PreradiBiljku_ParfemNePostoji_KreiraNoviParfem()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Ruzmarin",
                Stanje = StanjeBiljke.Ubrana
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);
            _parfemRepo.Setup(x =>
                x.GetByNazivITip("Parfem od Ruzmarin", TipParfema.KolonjskaVoda))
                .Returns((Parfem)null);

            var rezultat = _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.KolonjskaVoda);

            Assert.That(rezultat.KolicinaNaStanju, Is.EqualTo(1));
            Assert.That(rezultat.Naziv, Is.EqualTo("Parfem od Ruzmarin"));
            Assert.That(biljka.Stanje, Is.EqualTo(StanjeBiljke.Preradjena));

            _parfemRepo.Verify(x => x.DodajParfem(It.IsAny<Parfem>()), Times.Once);
            _parfemRepo.Verify(x => x.Sacuvaj(), Times.Once);
            _biljkaRepo.Verify(x => x.Update(biljka), Times.Once);
        }

        [Test]
        public void PreradiBiljku_Uspeh_LogujeInfo()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Nana",
                Stanje = StanjeBiljke.Ubrana
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);
            _parfemRepo.Setup(x =>
                x.GetByNazivITip("Parfem od Nana", TipParfema.Parfem))
                .Returns((Parfem)null);

            _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.Parfem);

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }
    }
}
