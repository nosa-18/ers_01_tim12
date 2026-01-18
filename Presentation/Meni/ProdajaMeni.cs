using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Services.ProdajaServisi;

namespace Presentation.Meni
{
    public class ProdajaMeni
    {
        private readonly IKatalogParfemaServis _katalogServis;
        private readonly IProdajaServis _prodajaServis;

        public ProdajaMeni(
            IKatalogParfemaServis katalogServis,
            IProdajaServis prodajaServis)
        {
            _katalogServis = katalogServis;
            _prodajaServis = prodajaServis;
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
                        PrikaziKatalog();
                        break;

                    case "2":
                        Prodaja();
                        break;

                    case "0":
                        izlaz = true;
                        break;

                    default:
                        Console.WriteLine("Pogrešan izbor.");
                        Pauza();
                        break;
                }
            }
        }
        private void PrikaziKatalog()
        {
            Console.Clear();
            Console.WriteLine("=== KATALOG PARFEMA ===\n");

            var parfemi = _katalogServis.PrikaziKatalog();

            if (!parfemi.Any())
            {
                Console.WriteLine("Nema parfema na stanju.");
                Pauza();
                return;
            }

            for (int i = 0; i < parfemi.Count; i++)
            {
                var p = parfemi[i];
                Console.WriteLine(
                    $"{i + 1}) {p.Naziv} | {p.Tip} | Na stanju: {p.KolicinaNaStanju}"
                );
            }

            Pauza();
        }
        private void Prodaja()
        {
           
            Console.Clear();
            Console.WriteLine("=== PRODAJA PARFEMA ===\n");

            var parfemi = _katalogServis.PrikaziKatalog();

            if (!parfemi.Any())
            {
                Console.WriteLine("Nema parfema za prodaju.");
                Pauza();
                return;
            }

            for (int i = 0; i < parfemi.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}) {parfemi[i].Naziv} | Na stanju: {parfemi[i].KolicinaNaStanju}"
                );
            }

            Console.Write("\nIzaberite parfem (redni broj): ");
            if (!int.TryParse(Console.ReadLine(), out int rb) ||
                rb < 1 || rb > parfemi.Count)
            {
                Console.WriteLine("Neispravan izbor.");
                Pauza();
                return;
            }

            var parfem = parfemi[rb - 1]; 

            Console.Write("Unesite količinu: ");
            if (!int.TryParse(Console.ReadLine(), out int kolicina) || kolicina <= 0)
            {
                Console.WriteLine("Neispravna količina.");
                Pauza();
                return;
            }
            var tipProdaje = IzaberiTipProdaje();
            var nacinPlacanja = IzaberiNacinPlacanja();

            bool uspeh = _prodajaServis.ProdajParfem(parfem.Id, kolicina);

            Console.WriteLine(
                uspeh ? "Prodaja uspešna." : "Prodaja nije uspela."
            );

            var stavke = new List<StavkaRacuna>
            {
                new StavkaRacuna(
                    parfem.Id,
                    kolicina,
                    parfem.Cena
                )
            };

            var racun = _prodajaServis.KreirajFiskalniRacun(
                stavke,
                tipProdaje,
                nacinPlacanja
            );

            if (racun.Stavke == null || racun.Stavke.Count == 0)
            {
                Console.WriteLine("Greška prilikom kreiranja fiskalnog računa.");
                Pauza();
                return;
            }


            Console.WriteLine("Prodaja uspešno izvršena.");
            Console.WriteLine("=== FISKALNI RAČUN ===");
            Console.WriteLine($"Tip prodaje: {racun.TipProdaje}");
            Console.WriteLine($"Način plaćanja: {racun.NacinPlacanja}");
            Console.WriteLine($"Ukupan iznos: {racun.UkupanIznos}");

            Console.WriteLine("Stavke:");
            foreach (var s in racun.Stavke)
            {
                Console.WriteLine(
                    $"- {parfem.Naziv} x{s.Kolicina} = {s.CenaPoKomadu * s.Kolicina}"
                );
            }


            Pauza();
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

        private void Pauza()
        {
            Console.WriteLine();
            Console.WriteLine("Pritisnite Enter za nastavak...");
            Console.ReadLine();
        }
    }
}
