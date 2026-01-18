using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class PreradaMeni
    {
        private readonly IPreradaServis _preradaServis;
        private readonly IBiljkaRepozitorijum _biljkaRepo;

        public PreradaMeni(IPreradaServis preradaServis, IBiljkaRepozitorijum biljkaRepo)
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
                Pauza();
                return;
            }

            Console.WriteLine("Dostupne biljke:");
            for (int i = 0; i < ubranaBiljke.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {ubranaBiljke[i].OpstiNaziv}");
            }

            Console.Write("\nIzaberite broj biljke: ");
            string unos = Console.ReadLine() ?? "";

            if (!int.TryParse(unos, out int izbor) ||
                izbor < 1 || izbor > ubranaBiljke.Count)
            {
                Console.WriteLine("Neispravan izbor.");
                Pauza();
                return;
            }

            var izabranaBiljka = ubranaBiljke[izbor - 1];

            Console.WriteLine("\nIzaberite tip parfema:");
            Console.WriteLine("1) Parfem");
            Console.WriteLine("2) Kolonjska voda");
            Console.Write("Izbor: ");

            string izborTipa = Console.ReadLine() ?? "";
            TipParfema tip = izborTipa == "2" ? TipParfema.KolonjskaVoda : TipParfema.Parfem;

            var parfem = _preradaServis.PreradiBiljkuUParfem(izabranaBiljka.Id, tip);
            if (parfem.Id == Guid.Empty)
            {
                Console.WriteLine("Prerada nije uspela.");
            }
            else
            {
                Console.WriteLine("\nPrerada uspešna!");
                Console.WriteLine($"Naziv: {parfem.Naziv}");
                Console.WriteLine($"Tip: {parfem.Tip}");
            }

            Pauza();
        }

        private void Pauza()
        {
            Console.WriteLine();
            Console.WriteLine("Pritisnite Enter za nastavak...");
            Console.ReadLine();
        }
    }
}
