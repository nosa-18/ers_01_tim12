using Domain.Enumeracije;
using Domain.Servisi;

namespace Presentation.Meni
{
    public class PakovanjeMeni
    {
        private readonly IPakovanjeServis _pakovanjeServis;

        public PakovanjeMeni(IPakovanjeServis pakovanjeServis)
        {
            _pakovanjeServis = pakovanjeServis;
        }

        public void PrikaziMeni()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PAKOVANJE PARFEMA ===");
                Console.WriteLine("1. Spakuj parfeme u ambalažu");
                Console.WriteLine("2. Pošalji ambalažu u skladište");
                Console.WriteLine("0. Nazad");
                Console.Write("Izaberite opciju: ");

                string izbor = Console.ReadLine() ?? "";

                switch (izbor)
                {
                    case "1":
                        SpakujParfeme();
                        break;

                    case "2":
                        PosaljiAmbalazuUSkladiste();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Nepoznata opcija.");
                        Pauza();
                        break;
                }
            }
        }

        private void SpakujParfeme()
        {
            Console.Clear();
            Console.WriteLine("=== SPAKOVANJE PARFEMA ===");

            Console.Write("Unesite tip parfema (Parfem / KolonjskaVoda): ");
            string tipStr = Console.ReadLine() ?? "";

            if (!Enum.TryParse(tipStr, true, out TipParfema tip))
            {
                Console.WriteLine("Neispravan tip parfema.");
                Pauza();
                return;
            }

            Console.Write("Unesite količinu parfema za pakovanje: ");
            if (!int.TryParse(Console.ReadLine(), out int kolicina) || kolicina <= 0)
            {
                Console.WriteLine("Neispravna količina.");
                Pauza();
                return;
            }

            var ambalaza = _pakovanjeServis.SpakujParfeme(tip, kolicina);

            if (ambalaza.Id == Guid.Empty)
            {
                Console.WriteLine("Pakovanje nije uspelo. Proverite dostupnost parfema.");
            }
            else
            {
                Console.WriteLine("Parfemi su uspešno spakovani.");
                Console.WriteLine($"ID ambalaže: {ambalaza.Id}");
            }

            Pauza();
        }

        private void PosaljiAmbalazuUSkladiste()
        {
            Console.Clear();
            Console.WriteLine("=== SLANJE AMBALAŽE U SKLADIŠTE ===");

            var ambalaza = _pakovanjeServis.PosaljiAmbalazuUSkladiste();

            if (ambalaza.Id == Guid.Empty)
            {
                Console.WriteLine("Nema spakovane ambalaže za slanje.");
            }
            else
            {
                Console.WriteLine($"Ambalaža {ambalaza.Id} je uspešno poslata u skladište.");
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
