using Domain.Enumeracije;
using NUnit.Framework;
using Services.LoggerServisi;
using System.IO;

namespace Tests.Services
{
    [TestFixture]
    public class LoggerServisTests
    {
        private LoggerServis _logger;
        private readonly string _putanjaFajla = "log.txt";

        [SetUp]
        public void Setup()
        {
            if (File.Exists(_putanjaFajla))
                File.Delete(_putanjaFajla);

            _logger = new LoggerServis();
        }

        [Test]
        public void Log_IspravanUnos_VracaTrueIUpisujeUFajl()
        {
            bool rezultat = _logger.Log(TipEvidencije.INFO, "Test log poruka");

            Assert.That(rezultat, Is.True);
            Assert.That(File.Exists(_putanjaFajla), Is.True);

            string sadrzaj = File.ReadAllText(_putanjaFajla);
            Assert.That(sadrzaj, Does.Contain("Test log poruka"));
            Assert.That(sadrzaj, Does.Contain("INFO"));
        }

        [Test]
        public void EvidentirajDogadjaj_IspravanUnos_VracaTrue()
        {
            bool rezultat = _logger.EvidentirajDogadjaj(
                TipEvidencije.WARNING,
                "Evidencija događaja"
            );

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
            if (File.Exists(_putanjaFajla))
                File.Delete(_putanjaFajla);
        }
    }
}
