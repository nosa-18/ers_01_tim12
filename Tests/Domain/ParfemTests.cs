using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;

namespace Tests.Domain
{
    [TestFixture]
    public class ParfemTests
    {
        [Test]
        [TestCase("Chanel No5", TipParfema.Parfem, 150, 10, 120.5)]
        [TestCase("Dior Sauvage", TipParfema.KolonjskaVoda, 250, 20, 99.99)]
        public void Parfem_Konstruktor_Ok(
            string naziv,
            TipParfema tip,
            int netoKolicina,
            int kolicinaNaStanju,
            double cena)
        {
            // priprema podataka
            Guid biljkaId = Guid.NewGuid();
            DateTime rokTrajanja = DateTime.Now.AddYears(2);
            Guid parfemId = Guid.NewGuid();
            string serijskiBroj = $"PP-2025-{parfemId}";

            // poziv konstruktora
            Parfem parfem = new(
                parfemId,
                naziv,
                tip,
                netoKolicina,
                serijskiBroj,
                biljkaId,
                rokTrajanja,
                kolicinaNaStanju,
                cena
            );

            Assert.That(parfem, Is.Not.Null);
            Assert.That(parfem.Id, Is.EqualTo(parfemId));
            Assert.That(parfem.Naziv, Is.EqualTo(naziv));
            Assert.That(parfem.Tip, Is.EqualTo(tip));
            Assert.That(parfem.NetoKolicinaMl, Is.EqualTo(netoKolicina));
            Assert.That(parfem.SerijskiBroj, Is.EqualTo(serijskiBroj));
            Assert.That(parfem.BiljkaId, Is.EqualTo(biljkaId));
            Assert.That(parfem.RokTrajanja, Is.EqualTo(rokTrajanja));
            Assert.That(parfem.KolicinaNaStanju, Is.EqualTo(kolicinaNaStanju));
            Assert.That(parfem.Cena, Is.EqualTo(cena));
        }

        [Test]
        public void Parfem_Id_Je_Jedinstven()
        {
            Guid biljkaId = Guid.NewGuid();
            DateTime rok = DateTime.Now.AddYears(1);

            Parfem p1 = new(Guid.NewGuid(), "Test1", TipParfema.Parfem, 150, "PP-2025-1", biljkaId, rok, 5, 50);
            Parfem p2 = new(Guid.NewGuid(), "Test2", TipParfema.Parfem, 150, "PP-2025-2", biljkaId, rok, 5, 50);

            Assert.That(p1.Id, Is.Not.EqualTo(p2.Id));
        }

        [Test]
        public void Parfem_Property_Mogu_Da_Se_Promene()
        {
            Guid biljkaId = Guid.NewGuid();
            Parfem parfem = new(
                Guid.NewGuid(),
                "Stari naziv",
                TipParfema.Parfem,
                100,
                "PP-2025-OLD",
                biljkaId,
                DateTime.Now.AddYears(1),
                10,
                80
            );

            parfem.Naziv = "Novi naziv";
            parfem.Cena = 120;
            parfem.KolicinaNaStanju = 50;

            Assert.That(parfem.Naziv, Is.EqualTo("Novi naziv"));
            Assert.That(parfem.Cena, Is.EqualTo(120));
            Assert.That(parfem.KolicinaNaStanju, Is.EqualTo(50));
        }
    }
}
