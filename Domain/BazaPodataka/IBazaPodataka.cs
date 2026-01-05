namespace Domain.BazaPodataka
{
    public interface IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; set; }

        public bool SacuvajPromene();

        public bool DodajBiljku();

        public bool DodajParfem();

        public bool DodajAmbalazu();

        public bool DodajSKladiste();


    }
}
