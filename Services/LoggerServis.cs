using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enumeracije;
using Domain.Servisi;
using System;
using System.IO;

namespace Services
{
    public class LoggerServis : ILoggerServis
    {
        private readonly string _putanjaFajla = "log.txt";

        public bool EvidentirajDogadjaj(TipEvidencije tip, string poruka)
        {
            throw new NotImplementedException();
        }

        public void Log(TipEvidencije tip, string poruka)
        {
            string zapis = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} [{tip}] {poruka}";

            File.AppendAllText(_putanjaFajla, zapis + Environment.NewLine);
        }

        bool ILoggerServis.Log(TipEvidencije tip, string poruka)
        {
            throw new NotImplementedException();
        }
    }
}
