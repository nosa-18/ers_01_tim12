using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services
{
    [TestFixture]
    public class PreradaServisiTests
    {
        private Mock<IBiljkaRepozitorijum> _biljkaRepo;
        private Mock<IParfemRepozitorijum> _parfemRepo;
        private Mock<ILoggerServis> _logger;
        private Mock<IProizvodnjaServisi> _proizvodnjaServis;

        private PreradaServisi _preradaServis;

        [SetUp]
        public void Setup()
        {
            _biljkaRepo = new Mock<IBiljkaRepozitorijum>();
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _proizvodnjaServis = new Mock<IProizvodnjaServisi>();

            _preradaServis = new PreradaServisi(
                _biljkaRepo.Object,
                _parfemRepo.Object,
                _logger.Object,
                _proizvodnjaServis.Object
            );
        }

        [Test]
        public void PreradiBiljku_BiljkaNePostoji_BacaIzuzetak()
        {
            var id = Guid.NewGuid();

            _biljkaRepo.Setup(x => x.GetById(id)).Returns((Biljka?)null);

            Assert.Throws<Exception>(() =>
                _preradaServis.PreradiBiljkuUParfem(id, TipParfema.Parfem)
            );
        }

        [Test]
        public void PreradiBiljku_BiljkaNijeUbrana_BacaIzuzetak()
        {
            var biljka = new Biljka
            {
                Id = Guid.NewGuid(),
                OpstiNaziv = "Lavanda",
                Stanje = StanjeBiljke.Posadjena
            };

            _biljkaRepo.Setup(x => x.GetById(biljka.Id)).Returns(biljka);

            Assert.Throws<Exception>(() =>
                _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.Parfem)
            );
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
            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem> { parfem });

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
            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem>());

            var rezultat = _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.KolonjskaVoda);

            Assert.That(rezultat, Is.Not.Null);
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
            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem>());

            _preradaServis.PreradiBiljkuUParfem(biljka.Id, TipParfema.Parfem);

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.INFO,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _biljkaRepo = null;
            _parfemRepo = null;
            _logger = null;
            _proizvodnjaServis = null;
            _preradaServis = null;
        }
    }
}
