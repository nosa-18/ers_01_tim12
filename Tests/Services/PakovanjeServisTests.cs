using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.PakovanjeServisi;
using System;
using System.Collections.Generic;

namespace Tests.Services
{
    [TestFixture]
    public class PakovanjeServisTests
    {
        private Mock<IParfemRepozitorijum> _parfemRepo;
        private Mock<IAmbalazaRepozitorijum> _ambalazaRepo;
        private Mock<ILoggerServis> _logger;
        private Mock<ISkladisteServis> _skladisteServis;

        private PakovanjeServis _pakovanjeServis;

        [SetUp]
        public void Setup()
        {
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _ambalazaRepo = new Mock<IAmbalazaRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _skladisteServis = new Mock<ISkladisteServis>();

            _pakovanjeServis = new PakovanjeServis(
                _parfemRepo.Object,
                _ambalazaRepo.Object,
                _logger.Object,
                _skladisteServis.Object
            );
        }

        [Test]
        public void SpakujParfeme_DovoljnoParfema_VracaSpakovanuAmbalazu()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem },
                new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);
            _ambalazaRepo.Setup(x => x.SveAmbalaze()).Returns(new List<Ambalaza>());
            _ambalazaRepo.Setup(x => x.DodajAmbalazu(It.IsAny<Ambalaza>()))
                .Returns<Ambalaza>(a => a);

            var rezultat = _pakovanjeServis.SpakujParfeme(TipParfema.Parfem, 2);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Status, Is.EqualTo(StatusAmbalaza.Spakovana));
            Assert.That(rezultat.ParfemiIds.Count, Is.EqualTo(2));

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void SpakujParfeme_NedovoljnoParfema_VracaPraznuAmbalazuILogujeGresku()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);
            _ambalazaRepo.Setup(x => x.SveAmbalaze()).Returns(new List<Ambalaza>());

            var rezultat = _pakovanjeServis.SpakujParfeme(TipParfema.Parfem, 2);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.ERROR, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void PoslajiAmbalazuUSkladiste_PostojiSpakovanaAmbalaza_SaljeJeUSkladiste()
        {
            var ambalaza = new Ambalaza
            {
                Id = Guid.NewGuid(),
                Status = StatusAmbalaza.Spakovana
            };

            _ambalazaRepo.Setup(x => x.SveAmbalaze())
                .Returns(new List<Ambalaza> { ambalaza });

            var rezultat = _pakovanjeServis.PosaljiAmbalazuUSkladiste();

            Assert.That(rezultat.Status, Is.EqualTo(StatusAmbalaza.Poslata));

            _skladisteServis.Verify(
                x => x.PrimiAmbalazu(ambalaza),
                Times.Once
            );

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        [Test]
        public void PoslajiAmbalazuUSkladiste_NemaSpakovaneAmbalaze_VracaPraznuILogujeWarning()
        {
            _ambalazaRepo.Setup(x => x.SveAmbalaze())
                .Returns(new List<Ambalaza>());

            var rezultat = _pakovanjeServis.PosaljiAmbalazuUSkladiste();

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(
                x => x.EvidentirajDogadjaj(TipEvidencije.WARNING, It.IsAny<string>()),
                Times.Once
            );
        }
    }
}
