using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class VozaciDA
    {
        public static void RegisterVozaca(Vozaci vozaci)
        {
            Konekcija.dm.Register_Vozaca(vozaci.Ime, vozaci.Prezime, vozaci.DatumRodjenja, vozaci.DrzavaID, vozaci.TimID,vozaci.UserName,vozaci.Sifra);
        }
        public static List<Prikazi_Vozace_Result> PrikazVozaca()
        {
            return Konekcija.dm.Prikazi_Vozace().ToList();
        }
        public static List<Pretrazi_Vozace_Result> PretragaVozaca(string Ime,string Prezime)
        {
            return Konekcija.dm.Pretrazi_Vozace(Ime,Prezime).ToList();
        }
        public static void ObrisiVozaca(int VozacID)
        {
            Konekcija.dm.Brisanje_Vozaca(VozacID);
        }
        public static void DodajVozaca(Vozaci vozac)
        {
            Konekcija.dm.Unos_Vozaca(vozac.Ime, vozac.Prezime, vozac.DatumRodjenja, vozac.DrzavaID, vozac.TimID, vozac.Sifra, vozac.UserName);
        }
        public static void IzmjenaVozaca(Vozaci vozac)
        {
            Konekcija.dm.Izmjena_Vozaca(vozac.VozacID, vozac.Ime, vozac.Prezime, vozac.DatumRodjenja, vozac.DrzavaID, vozac.TimID, vozac.Sifra, vozac.UserName);
        }
        public static Vozaci getVozaci(int VozacID)
        {
            return Konekcija.dm.getVozace(VozacID).FirstOrDefault();
        }
    }
}
