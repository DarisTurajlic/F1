using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class StazeDA
    {
        public static List<Prikaz_Staza_Result> PrikazStaza()
        {
            return Konekcija.dm.Prikaz_Staza().ToList();
        }
        public static List<Pretraga_Staza_Result> PretragaStaza(string Naziv)
        {
            return Konekcija.dm.Pretraga_Staza(Naziv).ToList();
        }
        public static void UnosStaza(Staza staza)
        {
            Konekcija.dm.Unos_Staza(staza.Naziv, staza.Lokacija, staza.DuzinaStaze, staza.BrojKrivina, staza.RekordStaze);
        }
        public static void IzmjenaStaza(Staza staza)
        {
            Konekcija.dm.Izmjena_Staza(staza.StazaID, staza.Naziv, staza.Lokacija, staza.DuzinaStaze, staza.BrojKrivina, staza.RekordStaze);
        }
        public static Staza getStaze(int StazaID)
        {
            return Konekcija.dm.getStaze(StazaID).FirstOrDefault();
        }
    }
}
