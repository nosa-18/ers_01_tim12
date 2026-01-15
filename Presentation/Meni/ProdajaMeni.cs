using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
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
        private readonly IParfemRepozitorijum parfemRepo;

        public ProdajaMeni(IProdajaServis prodajaServis,KatalogParfemaMeni katalogParfemaMeni, IParfemRepozitorijum parfemRepo)
        {
            this.prodajaServis = prodajaServis;
            this.katalogParfemaMeni=katalogParfemaMeni;
            this.parfemRepo=parfemRepo;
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
                        string unosId = Console.ReadLine() ?? "";

                        if (!Guid.TryParse(unosId, out Guid parfemId))
                        {
                            Console.WriteLine("Neispravan format ID-a.");
                            Console.WriteLine("Enter za nastavak...");
                            Console.ReadLine();
                            return;
                        }

                        Console.Write("Unesite količinu: ");
                        if (!int.TryParse(Console.ReadLine(), out int kolicina) || kolicina <= 0)
                        {
                            Console.WriteLine("Neispravna količina.");
                            Console.WriteLine("Enter za nastavak...");
                            Console.ReadLine();
                            return;
                        }

                        try
                        {
                            var tipProdaje = IzaberiTipProdaje();
                            var nacinPlacanja = IzaberiNacinPlacanja();

                            prodajaServis.ProdajParfem(parfemId, kolicina);

                            var parfem = parfemRepo.SviParfemi()
                                .FirstOrDefault(p => p.Id == parfemId);

                            if (parfem == null)
                                throw new Exception("Parfem sa tim ID-jem ne postoji.");

                            var stavke = new List<StavkaRacuna>
                                {
                                    new StavkaRacuna
                                        {
                                            ParfemId = parfem.Id,
                                            Kolicina = kolicina,
                                            CenaPoKomadu = parfem.Cena
                                          }
                                 };


                            var racun = prodajaServis.KreirajFiskalniRacun(
                                stavke,
                                tipProdaje,
                                nacinPlacanja
                            );

                            Console.WriteLine("Prodaja uspešno izvršena.");
                            Console.WriteLine("=== FISKALNI RAČUN ===");
                            Console.WriteLine($"Tip prodaje: {racun.TipProdaje}");
                            Console.WriteLine($"Način plaćanja: {racun.NacinPlacanja}");
                            Console.WriteLine($"Ukupan iznos: {racun.UkupanIznos}");
                            Console.WriteLine("Stavke:");
                            foreach (var s in racun.Stavke)
                            {
                                Console.WriteLine($"- {s.ParfemId} x{s.Kolicina} = {s.CenaPoKomadu * s.Kolicina}");
                            }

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

        private TipProdaje IzaberiTipProdaje()
        {
            Console.WriteLine("Izaberite tip prodaje:");
            Console.WriteLine("1 - Maloprodaja");
            Console.WriteLine("2 - Veleprodaja");

            while (true)
            {
                string unos = Console.ReadLine() ?? "";
                if (unos == "1") return TipProdaje.Maloprodaja;
                if (unos == "2") return TipProdaje.Veleprodaja;

                Console.WriteLine("Pogrešan unos, pokušajte ponovo:");
            }
        }

        private NacinPlacanja IzaberiNacinPlacanja()
        {
            Console.WriteLine("Izaberite način plaćanja:");
            Console.WriteLine("1 - Gotovina");
            Console.WriteLine("2 - Kartica");
            Console.WriteLine("3 - Online");

            while (true)
            {
                string unos = Console.ReadLine() ?? "";
                if (unos == "1") return NacinPlacanja.Gotovina;
                if (unos == "2") return NacinPlacanja.Kartica;
                if (unos == "3") return NacinPlacanja.Online;

                Console.WriteLine("Pogrešan unos, pokušajte ponovo:");
            }
        }
    }
}

