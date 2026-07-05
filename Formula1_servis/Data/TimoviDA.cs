using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class TimoviDA
    {
        public static List<getKomboboxTimovi_Result> ComboboxTimovi()
        {
            List<getKomboboxTimovi_Result> listaTimova = Konekcija.dm.getKomboboxTimovi().ToList();
            getKomboboxTimovi_Result tim= new getKomboboxTimovi_Result();
            tim.TimID = 0;
            tim.Naziv = "Odaberite tim";
            listaTimova.Insert(0,tim);
            return listaTimova;
        }
        public static List<Prikaz_Timova_Result> PrikazTimova()
        {
            return Konekcija.dm.Prikaz_Timova().ToList();
        }
        public static List<Pretraga_Timova_Result> PretragaTimova(string Naziv,int DrzavaID)
        {
            return Konekcija.dm.Pretraga_Timova(Naziv,DrzavaID).ToList();
        }
        public static void UnesiTim(Timovi tim)
        {
            Konekcija.dm.Unos_Timova(tim.Naziv, tim.DrzavaID, tim.UtrkaID, tim.NatjecanjeID);
        }
        public static void ObrisiTimove(int TimID)
        {
            Konekcija.dm.Izbrisi_Tim(TimID);
        }
        public static void IzmjenaTimova(Timovi timovi)
        {
            Konekcija.dm.Izmjena_Timova(timovi.TimID, timovi.Naziv, timovi.DrzavaID, timovi.UtrkaID, timovi.NatjecanjeID);
        }
        public static Timovi getTimovi(int timID)
        {
            return Konekcija.dm.getIzmjena(timID).FirstOrDefault();
        }
    }
}
