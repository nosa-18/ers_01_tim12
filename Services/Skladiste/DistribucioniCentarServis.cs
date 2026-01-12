using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Skladiste
{
    public class DistribucioniCentarServis : ISkladisteServis
    {
        private readonly List<Ambalaza> _ambalaze = new();

        public void PrimiAmbalazu(Ambalaza ambalaza)
        {
            ambalaza.Status = StatusAmbalaza.Poslata;
            _ambalaze.Add(ambalaza);
        }

        public List<Ambalaza> PosaljiAmbalaze(int kolicina)
        {
            var zaSlanje = _ambalaze.Take(Math.Min(3, kolicina)).ToList();
            _ambalaze.RemoveAll(a => zaSlanje.Contains(a));
            Thread.Sleep(500); // 0.5 sekundi
            return zaSlanje;
        }
    }
}
