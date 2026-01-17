using Domain.BazaPodataka;
using Newtonsoft.Json;

namespace Database.BazaPodataka
{
    public class JsonBazaPodataka : IBazaPodataka
    {
        public TabeleBazaPodataka Tabele { get; set; }

        private const string Putanja = "baza.json";

        public JsonBazaPodataka()
        {
            try
            {
                if (File.Exists(Putanja))
                {
                    using StreamReader sr = new(Putanja);
                    string json = sr.ReadToEnd();

                    Tabele = JsonConvert.DeserializeObject<TabeleBazaPodataka>(json)
                             ?? new TabeleBazaPodataka();
                }
                else
                {
                    Tabele = new TabeleBazaPodataka();
                    SacuvajPromene();
                }
            }
            catch
            {
                Tabele = new TabeleBazaPodataka();
            }
        }

        public bool SacuvajPromene()
        {
            try
            {
                string json = JsonConvert.SerializeObject(
                    Tabele,
                    new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        Formatting = Formatting.Indented
                    });

                using StreamWriter sw = new(Putanja);
                sw.Write(json);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
