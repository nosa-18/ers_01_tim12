namespace Domain.BazaPodataka
{
    public interface IBazaPodataka
    {
        TabeleBazaPodataka Tabele { get; }
        bool SacuvajPromene();
    }
}
