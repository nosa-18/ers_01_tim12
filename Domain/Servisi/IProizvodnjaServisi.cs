using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IProizvodnjaServisi
    {
        Biljka ZasadiNovuBiljku(
            string naziv,
            string latinskiNaziv,
            string zemljaPorijekla,
            bool automatskaSadnja
        );

        List<Biljka> GetSveBiljke();

        Parfem PreradiBiljkuUParfem(
        Guid biljkaId,
        string nazivParfema,
        double jacinaMirisa
        );
        bool PromijeniJacinuAromaticnihUlja(Guid biljkaId, double procenat);

        bool UberiBiljku(Guid biljkaId);
    }
}