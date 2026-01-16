using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using Services.Skladiste;
using System;
using System.Collections.Generic;

namespace Tests.Services.Skladiste
{
    [TestFixture]
    public class MagacinServisTests
    {
        private MagacinServis _servis;

        [SetUp]
        public void Setup()
        {
            _servis = new MagacinServis();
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
        public void PosaljiAmbalaze_VracaUvekJednuAmbalazu()
        {
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });

            var rezultat = _servis.PosaljiAmbalaze(5);

            Assert.That(rezultat.Count, Is.EqualTo(1));
        }

        [Test]
        public void PosaljiAmbalaze_NakonSlanja_AmbalazaSeUklanja()
        {
            var ambalaza = new Ambalaza { Id = Guid.NewGuid() };

            _servis.PrimiAmbalazu(ambalaza);

            var rezultat1 = _servis.PosaljiAmbalaze(1);
            var rezultat2 = _servis.PosaljiAmbalaze(1);

            Assert.That(rezultat1.Count, Is.EqualTo(1));
            Assert.That(rezultat2.Count, Is.EqualTo(0));
        }

        [Test]
        public void PosaljiAmbalaze_NemaAmbalaza_VracaPraznuListu()
        {
            var rezultat = _servis.PosaljiAmbalaze(1);

            Assert.That(rezultat.Count, Is.EqualTo(0));
        }

        [TearDown]
        public void TearDown()
        {
            _servis = null;
        }
    }
}
