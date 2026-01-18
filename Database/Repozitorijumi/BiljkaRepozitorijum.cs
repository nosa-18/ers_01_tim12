using Database.BazaPodataka;
using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Repozitorijumi
{
    public class BiljkaRepozitorijum : IBiljkaRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public BiljkaRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Biljka DodajBiljku(Biljka biljka)
        {

            bazaPodataka.Tabele.Biljke.Add(biljka);
            return biljka;
        }

        public List<Biljka> GetAll()
        {
            return bazaPodataka.Tabele.Biljke;
        }

        public Biljka GetById(Guid id)
        {
            return bazaPodataka.Tabele.Biljke
                .FirstOrDefault(b => b.Id == id);
        }

        public void Update(Biljka biljka)
        {
            var postojeca = bazaPodataka.Tabele.Biljke
                .FirstOrDefault(b => b.Id == biljka.Id);

            if (postojeca == null)
                return;

            postojeca.OpstiNaziv = biljka.OpstiNaziv;
            postojeca.LatinskiNaziv = biljka.LatinskiNaziv;
            postojeca.ZemljaPorekla = biljka.ZemljaPorekla;
            postojeca.JacinaAromaticnihUlja = biljka.JacinaAromaticnihUlja;
            postojeca.Stanje = biljka.Stanje;

            bazaPodataka.SacuvajPromene();
        }
        public void Sacuvaj()
        {
            bazaPodataka.SacuvajPromene();
        }

    }
}
