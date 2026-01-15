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

        public Dictionary<Parfem, int> Stavke { get; set; } = new();

        public double UkupanIznos { get; set; }
        public DateTime DatumKreiranja { get; set; }

        public FiskalniRacun()
        {
        }

        public FiskalniRacun(Guid id, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja, Dictionary<Parfem, int> stavke, double ukupanIznos, DateTime datumKreiranja)
        {
            Id = id;
            TipProdaje = tipProdaje;
            NacinPlacanja = nacinPlacanja;
            Stavke = stavke;
            UkupanIznos = ukupanIznos;
            DatumKreiranja = datumKreiranja;
        }
    }
}
