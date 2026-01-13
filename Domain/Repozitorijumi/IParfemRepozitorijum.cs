using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface IParfemRepozitorijum
    {
        public Parfem DodajParfem(Parfem parfem);
        List<Parfem> SviParfemi();

        Parfem NadjiPoId(Guid id);
    }
}
