using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class StavkaRacuna
    {
        public Guid ParfemId { get; set; }
        public int Kolicina { get; set; }
        public double CenaPoKomadu { get; set; }   
        public double Ukupno => CenaPoKomadu * Kolicina;
        public StavkaRacuna() {}
        public StavkaRacuna(Guid parfemId, int kolicina, double cenaPoKomadu)
        {
            ParfemId = parfemId;
            Kolicina = kolicina;
            CenaPoKomadu = cenaPoKomadu;
        }
    }
}
