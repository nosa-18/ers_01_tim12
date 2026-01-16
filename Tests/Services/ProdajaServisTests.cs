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
    public class ProdajaServisTests
    {
        private Mock<IParfemRepozitorijum> _parfemRepo;
        private Mock<IFiskalniRacuniRepozitorijum> _racunRepo;
        private Mock<ILoggerServis> _logger;

        private ProdajaServis _prodajaServis;

        [SetUp]
        public void Setup()
        {
            _parfemRepo = new Mock<IParfemRepozitorijum>();
            _racunRepo = new Mock<IFiskalniRacuniRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _prodajaServis = new ProdajaServis(
                _parfemRepo.Object,
                _racunRepo.Object,
                _logger.Object
            );
        }

        #region GetKatalog

        [Test]
        public void GetKatalog_VracaListuParfema()
        {
            var parfemi = new List<Parfem>
            {
                new Parfem { Naziv = "Test1" },
                new Parfem { Naziv = "Test2" }
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(parfemi);

            var rezultat = _prodajaServis.GetKatalog();

            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        #endregion

        #region ProdajParfem

        [Test]
        public void ProdajParfem_ParfemNePostoji_BacaIzuzetak()
        {
            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem>());

            Assert.Throws<Exception>(() =>
                _prodajaServis.ProdajParfem(Guid.NewGuid(), 1)
            );
        }

        [Test]
        public void ProdajParfem_NevalidnaKolicina_BacaIzuzetak()
        {
            var parfem = new Parfem
            {
                Id = Guid.NewGuid(),
                KolicinaNaStanju = 10
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem> { parfem });

            Assert.Throws<Exception>(() =>
                _prodajaServis.ProdajParfem(parfem.Id, 0)
            );
        }

        [Test]
        public void ProdajParfem_NemaDovoljnoNaStanju_BacaIzuzetak()
        {
            var parfem = new Parfem
            {
                Id = Guid.NewGuid(),
                KolicinaNaStanju = 2
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem> { parfem });

            Assert.Throws<Exception>(() =>
                _prodajaServis.ProdajParfem(parfem.Id, 5)
            );
        }

        [Test]
        public void ProdajParfem_Uspeh_SmanjujeStanjeISacuva()
        {
            var parfem = new Parfem
            {
                Id = Guid.NewGuid(),
                Naziv = "Test",
                KolicinaNaStanju = 10
            };

            _parfemRepo.Setup(x => x.SviParfemi()).Returns(new List<Parfem> { parfem });

            var rezultat = _prodajaServis.ProdajParfem(parfem.Id, 3);

            Assert.That(rezultat, Is.True);
            Assert.That(parfem.KolicinaNaStanju, Is.EqualTo(7));

            _parfemRepo.Verify(x => x.Sacuvaj(), Times.Once);
            _logger.Verify(
                x => x.Log(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        #endregion

        #region KreirajFiskalniRacun

        [Test]
        public void KreirajFiskalniRacun_PrazneStavke_BacaIzuzetak()
        {
            Assert.Throws<Exception>(() =>
                _prodajaServis.KreirajFiskalniRacun(
                    new List<StavkaRacuna>(),
                    TipProdaje.Maloprodaja,
                    NacinPlacanja.Gotovina
                )
            );
        }

        [Test]
        public void KreirajFiskalniRacun_NevalidnaKolicina_BacaIzuzetak()
        {
            var stavke = new List<StavkaRacuna>
            {
                new StavkaRacuna { Kolicina = 0, CenaPoKomadu = 100 }
            };

            Assert.Throws<Exception>(() =>
                _prodajaServis.KreirajFiskalniRacun(
                    stavke,
                    TipProdaje.Maloprodaja,
                    NacinPlacanja.Kartica
                )
            );
        }

        [Test]
        public void KreirajFiskalniRacun_Uspeh_KreiraRacun()
        {
            var stavke = new List<StavkaRacuna>
            {
                new StavkaRacuna { Kolicina = 2, CenaPoKomadu = 100 },
                new StavkaRacuna { Kolicina = 1, CenaPoKomadu = 50 }
            };

            var racun = _prodajaServis.KreirajFiskalniRacun(
                stavke,
                TipProdaje.Maloprodaja,
                NacinPlacanja.Gotovina
            );

            Assert.That(racun.UkupanIznos, Is.EqualTo(250));

            _racunRepo.Verify(
                x => x.Dodaj(It.IsAny<FiskalniRacun>()),
                Times.Once
            );

            _logger.Verify(
                x => x.Log(TipEvidencije.INFO, It.IsAny<string>()),
                Times.Once
            );
        }

        #endregion

        #region SviFiskalniRacuni

        [Test]
        public void SviFiskalniRacuni_VracaListuILoguje()
        {
            var racuni = new List<FiskalniRacun>
            {
                new FiskalniRacun(),
                new FiskalniRacun()
            };

            _racunRepo.Setup(x => x.Svi()).Returns(racuni);

            var rezultat = _prodajaServis.SviFiskalniRacuni();

            Assert.That(rezultat.Count(), Is.EqualTo(2));

            _logger.Verify(
                x => x.Log(
                    TipEvidencije.INFO,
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
            _racunRepo = null;
            _logger = null;
            _prodajaServis = null;
        }
    }
}
