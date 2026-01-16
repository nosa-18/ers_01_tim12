using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Parfem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Naziv { get; set; } = string.Empty;
        public TipParfema Tip { get; set; }
        public int NetoKolicinaMl { get; set; }
        public string SerijskiBroj { get; set; } = string.Empty;
        public Guid BiljkaId { get; set; }
        public DateTime RokTrajanja { get; set; }

        public int KolicinaNaStanju { get; set; }
        public double Cena { get; set; }

        public Parfem() { }

        public Parfem(Guid id, string naziv, TipParfema tip, int netoKolicinaMl, string serijskiBroj, Guid biljkaId, DateTime rokTrajanja, int kolicinaNaStanju, double cena)
        {
            Id = id;
            Naziv = naziv;
            Tip = tip;
            NetoKolicinaMl = netoKolicinaMl;
            SerijskiBroj = serijskiBroj;
            BiljkaId = biljkaId;
            RokTrajanja = rokTrajanja;
            KolicinaNaStanju = kolicinaNaStanju;
            Cena = cena;
        }

        
    }
}
