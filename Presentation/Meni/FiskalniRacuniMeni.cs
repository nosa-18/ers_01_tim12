using Domain.Modeli;
using Domain.Servisi;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Repozitorijumi;


namespace Presentation.Meni
{
    public class FiskalniRacuniMeni
    {
        private readonly IProdajaServis prodajaServis;
        private readonly IParfemRepozitorijum parfemRepo;


        public FiskalniRacuniMeni(IProdajaServis prodajaServis1,IParfemRepozitorijum parfemRepo1)
        {
            prodajaServis = prodajaServis1;
            parfemRepo = parfemRepo1;
        }


        public void Prikazi()
        {
            Console.Clear();
            Console.WriteLine("=== PREGLED SVIH FISKALNIH RAČUNA ===");

            var racuni = prodajaServis.SviFiskalniRacuni().ToList();
            var parfemi = parfemRepo.SviParfemi();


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
                Console.WriteLine("Stavke:");

                if (r.Stavke == null || !r.Stavke.Any())
                {
                    Console.WriteLine("  (nema stavki)");
                }
                else
                {
                    foreach (var s in r.Stavke)
                    {
                        var parfem = parfemi.FirstOrDefault(p => p.Id == s.ParfemId);

                        string naziv = parfem != null
                            ? parfem.Naziv
                            : $"Nepoznat parfem ({s.ParfemId})";

                        double iznos = s.Kolicina * s.CenaPoKomadu;

                        Console.WriteLine($"  - {naziv} x{s.Kolicina} = {iznos}");
                    }
                }

            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Enter za nastavak...");
            Console.ReadLine();
        }
    }
}
