using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using Services.Skladiste;
using System;
using System.Collections.Generic;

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
        public void PrimiAmbalazu_DodajeAmbalazuISetujeStatus()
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
                _servis.PrimiAmbalazu(new Ambalaza
                {
                    Id = Guid.NewGuid(),
                    Status = StatusAmbalaza.Spakovana
                });
            }

            var rezultat = _servis.PosaljiAmbalaze(10);

            Assert.That(rezultat.Count, Is.EqualTo(3));
        }

        [Test]
        public void PosaljiAmbalaze_TraziManjeOdTri_VracaTajBroj()
        {
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });

            var rezultat = _servis.PosaljiAmbalaze(2);

            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        [Test]
        public void PosaljiAmbalaze_NakonSlanja_AmbalazeSeUklanjaju()
        {
            var a1 = new Ambalaza { Id = Guid.NewGuid() };
            var a2 = new Ambalaza { Id = Guid.NewGuid() };
            var a3 = new Ambalaza { Id = Guid.NewGuid() };

            _servis.PrimiAmbalazu(a1);
            _servis.PrimiAmbalazu(a2);
            _servis.PrimiAmbalazu(a3);

            var rezultat1 = _servis.PosaljiAmbalaze(3);
            var rezultat2 = _servis.PosaljiAmbalaze(3);

            Assert.That(rezultat1.Count, Is.EqualTo(3));
            Assert.That(rezultat2.Count, Is.EqualTo(0));
        }

        [TearDown]
        public void TearDown()
        {
            _servis = null;
        }
    }
}
