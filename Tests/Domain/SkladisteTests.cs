using Domain.Modeli;
using NUnit.Framework;
using System;

namespace Tests.Domain
{
    [TestFixture]
    public class SkladisteTests
    {
        [Test]
        [TestCase("Centralno skladište", "Pariz", 100)]
        [TestCase("Magacin Jug", "Lion", 50)]
        public void Skladiste_Konstruktor_Ok(
            string naziv,
            string lokacija,
            int maksimalniBrojAmbalaza)
        {
            Skladiste skladiste = new(
                naziv,
                lokacija,
                maksimalniBrojAmbalaza
            );

            Assert.That(skladiste, Is.Not.Null);
            Assert.That(skladiste.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(skladiste.Naziv, Is.EqualTo(naziv));
            Assert.That(skladiste.Lokacija, Is.EqualTo(lokacija));
            Assert.That(skladiste.MaksimalniBrojAmbalaza, Is.EqualTo(maksimalniBrojAmbalaza));
        }

        [Test]
        public void Skladiste_Id_Je_Jedinstven()
        {
            Skladiste s1 = new();
            Skladiste s2 = new();

            Assert.That(s1.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(s2.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(s1.Id, Is.Not.EqualTo(s2.Id));
        }

        [Test]
        public void Skladiste_Property_Mogu_Da_Se_Promene()
        {
            Skladiste skladiste = new();

            skladiste.Naziv = "Novo skladište";
            skladiste.Lokacija = "Marsej";
            skladiste.MaksimalniBrojAmbalaza = 200;

            Assert.That(skladiste.Naziv, Is.EqualTo("Novo skladište"));
            Assert.That(skladiste.Lokacija, Is.EqualTo("Marsej"));
            Assert.That(skladiste.MaksimalniBrojAmbalaza, Is.EqualTo(200));
        }
    }
}
