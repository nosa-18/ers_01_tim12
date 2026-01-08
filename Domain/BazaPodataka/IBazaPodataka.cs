namespace Domain.BazaPodataka
{
    public interface IBazaPodataka
    {
        TabeleBazaPodataka Tabele { get; }
        void SacuvajPromene();
    }
}
