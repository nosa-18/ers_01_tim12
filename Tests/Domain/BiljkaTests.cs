using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class BiljkaTests
    {
        [Test]
        [TestCase("Lavanda", 3.5, "Lavandula", "Francuska", StanjeBiljke.Posadjena)]
        [TestCase("Ruža", 4.2, "Rosa", "Bugarska", StanjeBiljke.Ubrana)]
        public void BiljkaKonstruktor_Ok(
            string naziv,
            double jacina,
            string latinskiNaziv,
            string zemljaPorekla,
            StanjeBiljke stanje)
        {
            // Kreiranje potrebnih promenljivih za test
            Biljka biljka = new(
                naziv,
                jacina,
                latinskiNaziv,
                zemljaPorekla,
                stanje
            );

            // Provera da li je ocekivani rezultat jednak rezultatu testa
            Assert.That(biljka, Is.Not.Null);
            Assert.That(biljka.OpstiNaziv, Is.EqualTo(naziv));
            Assert.That(biljka.JacinaAromaticnihUlja, Is.EqualTo(jacina));
            Assert.That(biljka.LatinskiNaziv, Is.EqualTo(latinskiNaziv));
            Assert.That(biljka.ZemljaPorekla, Is.EqualTo(zemljaPorekla));
            Assert.That(biljka.Stanje, Is.EqualTo(stanje));
        }

        [Test]
        public void Biljka_ImaJedinstvenId()
        {
            // Kreiranje potrebnih promenljivih za test
            Biljka b1 = new(
                "Lavanda",
                3.5,
                "Lavandula",
                "Francuska",
                StanjeBiljke.Posadjena
            );

            Biljka b2 = new(
                "Lavanda",
                3.5,
                "Lavandula",
                "Francuska",
                StanjeBiljke.Preradjena
            );

            // Provera da li su ID-evi razliciti
            Assert.That(b1.Id, Is.Not.EqualTo(b2.Id));
        }
    }
}
