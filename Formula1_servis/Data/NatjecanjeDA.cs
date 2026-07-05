using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class NatjecanjeDA
    {
        public static List<getKomboboxNatjecanja_Result> getNatjecanja()
        {
            List<getKomboboxNatjecanja_Result> listaNatjecanja = Konekcija.dm.getKomboboxNatjecanja().ToList();
            getKomboboxNatjecanja_Result natjecanje = new getKomboboxNatjecanja_Result();
            natjecanje.NatjecanjeID = 0;
            natjecanje.Naziv = "Odaberite Natjecanje";
            listaNatjecanja.Insert(0, natjecanje);
            return listaNatjecanja;
        }
    }
}
