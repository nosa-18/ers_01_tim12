using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using Services.Skladiste;
using System;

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
        public void PosaljiAmbalaze_UvekVracaJednuAmbalazu()
        {
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });
            _servis.PrimiAmbalazu(new Ambalaza { Id = Guid.NewGuid() });

            var rezultat = _servis.PosaljiAmbalaze(5);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(1));
        }

        [Test]
        public void PosaljiAmbalaze_NakonSlanja_AmbalazaSeUklanjaIzMagacina()
        {
            var ambalaza = new Ambalaza { Id = Guid.NewGuid() };

            _servis.PrimiAmbalazu(ambalaza);

            var prva = _servis.PosaljiAmbalaze(1);
            var druga = _servis.PosaljiAmbalaze(1);

            Assert.That(prva.Count, Is.EqualTo(1));
            Assert.That(druga.Count, Is.EqualTo(0));
        }

        [Test]
        public void PosaljiAmbalaze_NemaAmbalaza_VracaPraznuListu()
        {
            var rezultat = _servis.PosaljiAmbalaze(1);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Count, Is.EqualTo(0));
        }

        [TearDown]
        public void TearDown()
        {
            _servis = null;
        }
    }
}
