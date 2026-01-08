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
            ILoggerServis loggerServis = new LoggerServis();

            IBiljkaRepozitorijum biljkaRepozitorijum = new BiljkaRepozitorijum(bazaPodataka);
            IParfemRepozitorijum parfemRepozitorijum = new ParfemRepozitorijum(bazaPodataka);
            IAmbalazaRepozitorijum ambalazaRepozitorijum = new AmbalazaRepozitorijum(bazaPodataka);
            ISkladisteRepozitorijum skladisteRepozitorijum = new SkladisteRepozitorijum(bazaPodataka);

            // Servisi
            IAutentifikacijaServis autentifikacijaServis = new AutentifikacioniServis(korisniciRepozitorijum, loggerServis); // TODO: Pass necessary dependencies
            // TODO: Add other necessary services

            // Ako nema nijednog korisnika u sistemu, dodati dva nova
            if (korisniciRepozitorijum.SviKorisnici().Count() == 0)
            {
                korisniciRepozitorijum.DodajKorisnika(new Korisnik("menadzer", "123", "Menadzer Prodaje", TipKorisnika.MenadzerProdaje));
                korisniciRepozitorijum.DodajKorisnika(new Korisnik("prodavac", "123", "Prodavac 1", TipKorisnika.Prodavac));
            }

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

            var meni = new OpcijeMeni(prijavljen);
            meni.PrikaziMeni();
        }
    }
}
