using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IKorisniciRepozitorijum
    {
        Korisnik DodajKorisnika(Korisnik korisnik);
        Korisnik? PronadjiKorisnikaPoKorisnickomImenu(string korisnickoIme);
        IEnumerable<Korisnik> SviKorisnici();
    }
}
