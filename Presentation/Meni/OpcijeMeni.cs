using Domain.Enumeracije;
using Domain.Modeli;

namespace Presentation.Meni
{
    public class OpcijeMeni
    {

        private readonly Korisnik korisnik;

        public OpcijeMeni(Korisnik korisnik)
        {
            this.korisnik = korisnik;
        }

        public void PrikaziMeni()
        {
            bool kraj = false;

            while (!kraj)
            {
                Console.Clear();
                Console.WriteLine("============================================ MENI ============================================");
                Console.WriteLine("1) Prodaja parfema");

                if (korisnik.Uloga == TipKorisnika.MenadzerProdaje)
                {
                    Console.WriteLine("2) Pregled svih fiskalnih računa");
                }

                Console.WriteLine("0) Odjava");
                Console.Write("Izbor: ");

                string izbor = Console.ReadLine() ?? "";

                switch (izbor)
                {
                    case "1":
                        Console.WriteLine("TODO: prodaja parfema");
                        Console.ReadLine();
                        break;

                    case "2":
                        if (korisnik.Uloga == TipKorisnika.MenadzerProdaje)
                        {
                            Console.WriteLine("TODO: pregled svih fiskalnih računa");
                        }
                        else
                        {
                            Console.WriteLine("Nemate pravo pristupa ovoj opciji.");
                        }
                        Console.ReadLine();
                        break;

                    case "0":
                        kraj = true;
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
