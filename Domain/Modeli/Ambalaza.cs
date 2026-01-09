using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Ambalaza
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Naziv { get; set; } = string.Empty;
        public string AdresaPosiljaoca { get; set; } = string.Empty;
        public int SkladisteId { get; set; } = 0;
        public List<Guid> ParfemiIds { get; set; } = new();
        public StatusAmbalaza Status { get; set; }

        public Ambalaza() { }

        public Ambalaza(Guid id, string naziv, string adresaPosiljaoca, int skladisteId, List<Guid> parfemiIds, StatusAmbalaza status)
        {
            Id = id;
            Naziv = naziv;
            AdresaPosiljaoca = adresaPosiljaoca;
            SkladisteId = skladisteId;
            ParfemiIds = parfemiIds;
            Status = status;
        }
    }
}
