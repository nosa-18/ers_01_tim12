using Domain.Enumeracije;
using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Servisi
{
    public interface IProdajaServis
    {
        List<Parfem> GetKatalog();
        bool ProdajParfem(Guid parfemId, int kolicina);

        public FiskalniRacun KreirajFiskalniRacun(
            List<StavkaRacuna> stavke,
            TipProdaje tipProdaje,
            NacinPlacanja nacinPlacanja
        );

        IEnumerable<FiskalniRacun> SviFiskalniRacuni();
    }
}
