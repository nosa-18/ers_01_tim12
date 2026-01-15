using Domain.Enumeracije;
using Domain.Modeli;

namespace Presentation.Meni
{
    public class OpcijeMeni
    {

        private readonly Korisnik korisnik;

        private readonly ProdajaMeni prodajaMeni;

        private readonly ProizvodnjaMeni proizvodnjaMeni;

        private readonly PreradaMeni preradaMeni;

        private readonly PakovanjeMeni pakovanjeMeni;

        private readonly FiskalniRacuniMeni fiskalniRacuniMeni;


        public OpcijeMeni(Korisnik korisnik,ProdajaMeni prodajaMeni ,ProizvodnjaMeni proizvodnjaMeni, PreradaMeni preradaMeni, PakovanjeMeni pakovanjeMeni, FiskalniRacuniMeni fiskalniRacuniMeni)
        {
            this.korisnik = korisnik;
            this.prodajaMeni = prodajaMeni;
            this.proizvodnjaMeni = proizvodnjaMeni;
            this.preradaMeni = preradaMeni;
            this.pakovanjeMeni = pakovanjeMeni;
            this.fiskalniRacuniMeni = fiskalniRacuniMeni;

        }

        public void PrikaziMeni()
        {
            bool kraj = false;

            while (!kraj)
            {
                Console.Clear();
                Console.WriteLine("============================================ MENI ============================================");
                Console.WriteLine("1) Prodaja parfema");
                Console.WriteLine("2) Proizvodnja");
                Console.WriteLine("3) Prerada biljaka");
                Console.WriteLine("4) Pakovanje parfema u ambalažu");


                if (korisnik.Uloga == TipKorisnika.MenadzerProdaje)
                {
                    Console.WriteLine("5) Pregled svih fiskalnih računa");
                }

                Console.WriteLine("0) Odjava");
                Console.Write("Izbor: ");

                string izbor = Console.ReadLine() ?? "";

                switch (izbor)
                {
                    case "1":
                        prodajaMeni.PrikaziMeni();
                        break;

                    case "2":
                        proizvodnjaMeni.PrikaziMeni();
                        break;

                    case "3":
                        preradaMeni.PrikaziMeni();
                        break;

                    case "4":
                        pakovanjeMeni.PrikaziMeni();
                        break;


                    case "5":
                        if (korisnik.Uloga == TipKorisnika.MenadzerProdaje)
                        {
                            fiskalniRacuniMeni.Prikazi();
                        }
                        else
                        {
                            Console.WriteLine("Nemate pravo pristupa ovoj opciji.");
                            Console.ReadLine();
                        }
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
