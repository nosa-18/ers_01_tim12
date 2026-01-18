using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.KatalogParfemaServisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services
{
    [TestFixture]
    public class KatalogParfemaServisTests
    {
        private Mock<IParfemRepozitorijum> _parfemRepo;
        private Mock<ILoggerServis> _logger;
        private KatalogParfemaServis _katalogServis;

        [SetUp]
        public void Setup()
        {
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _katalogServis = new KatalogParfemaServis(
                _parfemRepo.Object,
                _logger.Object
            );
        }

        [Test]
        public void PrikaziKatalog_VracaSamoParfemeNaStanju()
        {
            // Arrange
            var parfemi = new List<Parfem>
            {
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 1", KolicinaNaStanju = 5 },
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 2", KolicinaNaStanju = 0 },
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 3", KolicinaNaStanju = 10 }
            };

            _parfemRepo
                .Setup(x => x.GetDostupniParfemi())
                .Returns(parfemi.Where(p => p.KolicinaNaStanju > 0).ToList());

            // Act
            var rezultat = _katalogServis.PrikaziKatalog();

            // Assert
            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(2));
            Assert.That(rezultat.All(p => p.KolicinaNaStanju > 0), Is.True);
        }

        [Test]
        public void PrikaziKatalog_NemaDostupnihParfema_VracaPraznuListu()
        {
            // Arrange
            _parfemRepo
                .Setup(x => x.GetDostupniParfemi())
                .Returns(new List<Parfem>());

            // Act
            var rezultat = _katalogServis.PrikaziKatalog();

            // Assert
            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(0));
        }

        [Test]
        public void PrikaziKatalog_PozivaRepozitorijumTacnoJednom()
        {
            // Arrange
            _parfemRepo
                .Setup(x => x.GetDostupniParfemi())
                .Returns(new List<Parfem>());

            // Act
            _katalogServis.PrikaziKatalog();

            // Assert
            _parfemRepo.Verify(
                x => x.GetDostupniParfemi(),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _parfemRepo = null;
            _logger = null;
            _katalogServis = null;
        }
    }
}
