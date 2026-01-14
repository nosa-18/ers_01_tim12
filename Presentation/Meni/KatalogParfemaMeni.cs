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
    public class KatalogParfemaMeni
    {
        private readonly IKatalogParfemaServis katalogServis;

        public KatalogParfemaMeni(IKatalogParfemaServis katalogServis)
        {
            this.katalogServis = katalogServis;
        }
        public void PrikaziKatalog()
        {
            Console.Clear();
            Console.WriteLine("========= KATALOG PARFEMA =========");
            var parfemi = katalogServis.PrikaziKatalog();

            if (parfemi.Count == 0)
            {
                Console.WriteLine("Nema parfema u katalogu.");
            }
            else
            {
                foreach (var p in parfemi)
                {
                    Console.WriteLine(
                        $"{p.Id} | {p.Naziv} | {p.Tip} | {p.NetoKolicinaMl}ml | Na stanju: {p.KolicinaNaStanju} | Rok: {p.RokTrajanja:dd.MM.yyyy}"
                    );
                }
            }

            Console.WriteLine("\nENTER za nazad");
            Console.ReadLine();

        }
    }

}
