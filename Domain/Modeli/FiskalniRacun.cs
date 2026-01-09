using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class FiskalniRacun
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public TipProdaje TipProdaje { get; set; }
        public NacinPlacanja NacinPlacanja { get; set; }

        public Dictionary<long, int> Stavke { get; set; } = new();

        public decimal UkupanIznos { get; set; }
        public DateTime DatumKreiranja { get; set; }
    }
}
