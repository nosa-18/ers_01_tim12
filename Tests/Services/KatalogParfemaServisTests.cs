using Domain.Modeli;
using Domain.Repozitorijumi;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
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
        private KatalogParfemaServis _katalogServis;
        
        [SetUp]
        public void Setup()
        {
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _katalogServis = new KatalogParfemaServis();
        }

        [Test]
        public void PrikaziKatalog_VracaSamoParfemeNaStanju()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 1", KolicinaNaStanju = 5 },
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 2", KolicinaNaStanju = 0 },
                new Parfem { Id = Guid.NewGuid(), Naziv = "Parfem 3", KolicinaNaStanju = 10 }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);

            var rezultat = _katalogServis.PrikaziKatalog();

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(2));
            Assert.That(rezultat.All(p => p.KolicinaNaStanju > 0), Is.True);
        }

        [Test]
        public void PrikaziKatalog_NemaDostupnihParfema_VracaPraznuListu()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { KolicinaNaStanju = 0 },
                new Parfem { KolicinaNaStanju = 0 }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);

            var rezultat = _katalogServis.PrikaziKatalog();

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(0));
        }

        [Test]
        public void PrikaziKatalog_PozivaRepozitorijumTacnoJednom()
        {
            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem>());

            _katalogServis.PrikaziKatalog();

            _parfemRepo.Verify(
                x => x.SviParfemi(),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _parfemRepo = null;
            _katalogServis = null;
        }
    }
}
