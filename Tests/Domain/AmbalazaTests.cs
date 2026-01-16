using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Tests.Domain
{
    [TestFixture]
    public class AmbalazaTests
    {
        [Test]
        [TestCase("Kutija A", "Pariz, Francuska", 1, StatusAmbalaza.Spakovana)]
        [TestCase("Kutija B", "Lion, Francuska", 2, StatusAmbalaza.Poslata)]
        public void Ambalaza_Konstruktor_Ok(
            string naziv,
            string adresa,
            int skladisteId,
            StatusAmbalaza status)
        {
            Guid ambalazaId = Guid.NewGuid();
            List<Guid> parfemiIds = new()
            {
                Guid.NewGuid(),
                Guid.NewGuid()
            };

            Ambalaza ambalaza = new(
                ambalazaId,
                naziv,
                adresa,
                skladisteId,
                parfemiIds,
                status
            );

            Assert.That(ambalaza, Is.Not.Null);
            Assert.That(ambalaza.Id, Is.EqualTo(ambalazaId));
            Assert.That(ambalaza.Naziv, Is.EqualTo(naziv));
            Assert.That(ambalaza.AdresaPosiljaoca, Is.EqualTo(adresa));
            Assert.That(ambalaza.SkladisteId, Is.EqualTo(skladisteId));
            Assert.That(ambalaza.ParfemiIds.Count, Is.EqualTo(2));
            Assert.That(ambalaza.Status, Is.EqualTo(status));
        }

        [Test]
        public void Ambalaza_Id_Je_Jedinstven()
        {
            Ambalaza a1 = new();
            Ambalaza a2 = new();

            Assert.That(a1.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(a2.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(a1.Id, Is.Not.EqualTo(a2.Id));
        }

        [Test]
        public void Ambalaza_Property_Mogu_Da_Se_Promene()
        {
            Ambalaza ambalaza = new();
            string noviNaziv = "Nova ambalaža";
            string novaAdresa = "Marsej, Francuska";
            StatusAmbalaza noviStatus = StatusAmbalaza.Poslata;

            ambalaza.Naziv = noviNaziv;
            ambalaza.AdresaPosiljaoca = novaAdresa;
            ambalaza.Status = noviStatus;

            Assert.That(ambalaza.Naziv, Is.EqualTo(noviNaziv));
            Assert.That(ambalaza.AdresaPosiljaoca, Is.EqualTo(novaAdresa));
            Assert.That(ambalaza.Status, Is.EqualTo(noviStatus));
        }

        [Test]
        public void Ambalaza_Moze_Da_Sadrzi_Vise_Parfema()
        {
            Ambalaza ambalaza = new();
            Guid p1 = Guid.NewGuid();
            Guid p2 = Guid.NewGuid();

            ambalaza.ParfemiIds.Add(p1);
            ambalaza.ParfemiIds.Add(p2);

            Assert.That(ambalaza.ParfemiIds.Count, Is.EqualTo(2));
            Assert.That(ambalaza.ParfemiIds, Does.Contain(p1));
            Assert.That(ambalaza.ParfemiIds, Does.Contain(p2));
        }
    }
}
