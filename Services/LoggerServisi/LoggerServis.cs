using System;
using System.IO;
using Domain.Enumeracije;
using Domain.Servisi;

namespace Services.LoggerServisi
{
    public class LoggerServis : ILoggerServis
    {
        private readonly string putanjaFajla;

        public LoggerServis()
        {
            putanjaFajla = Path.Combine(
                AppContext.BaseDirectory,
                "log.txt"
            );
        }

        public bool EvidentirajDogadjaj(TipEvidencije tip, string poruka)
        {
            return Log(tip, poruka);
        }

        public bool Log(TipEvidencije tip, string poruka)
        {
            try
            {
                string zapis =
                    $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} [{tip}] {poruka}";

                File.AppendAllText(
                    putanjaFajla,
                    zapis + Environment.NewLine
                );

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
