using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IPreradaServis
    {
        Parfem PreradiBiljkuUParfem(Guid biljdaId, TipParfema tip);
        Parfem PreradiBiljkuUParfem(
        Guid biljkaId,
        string nazivParfema,
        double jacinaMirisa
        );
    }
}
