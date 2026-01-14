using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services
{
    public class PreradaServisi : IPreradaServisi
    {
        private readonly IBiljkaRepozitorijum _biljkaRepo;
        private readonly IParfemRepozitorijum _parfemRepo;
        private readonly ILoggerServis _logger;
        private readonly IProizvodnjaServisi _proizvodnjaServis;


        public PreradaServisi(IBiljkaRepozitorijum biljkaRepo,IParfemRepozitorijum parfemRepo, ILoggerServis logger, IProizvodnjaServisi proizvodnjaServis)
        {
            _biljkaRepo = biljkaRepo;
            _parfemRepo = parfemRepo;
            _logger = logger;
            _proizvodnjaServis = proizvodnjaServis;
        }

        public Parfem PreradiBiljkuUParfem(Guid biljkaId, TipParfema tip)
        {
            var biljka = _biljkaRepo.GetById(biljkaId);

            if (biljka == null)
                throw new Exception("Biljka ne postoji.");

            if (biljka.Stanje != StanjeBiljke.Ubrana)
                throw new Exception("Biljka mora biti ubrana.");

            string nazivParfema = $"Parfem od {biljka.OpstiNaziv}";

            var parfem = _parfemRepo.SviParfemi().FirstOrDefault(p => p.Naziv == nazivParfema && p.Tip == tip);

            if (parfem != null)
            {
               
                parfem.KolicinaNaStanju++;
                _parfemRepo.Sacuvaj();
            }
            else
            {
               
                parfem = new Parfem
                {
                    Id = Guid.NewGuid(),
                    Naziv = nazivParfema,
                    Tip = tip,
                    NetoKolicinaMl = 50,
                    RokTrajanja = DateTime.Now.AddYears(2),
                    KolicinaNaStanju = 1
                };

                _parfemRepo.DodajParfem(parfem);
                _parfemRepo.Sacuvaj();
            }

            biljka.Stanje = StanjeBiljke.Preradjenja;
            _biljkaRepo.Update(biljka);

            _logger.Log(TipEvidencije.INFO,$"Biljka {biljka.OpstiNaziv} prerađena u parfem {parfem.Naziv}. Trenutna količina: {parfem.KolicinaNaStanju}"
            );

            return parfem;
        }

        private void BalansirajJacinuAkoTreba(Biljka preradjenaBiljka)
        {
            const double granica = 4.00;

            if (preradjenaBiljka.JacinaAromaticnihUlja <= granica)
                return;

            
            double odstupanje = preradjenaBiljka.JacinaAromaticnihUlja - granica;
            int procenatOdstupanja = (int)Math.Round(odstupanje * 100); 

            _logger.Log(TipEvidencije.WARNING,
                $"Prekoračena jačina ulja ({preradjenaBiljka.JacinaAromaticnihUlja:F2} > 4.00). " +
                $"Pokrećem balansiranje (odstupanje ~ {procenatOdstupanja}%).");

            var nova = _proizvodnjaServis.ZasadiNovuBiljku(
                preradjenaBiljka.OpstiNaziv,
                preradjenaBiljka.LatinskiNaziv,
                preradjenaBiljka.ZemljaPorekla,
                true
            );

             
            int promenaProc = procenatOdstupanja - 100; 
            _proizvodnjaServis.PromijeniJacinuAromaticnihUlja(nova.Id, promenaProc);

            _logger.Log(TipEvidencije.INFO,
                $"Balansiranje završeno. Nova biljka (Id={nova.Id}) je podešena za {promenaProc}%.");
        }

    }
}
