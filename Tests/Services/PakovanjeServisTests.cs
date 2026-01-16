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

        #region SpakujParfeme tests

        [Test]
        public void SpakujParfeme_DovoljnoParfema_VracaSpakovanuAmbalazu()
        {
            var parfemi = new List<Parfem>
    {
        new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem },
        new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem }
    };

            _parfemRepo
                .Setup(x => x.SviParfemi())
                .Returns(parfemi);

            _ambalazaRepo
                .Setup(x => x.SveAmbalaze())
                .Returns(new List<Ambalaza>());

            _ambalazaRepo
                .Setup(x => x.DodajAmbalazu(It.IsAny<Ambalaza>()))
                .Returns<Ambalaza>(a => a);

            var rezultat = _pakovanjeServis.SpakujParfeme(TipParfema.Parfem, 2);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Status, Is.EqualTo(StatusAmbalaza.Spakovana));
            Assert.That(rezultat.ParfemiIds.Count, Is.EqualTo(2));
        }


        [Test]
        public void SpakujParfeme_NedovoljnoParfema_BacaIzuzetakILogujeGresku()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { Id = Guid.NewGuid(), Tip = TipParfema.Parfem }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);
            _ambalazaRepo.Setup(x => x.SveAmbalaze()).Returns(new List<Ambalaza>());

            Assert.Throws<Exception>(() =>
                _pakovanjeServis.SpakujParfeme(TipParfema.Parfem, 2)
            );

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.ERROR,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        #endregion

        #region PoslajiAmbalazuUSkladiste tests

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

            var rezultat = _pakovanjeServis.PoslajiAmbalazuUSkladiste();

            Assert.That(rezultat.Status, Is.EqualTo(StatusAmbalaza.Poslata));

            _skladisteServis.Verify(
                x => x.PrimiAmbalazu(ambalaza),
                Times.Once
            );

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.INFO,
                    It.Is<string>(s => s.Contains("poslata u skladište"))
                ),
                Times.Once
            );
        }

        [Test]
        public void PoslajiAmbalazuUSkladiste_NemaSpakovaneAmbalaze_BacaIzuzetakILogujeWarning()
        {
            _ambalazaRepo.Setup(x => x.SveAmbalaze())
                .Returns(new List<Ambalaza>());

            Assert.Throws<Exception>(() =>
                _pakovanjeServis.PoslajiAmbalazuUSkladiste()
            );

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.WARNING,
                    It.IsAny<string>()
                ),
                Times.Once
            );
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            _parfemRepo = null;
            _ambalazaRepo = null;
            _logger = null;
            _skladisteServis = null;
            _pakovanjeServis = null;
        }
    }
}
