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
            Console.Clear();
            Console.WriteLine("=== Pakovanje parfema u ambalažu ===");

            Console.Write("Unesi tip parfema : ");
            string tipStr = Console.ReadLine() ?? "";

            if (!Enum.TryParse<TipParfema>(tipStr, true, out var tip))
            {
                Console.WriteLine("Nepoznat tip parfema.");
                Console.ReadLine();
                return;
            }

            Console.Write("Unesi količinu parfema za pakovanje: ");
            if (!int.TryParse(Console.ReadLine(), out int kolicina) || kolicina <= 0)
            {
                Console.WriteLine("Neispravna količina.");
                Console.ReadLine();
                return;
            }

            try
            {
                var ambalaza = _pakovanjeServis.SpakujParfeme(tip, kolicina);
                Console.WriteLine($"Uspešno spakovano! Ambalaža ID: {ambalaza.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška: {ex.Message}");
            }

            Console.WriteLine("Enter za nastavak...");
            Console.ReadLine();
        }
     }
}
