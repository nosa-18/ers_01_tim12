using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.BazaPodataka;

namespace Database.BazaPodataka
{
    public class InMemoryBazaPodataka : IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; set; } = new TabeleBazaPodataka();

        public bool SacuvajPromene()
        {
            return true;
        }

    }
}
