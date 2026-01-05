using Domain.Modeli;
using Domain.Servisi;
using Domain.Repozitorijumi;

namespace Services.AutenftikacioniServisi
{
    public class AutentifikacioniServis : IAutentifikacijaServis
    {
        // TODO: Add necessary dependencies (e.g., user repository) via dependency injection

        private readonly IKorisniciRepozitorijum korisniciRepo;

        public AutentifikacioniServis(IKorisniciRepozitorijum korisniciRepo1)
        {
            korisniciRepo = korisniciRepo1;
        }

        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {
            // TODO: Implement login method
            if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrWhiteSpace(lozinka))
                return (false, new Korisnik());

            var korisnik = korisniciRepo.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme);

            
            if (string.IsNullOrEmpty(korisnik.KorisnickoIme))
                return (false, new Korisnik());

            if (korisnik.Lozinka != lozinka)
                return (false, new Korisnik());

            return (true, korisnik);
        }

        public (bool, Korisnik) Registracija(Korisnik noviKorisnik)
        {
            if (noviKorisnik == null ||
                string.IsNullOrWhiteSpace(noviKorisnik.KorisnickoIme) ||
                string.IsNullOrWhiteSpace(noviKorisnik.Lozinka) ||
                string.IsNullOrWhiteSpace(noviKorisnik.ImePrezime))
            {
                return (false, new Korisnik());
            }

            var postojeci = korisniciRepo.PronadjiKorisnikaPoKorisnickomImenu(noviKorisnik.KorisnickoIme);

            if (!string.IsNullOrEmpty(postojeci.KorisnickoIme))
                return (false, new Korisnik()); 

            var dodat = korisniciRepo.DodajKorisnika(noviKorisnik);
            
            if (string.IsNullOrEmpty(dodat.KorisnickoIme))
                return (false, new Korisnik());

            return (true, dodat);
        }

    }
}
