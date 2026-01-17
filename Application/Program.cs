using Database;
using Database.BazaPodataka;
using Database.Repozitorijumi;
using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Presentation.Authentifikacija;
using Presentation.Meni;
using Services;
using Services.AutenftikacioniServisi;
using Services.Skladiste;
using Services.LoggerServisi;
using Services.PreradaServisi;
using Services.PakovanjeServisi;
using Services.ProdajaServisi;
using Services.KatalogParfemaServisi;
using Services.ProizvodnjaServisi;



namespace Loger_Bloger
{
    public class Program
    {
        public static void Main()
        {
            // Baza podataka
            IBazaPodataka bazaPodataka = new JsonBazaPodataka();


            // Repozitorijumi
            IKorisniciRepozitorijum korisniciRepozitorijum = new KorisniciRepozitorijum(bazaPodataka);

            IBiljkaRepozitorijum biljkaRepozitorijum = new BiljkaRepozitorijum(bazaPodataka);
            IParfemRepozitorijum parfemRepozitorijum = new ParfemRepozitorijum(bazaPodataka);
            IAmbalazaRepozitorijum ambalazaRepozitorijum = new AmbalazaRepozitorijum(bazaPodataka);
            ISkladisteRepozitorijum skladisteRepozitorijum = new SkladisteRepozitorijum(bazaPodataka);
            IFiskalniRacuniRepozitorijum fiskalniRacuniRepo = new FiskalniRacuniRepozitorijum(bazaPodataka);



            ILoggerServis loggerServis = new LoggerServis();
            IProizvodnjaServis proizvodnjaServis = new ProizvodnjaServis(biljkaRepozitorijum, loggerServis);
            IPreradaServis preradaServis = new PreradaServis(biljkaRepozitorijum, parfemRepozitorijum, loggerServis,proizvodnjaServis);
            IProdajaServis prodajaServis = new ProdajaServis(parfemRepozitorijum, fiskalniRacuniRepo, loggerServis);
            IKatalogParfemaServis katalogParfemaServis = new KatalogParfemaServis(parfemRepozitorijum, loggerServis);
            KatalogParfemaMeni katalogParfemaMeni = new KatalogParfemaMeni(katalogParfemaServis);
            //Pocetni podaci
            var pocetni = new PocetniPodaci(korisniciRepozitorijum, skladisteRepozitorijum, biljkaRepozitorijum, loggerServis);
            pocetni.Pokreni();


            // Servisi
            IAutentifikacijaServis autentifikacijaServis = new AutentifikacioniServis(korisniciRepozitorijum, loggerServis); // TODO: Pass necessary dependencies
            // TODO: Add other necessary services

           
            

            // Prezentacioni sloj
            AutentifikacioniMeni am = new AutentifikacioniMeni(autentifikacijaServis);
            Korisnik prijavljen = new Korisnik();

            while (true)
            {
                Console.Clear();
                int izbor = am.IzborPocetnogMenija();

                if (izbor == 0) return;

                if (izbor == 1)
                {
                    while (!am.TryLogin(out prijavljen))
                    {
                        Console.WriteLine("Pogrešno korisničko ime ili lozinka. Pokušajte ponovo.");
                    }
                    break;
                }
                else if (izbor == 2)
                {
                    if (am.TryRegister(out var novi))
                        Console.WriteLine("Registracija uspešna! Sada se prijavi.");
                    else
                        Console.WriteLine("Registracija neuspešna (možda je username zauzet).");

                    Console.WriteLine("Enter za nastavak...");
                    Console.ReadLine();
                }
            }
            Console.Clear();
            Console.WriteLine($"Uspešno ste prijavljeni kao: {prijavljen.ImePrezime} ({prijavljen.Uloga})");

            ISkladisteServis skladisteServis;

            if (prijavljen.Uloga == TipKorisnika.MenadzerProdaje)
            {
                skladisteServis = new DistribucioniCentarServis(loggerServis);
            }
            else
            {
                skladisteServis = new MagacinServis(loggerServis);
            }

            IPakovanjeServis pakovanjeServis = new PakovanjeServis(parfemRepozitorijum, ambalazaRepozitorijum, loggerServis, skladisteServis);


            var proizvodnjaMeni = new ProizvodnjaMeni(proizvodnjaServis);
            var preradaMeni = new PreradaMeni(preradaServis, biljkaRepozitorijum);
            var pakovanjeMeni = new PakovanjeMeni(pakovanjeServis);
            var prodajaMeni = new ProdajaMeni(prodajaServis,katalogParfemaMeni, parfemRepozitorijum);
            var fiskalniRacuniMeni = new FiskalniRacuniMeni(prodajaServis);


            var meni = new OpcijeMeni(prijavljen,prodajaMeni, proizvodnjaMeni,preradaMeni,pakovanjeMeni,fiskalniRacuniMeni);
            meni.PrikaziMeni();

         
        }
    }
}
