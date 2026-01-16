using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Tests.Domain
{
    [TestFixture]
    public class FiskalniRacunTests
    {
        [Test]
        [TestCase(TipProdaje.Maloprodaja, NacinPlacanja.Gotovina)]
        [TestCase(TipProdaje.Veleprodaja, NacinPlacanja.Kartica)]
        public void FiskalniRacun_Konstruktor_Ok(
            TipProdaje tipProdaje,
            NacinPlacanja nacinPlacanja)
        {
            Guid racunId = Guid.NewGuid();
            DateTime datum = DateTime.Now;

            List<StavkaRacuna> stavke = new()
            {
                new StavkaRacuna
                {
                    ParfemId = Guid.NewGuid(),
                    Kolicina = 2,
                    CenaPoKomadu = 500
                },
                new StavkaRacuna
                {
                    ParfemId = Guid.NewGuid(),
                    Kolicina = 1,
                    CenaPoKomadu = 700
                }
            };

            double ukupanIznos = stavke.Sum(s => s.Ukupno);

            FiskalniRacun racun = new(
                racunId,
                tipProdaje,
                nacinPlacanja,
                stavke,
                ukupanIznos,
                datum
            );

            Assert.That(racun, Is.Not.Null);
            Assert.That(racun.Id, Is.EqualTo(racunId));
            Assert.That(racun.TipProdaje, Is.EqualTo(tipProdaje));
            Assert.That(racun.NacinPlacanja, Is.EqualTo(nacinPlacanja));
            Assert.That(racun.Stavke.Count, Is.EqualTo(2));
            Assert.That(racun.UkupanIznos, Is.EqualTo(ukupanIznos));
            Assert.That(racun.DatumKreiranja, Is.EqualTo(datum));
        }

        [Test]
        public void FiskalniRacun_Id_Je_Jedinstven()
        {
            FiskalniRacun r1 = new();
            FiskalniRacun r2 = new();

            Assert.That(r1.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(r2.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(r1.Id, Is.Not.EqualTo(r2.Id));
        }

        [Test]
        public void FiskalniRacun_Moze_Da_Sadrzi_Vise_Stavki()
        {
            FiskalniRacun racun = new();

            StavkaRacuna s1 = new()
            {
                ParfemId = Guid.NewGuid(),
                Kolicina = 3,
                CenaPoKomadu = 400
            };

            StavkaRacuna s2 = new()
            {
                ParfemId = Guid.NewGuid(),
                Kolicina = 1,
                CenaPoKomadu = 1000
            };

            racun.Stavke.Add(s1);
            racun.Stavke.Add(s2);

            Assert.That(racun.Stavke.Count, Is.EqualTo(2));
            Assert.That(racun.Stavke, Does.Contain(s1));
            Assert.That(racun.Stavke, Does.Contain(s2));
        }

        [Test]
        public void StavkaRacuna_Ukupno_Se_Ispravno_Racuna()
        {
            StavkaRacuna stavka = new()
            {
                ParfemId = Guid.NewGuid(),
                Kolicina = 4,
                CenaPoKomadu = 250
            };

            Assert.That(stavka.Ukupno, Is.EqualTo(1000));
        }
    }
}
