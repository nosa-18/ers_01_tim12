using Domain.Modeli;

namespace Domain.BazaPodataka
{
    public class TabeleBazaPodataka
    {
        public List<Korisnik> Korisnici { get; set; } = new();
        public List<Biljka> Biljke { get; set; } = new();
        public List<Parfem> Parfemi { get; set; } = new();
        public List<Ambalaza> Ambalaze { get; set; } = new();
        public List<Skladiste> Skladista { get; set; } = new();
        public List<FiskalniRacun> FiskalniRacuni { get; set; } = new();

        public TabeleBazaPodataka() { }
    }
}
