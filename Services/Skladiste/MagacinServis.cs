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
    public class MagacinServis : ISkladisteServis
    {
        private readonly List<Ambalaza> _ambalaze = new();

        public void PrimiAmbalazu(Ambalaza ambalaza)
        {
            ambalaza.Status = StatusAmbalaza.Poslata;
            _ambalaze.Add(ambalaza);
        }

        public List<Ambalaza> PosaljiAmbalaze(int kolicina)
        {
            var zaSlanje = _ambalaze.Take(1).ToList();
            _ambalaze.RemoveAll(a => zaSlanje.Contains(a));
            Thread.Sleep(2500); // 2.5 sekunde
            return zaSlanje;
        }
    }
}
