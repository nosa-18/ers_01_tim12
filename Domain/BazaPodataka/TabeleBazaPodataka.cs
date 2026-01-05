using Domain.Modeli;

namespace Domain.BazaPodataka
{
    public class TabeleBazaPodataka
    {
        public List<Korisnik> Korisnici { get; set; } = [];
        // TODO: Add other database tables as needed

        public TabeleBazaPodataka() { }



        public List<Biljka> Biljke { get; set; } = new();
        public List<Parfem> Parfemi { get; set; } = new();
        public List<Ambalaza> Ambalaze { get; set; } = new();
        public List<Skladiste> Skladista { get; set; } = new();
    }
}
