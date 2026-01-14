using Domain.Servisi;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Meni
{
    public class ProdajaMeni
    {
        private readonly IProdajaServis prodajaServis;
        private readonly KatalogParfemaMeni katalogParfemaMeni;

        public ProdajaMeni(IProdajaServis prodajaServis,KatalogParfemaMeni katalogParfemaMeni)
        {
            this.prodajaServis = prodajaServis;
            this.katalogParfemaMeni=katalogParfemaMeni;
        }
        public void PrikaziMeni()
        {
            bool izlaz = false;

            while (!izlaz)
            {
                Console.Clear();
                Console.WriteLine("=== PRODAJA PARFEMA ===");
                Console.WriteLine("1) Prikaz kataloga parfema");
                Console.WriteLine("2) Prodaja parfema");
                Console.WriteLine("0) Nazad");
                Console.Write("Izbor: ");

                string izbor = Console.ReadLine() ?? "";

                switch (izbor)
                {
                    case "1":
                        katalogParfemaMeni.PrikaziKatalog();
                        break;

                    case "2":
                        Console.Write("Unesi ID parfema: ");
                        Guid id = Guid.Parse(Console.ReadLine());

                        Console.Write("Unesi količinu: ");
                        int kolicina = int.Parse(Console.ReadLine());

                        try
                        {
                            prodajaServis.ProdajParfem(id, kolicina);
                            Console.WriteLine("Prodaja uspešno izvršena.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        Console.WriteLine("ENTER za nastavak");
                        Console.ReadLine();
                        break;

                    case "0":
                        izlaz = true;
                        break;

                    default:
                        Console.WriteLine("Pogrešan izbor.");
                        Console.ReadLine();
                        break;
                }
            }

        }
    }
}

