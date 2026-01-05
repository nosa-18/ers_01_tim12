using Domain.Modeli;
using Domain.Servisi;
using Domain.Enumeracije;

namespace Presentation.Authentifikacija
{
    public class AutentifikacioniMeni
    {
        private readonly IAutentifikacijaServis autentifikacijaServis;

        public AutentifikacioniMeni(IAutentifikacijaServis autentifikacijaServis)
        {
            this.autentifikacijaServis = autentifikacijaServis;
        }

        public int IzborPocetnogMenija()
        {
            Console.WriteLine("1) Prijava");
            Console.WriteLine("2) Registracija");
            Console.WriteLine("0) Izlaz");
            Console.Write("Izbor: ");
            if (int.TryParse(Console.ReadLine(), out int izbor))
                return izbor;
            return -1;
        }

        public bool TryLogin(out Korisnik korisnik)
        {
            korisnik = new Korisnik();
            bool uspesnaPrijava = false;
            string? korisnickoIme = "", lozinka = "";

            Console.Write("Korisničko ime: ");
            korisnickoIme = Console.ReadLine() ?? "";

            Console.Write("Lozinka: ");
            lozinka = Console.ReadLine() ?? "";

            (uspesnaPrijava, korisnik) = autentifikacijaServis.Prijava(korisnickoIme.Trim(), lozinka.Trim());

            return uspesnaPrijava;
        }

        public bool TryRegister(out Korisnik korisnik)
        {
            korisnik = new Korisnik();

            Console.Write("Novo korisničko ime: ");
            string korisnickoIme = Console.ReadLine() ?? "";

            Console.Write("Nova lozinka: ");
            string lozinka = Console.ReadLine() ?? "";

            Console.Write("Ime i prezime: ");
            string imePrezime = Console.ReadLine() ?? "";

            Console.Write("Uloga (0 = MenadzerProdaje, 1 = Prodavac): ");
            int ulogaInt = int.TryParse(Console.ReadLine(), out int x) ? x : 1;

            var novi = new Korisnik(korisnickoIme.Trim(), lozinka.Trim(), imePrezime.Trim(), (TipKorisnika)ulogaInt);

            var (uspeh, k) = autentifikacijaServis.Registracija(novi);
            korisnik = k;
            return uspeh;
        }
    }
}
