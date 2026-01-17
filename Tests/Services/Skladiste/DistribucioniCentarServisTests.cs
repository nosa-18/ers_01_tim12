using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using Services.Skladiste;
using System;

namespace Tests.Services.Skladiste
{
    [TestFixture]
    public class DistribucioniCentarServisTests
    {
        private DistribucioniCentarServis _servis;

        [SetUp]
        public void Setup()
        {
            _servis = new DistribucioniCentarServis();
        }

        [Test]
        public void PrimiAmbalazu_SetujeStatusNaPoslata()
        {
            var ambalaza = new Ambalaza
            {
                Id = Guid.NewGuid(),
                Status = StatusAmbalaza.Spakovana
            };

            _servis.PrimiAmbalazu(ambalaza);

            Assert.That(ambalaza.Status, Is.EqualTo(StatusAmbalaza.Poslata));
        }

        [Test]
        public void PosaljiAmbalaze_TraziViseOdTri_VracaNajviseTri()
        {
            for (int i = 0; i < 5; i++)
            {
                _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            }

            var rezultat = _servis.PosaljiAmbalaze(10);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(3));
        }

        [Test]
        public void PosaljiAmbalaze_TraziManjeOdTri_VracaTacanBroj()
        {
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });

            var rezultat = _servis.PosaljiAmbalaze(2);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        [Test]
        public void PosaljiAmbalaze_NakonSlanja_AmbalazeSeUklanjajuIzCentra()
        {
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });

            var prvi = _servis.PosaljiAmbalaze(3);
            var drugi = _servis.PosaljiAmbalaze(3);

            Assert.That(prvi.Count, Is.EqualTo(3));
            Assert.That(drugi.Count, Is.EqualTo(0));
        }

        [TearDown]
        public void TearDown()
        {
            _servis = null;
        }
    }
}
