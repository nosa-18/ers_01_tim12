using System.Text.Json;
using Domain.BazaPodataka;

namespace Database
{
    public class JsonBazaPodataka : IBazaPodataka
    {
        private static readonly string Putanja =
            Path.Combine(AppContext.BaseDirectory, "baza.json");

        public TabeleBazaPodataka Tabele { get; private set; }

        public JsonBazaPodataka()
        {

            if (File.Exists(Putanja))
            {
                string json = File.ReadAllText(Putanja);
                Tabele = JsonSerializer.Deserialize<TabeleBazaPodataka>(json)
                         ?? new TabeleBazaPodataka();
            }
            else
            {
                Tabele = new TabeleBazaPodataka();
                SacuvajPromene();
            }
        }

        public void SacuvajPromene()
        {
            string json = JsonSerializer.Serialize(
                Tabele,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(Putanja, json);
        }
    }
}
