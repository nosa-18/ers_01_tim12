using Domain.BazaPodataka;

namespace Database.BazaPodataka
{
    public class InMemoryBazaPodataka : IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; private set; }

        public InMemoryBazaPodataka()
        {
            Tabele = new TabeleBazaPodataka();
        }

        public bool SacuvajPromene() {
            return true;
        }
    }
}
