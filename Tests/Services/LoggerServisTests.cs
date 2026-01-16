using Domain.Enumeracije;
using Domain.Servisi;
using NUnit.Framework;
using Services;
using System.IO;

namespace Tests.Services
{
    [TestFixture]
    public class LoggerServisTests
    {
        private LoggerServis _logger;
        private string _putanjaFajla = "log.txt";

        [SetUp]
        public void Setup()
        {
            _logger = new LoggerServis();

            // Ako log fajl postoji, obriši ga pre testa
            if (File.Exists(_putanjaFajla))
            {
                File.Delete(_putanjaFajla);
            }
        }

        [Test]
        public void Log_IspravanUnos_VracaTrueIUpisujeUFajl()
        {
            string poruka = "Test log poruka";
            TipEvidencije tip = TipEvidencije.INFO;

            bool rezultat = _logger.Log(tip, poruka);

            Assert.That(rezultat, Is.True);
            Assert.That(File.Exists(_putanjaFajla), Is.True);

            string sadrzaj = File.ReadAllText(_putanjaFajla);
            Assert.That(sadrzaj, Does.Contain(poruka));
            Assert.That(sadrzaj, Does.Contain(tip.ToString()));
        }

        [Test]
        public void EvidentirajDogadjaj_IspravanUnos_VracaTrue()
        {
            string poruka = "Evidencija događaja";
            TipEvidencije tip = TipEvidencije.WARNING;

            bool rezultat = _logger.EvidentirajDogadjaj(tip, poruka);

            Assert.That(rezultat, Is.True);
            Assert.That(File.Exists(_putanjaFajla), Is.True);
        }

        [Test]
        public void Log_VisePoziva_UpisujeSveRedove()
        {
            _logger.Log(TipEvidencije.INFO, "Prva poruka");
            _logger.Log(TipEvidencije.ERROR, "Druga poruka");
            _logger.Log(TipEvidencije.WARNING, "Treća poruka");

            string[] linije = File.ReadAllLines(_putanjaFajla);

            Assert.That(linije.Length, Is.EqualTo(3));
            Assert.That(linije[0], Does.Contain("Prva poruka"));
            Assert.That(linije[1], Does.Contain("Druga poruka"));
            Assert.That(linije[2], Does.Contain("Treća poruka"));
        }

        [TearDown]
        public void TearDown()
        {
            // Čišćenje nakon testa
            if (File.Exists(_putanjaFajla))
            {
                File.Delete(_putanjaFajla);
            }
        }
    }
}
