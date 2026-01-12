using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Meni
{
    public class PreradaMeni
    {
        private readonly IPreradaServisi _preradaServis;
        private readonly IBiljkaRepozitorijum _biljkaRepo;

        public PreradaMeni(IPreradaServisi preradaServis, IBiljkaRepozitorijum biljkaRepo)
        {
            _preradaServis = preradaServis;
            _biljkaRepo = biljkaRepo;
        }

        public void PrikaziMeni()
        {
            Console.Clear();
            Console.WriteLine("===== PRERADA BILJAKA U PARFEME =====");

            var ubranaBiljke = _biljkaRepo.GetAll().Where(b => b.Stanje == StanjeBiljke.Ubrana).ToList();

            if (!ubranaBiljke.Any())
            {
                Console.WriteLine("Nema ubranih biljaka za preradu.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Dostupne biljke:");
            foreach (var b in ubranaBiljke)
            {
                Console.WriteLine($"{b.Id} - {b.OpstiNaziv}");
            }

            Console.Write("\nUnesite ID biljke: ");
            Guid biljkaId = Guid.Parse(Console.ReadLine() ?? "");

            Console.WriteLine("Izaberite tip parfema:");
            Console.WriteLine("1) Parfem");
            Console.WriteLine("2) Kolonjska voda");
            Console.Write("Izbor: ");

            string izbor = Console.ReadLine() ?? "";

            TipParfema tip = izbor == "2" ? TipParfema.KolonjskaVoda : TipParfema.Parfem;

            try
            {
                var parfem = _preradaServis.PreradiBiljkuUParfem(biljkaId, tip);

                Console.WriteLine("\nPrerada uspešna!");
                Console.WriteLine($"Naziv: {parfem.Naziv}");
                Console.WriteLine($"Tip: {parfem.Tip}");
                Console.WriteLine($"Serijski broj: {parfem.SerijskiBroj}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška: {ex.Message}");
            }

            Console.ReadLine();
        }


    }
}
