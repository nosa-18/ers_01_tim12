using Domain.Enumeracije;

namespace Domain.Servisi
{
    public interface ILoggerServis
    {
        public bool EvidentirajDogadjaj(TipEvidencije tip, string poruka);

        public bool Log(TipEvidencije tip, string poruka);
    }
}
