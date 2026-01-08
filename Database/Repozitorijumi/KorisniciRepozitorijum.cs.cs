using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;

namespace Database.Repozitorijumi
{
    public class KorisniciRepozitorijum : IKorisniciRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public KorisniciRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Korisnik DodajKorisnika(Korisnik korisnik)
        {
            korisnik.Id = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            bazaPodataka.Tabele.Korisnici.Add(korisnik);
            bazaPodataka.SacuvajPromene();
            return korisnik;
        }

        public Korisnik? PronadjiKorisnikaPoKorisnickomImenu(string korisnickoIme)
        {
            return bazaPodataka.Tabele.Korisnici
                .FirstOrDefault(k => k.KorisnickoIme == korisnickoIme);
        }

        public IEnumerable<Korisnik> SviKorisnici()
        {
            return bazaPodataka.Tabele.Korisnici;
        }
    }
}
