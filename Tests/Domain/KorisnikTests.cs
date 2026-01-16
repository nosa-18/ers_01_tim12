using Domain.Modeli;
using Domain.Enumeracije;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class KorisnikTests
    {
        [Test]
        [TestCase("bojana", "123", "Bojana Andic", TipKorisnika.Prodavac)]
        [TestCase("ana", "123", "Ana Lanic", TipKorisnika.MenadzerProdaje)]
        [TestCase("marko", "123", "Marko Lukic", TipKorisnika.Prodavac)]
        public void KonstruktorOkej(
            string korisnickoIme,
            string lozinka,
            string imePrezime,
            TipKorisnika uloga)
        {
            Korisnik korisnik = new(korisnickoIme, lozinka, imePrezime, uloga);

            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(korisnickoIme));
            Assert.That(korisnik.Lozinka, Is.EqualTo(lozinka));
            Assert.That(korisnik.ImePrezime, Is.EqualTo(imePrezime));
            Assert.That(korisnik.Uloga, Is.EqualTo(uloga));
        }

        [Test]
        public void Korisnik_ImaJedinstveniId()
        {
            Korisnik korisnik = new();

            Assert.That(korisnik.Id, Is.Not.EqualTo(0));
        }
    }
}
