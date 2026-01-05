using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.AutenftikacioniServisi
{
    public class AutentifikacioniServis : IAutentifikacijaServis
    {
        // TODO: Add necessary dependencies (e.g., user repository) via dependency injection

        private readonly IKorisniciRepozitorijum korisniciRepo;
        private readonly ILoggerServis _logger;

        public AutentifikacioniServis(IKorisniciRepozitorijum korisniciRepo1, ILoggerServis logger)
        {
            korisniciRepo = korisniciRepo1;
            _logger = logger;
        }

        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {
            // TODO: Implement login method
            if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrWhiteSpace(lozinka))
            {
                _logger.Log(
                    TipEvidencije.WARNING,
                    "Pokušaj prijave sa praznim korisničkim imenom ili lozinkom"
                );
                return (false, new Korisnik());
            }

            var korisnik = korisniciRepo.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme);

            
            if (string.IsNullOrEmpty(korisnik.KorisnickoIme))
            {
                _logger.Log(
                    TipEvidencije.ERROR,
                    $"Neuspešna prijava – korisnik ne postoji: {korisnickoIme}"
                );
                return (false, new Korisnik());
            }

            if (korisnik.Lozinka != lozinka)
            {
                _logger.Log(
                    TipEvidencije.ERROR,
                    $"Neuspešna prijava – pogrešna lozinka za korisnika: {korisnickoIme}"
                );
                return (false, new Korisnik());
            }

            _logger.Log(
                TipEvidencije.INFO,
                $"Uspešna prijava korisnika: {korisnickoIme}"
            );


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
