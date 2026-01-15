using Domain.Modeli;
using Domain.Servisi;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Meni
{
    public class FiskalniRacuniMeni
    {
        private readonly IProdajaServis prodajaServis;

        public FiskalniRacuniMeni(IProdajaServis prodajaServis1)
        {
            prodajaServis = prodajaServis1;
        }

        public void Prikazi()
        {
            Console.Clear();
            Console.WriteLine("=== PREGLED SVIH FISKALNIH RAČUNA ===");

            var racuni = prodajaServis.SviFiskalniRacuni().ToList();

            if (!racuni.Any())
            {
                Console.WriteLine("Nema fiskalnih računa.");
                Console.WriteLine("Enter za nastavak...");
                Console.ReadLine();
                return;
            }

            foreach (var r in racuni)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"ID: {r.Id}");
                Console.WriteLine($"Datum: {r.DatumKreiranja:dd.MM.yyyy HH:mm:ss}");
                Console.WriteLine($"Tip prodaje: {r.TipProdaje}");
                Console.WriteLine($"Način plaćanja: {r.NacinPlacanja}");
                Console.WriteLine($"Ukupan iznos: {r.UkupanIznos}");
                Console.WriteLine($"Broj stavki: {r.Stavke?.Count ?? 0}");
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Enter za nastavak...");
            Console.ReadLine();
        }
    }
}
