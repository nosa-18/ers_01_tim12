using Domain.Enumeracije;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Meni
{
    public class ProizvodnjaMeni
    {
        private readonly IProizvodnjaServisi _proizvodnjaServis;

        public ProizvodnjaMeni(IProizvodnjaServisi proizvodnjaServis)
        {
            _proizvodnjaServis = proizvodnjaServis;
        }
        
        public void PrikaziMeni()
        {
            Console.Clear();
            Console.WriteLine("===== PROIZVODNJA =====");
            Console.WriteLine("1) Sadnja nove biljke");
            Console.WriteLine("2) Promjena jačine aromatičnih ulja");
            Console.WriteLine("3) Berba biljke");
            Console.WriteLine("0) Nazad");
            Console.Write("Izbor: ");

            string izbor = Console.ReadLine() ?? "";

            switch (izbor)
            {
                case "1":
                    SadnjaBiljke();
                    break;

                case "2":
                    PromjenaJacine();
                    break;

                case "3":
                    BerbaBiljke();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Pogrešan izbor.");
                    Console.ReadLine();
                    break;
            }
        }

        private void SadnjaBiljke()
        {
            Console.Clear();
            Console.WriteLine("=== SADNJA BILJKE ===");

            Console.Write("Unesite opšti naziv: ");
            string naziv = Console.ReadLine() ?? "";

            Console.Write("Unesite latinski naziv: ");
            string latinski = Console.ReadLine() ?? "";

            Console.Write("Unesite zemlju porekla: ");
            string zemlja = Console.ReadLine() ?? "";

            var biljka = _proizvodnjaServis.ZasadiNovuBiljku(
                naziv,
                latinski,
                zemlja,
                true
            );

            Console.WriteLine();
            Console.WriteLine($"Biljka '{biljka.OpstiNaziv}' je uspješno zasađena.");
            Console.WriteLine($"Jačina ulja: {biljka.JacinaAromaticnihUlja}");
            Console.ReadLine();
        }

        private void PromjenaJacine()
        {
            Console.Clear();
            Console.WriteLine("=== PROMJENA JAČINE AROMATIČNIH ULJA ===");

            var biljke = _proizvodnjaServis.GetSveBiljke();

            if (!biljke.Any())
            {
                Console.WriteLine("Nema dostupnih biljaka.");
                Console.ReadLine();
                return;
            }

            foreach (var b in biljke)
            {
                Console.WriteLine($"{b.Id} - {b.OpstiNaziv} ({b.JacinaAromaticnihUlja})");
            }

            Console.Write("Unesite ID biljke: ");
            string unosId = Console.ReadLine() ?? "";

            if (!Guid.TryParse(unosId.Trim(), out Guid id))
            {
                Console.WriteLine("Neispravan format ID-a (GUID).");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }

            if (!biljke.Any(b => b.Id == id))
            {
                Console.WriteLine("Ne postoji biljka sa tim ID-om.");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }

            Console.Write("Unesite procenat promjene (npr. 10 ili -15): ");
            string unosProc = Console.ReadLine() ?? "";

            if (!double.TryParse(unosProc.Trim(), out double procenat))
            {
                Console.WriteLine("Neispravan unos procenta. Unesi broj (npr. 10 ili -15).");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }

            bool uspjeh = _proizvodnjaServis.PromijeniJacinuAromaticnihUlja(id, procenat);

            if (uspjeh)
                Console.WriteLine("Jačina uspješno promijenjena.");
            else
                Console.WriteLine("Greška: biljka ne postoji.");

            Console.ReadLine();
        }
        private void BerbaBiljke()
        {
            Console.Clear();
            Console.WriteLine("=== BERBA BILJKE ===");

            var biljke = _proizvodnjaServis.GetSveBiljke().Where(b => b.Stanje == StanjeBiljke.Posadjena).ToList();

            if (!biljke.Any())
            {
                Console.WriteLine("Nema posađenih biljaka za berbu.");
                Console.ReadLine();
                return;
            }
            foreach (var b in biljke)
            {
                Console.WriteLine($"{b.Id} - {b.OpstiNaziv}");
            }
            Console.Write("Unesite ID biljke za berbu: ");
            string unosId = Console.ReadLine() ?? "";

            if (!Guid.TryParse(unosId.Trim(), out Guid id))
            {
                Console.WriteLine("Neispravan format ID-a (GUID).");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }

            if (!biljke.Any(b => b.Id == id))
            {
                Console.WriteLine("Ne postoji posađena biljka sa tim ID-om.");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }


            bool uspeh = _proizvodnjaServis.UberiBiljku(id);

            Console.WriteLine(uspeh
                ? "Biljka je uspešno ubrana."
                : "Greška: biljka ne postoji ili nije u stanju za berbu.");

            Console.ReadLine();

        }

    }
}
