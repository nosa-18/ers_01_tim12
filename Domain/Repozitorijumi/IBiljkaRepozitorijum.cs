using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface IBiljkaRepozitorijum
    {
        public Biljka DodajBiljku(Biljka biljka);
        List<Biljka> GetAll();
        Biljka? GetById(Guid id);
        bool Update(Biljka biljka);

        bool Sacuvaj();

    }
}
