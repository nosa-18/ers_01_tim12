using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

            if (!Enum.TryParse<TipParfema>(tipStr, true, out TipParfema tip))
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

            try
            {
                var ambalaza = _pakovanjeServis.SpakujParfeme(tip, kolicina);
                Console.WriteLine($"Parfemi su uspešno spakovani.");
                Console.WriteLine($"ID ambalaže: {ambalaza.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška: {ex.Message}");
            }

            Pauza();
        }

        private void PosaljiAmbalazuUSkladiste()
        {
            Console.Clear();
            Console.WriteLine("=== SLANJE AMBALAŽE U SKLADIŠTE ===");

            try
            {
                
                var ambalaza = _pakovanjeServis.PoslajiAmbalazuUSkladiste();

                Console.WriteLine($"Ambalaža {ambalaza.Id} je uspešno poslata u skladište.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška: {ex.Message}");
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

