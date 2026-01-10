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
            Console.WriteLine("0) Nazad");
            Console.Write("Izbor: ");

            string izbor = Console.ReadLine() ?? "";

            switch (izbor)
            {
                case "1":
                    SadnjaBiljke();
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
    }
}
