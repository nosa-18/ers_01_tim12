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
    public interface IProizvodnjaServis
    {
        Biljka ZasadiNovuBiljku(
            string naziv,
            string latinskiNaziv,
            string zemljaPorijekla,
            bool automatskaSadnja
        );

        List<Biljka> GetSveBiljke();

        
        bool PromijeniJacinuAromaticnihUlja(Guid biljkaId, double procenat);

        bool UberiBiljku(Guid biljkaId);
    }
}