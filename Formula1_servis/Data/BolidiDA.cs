using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class BolidiDA
    {
        public static List<Prikaz_Bolida_Result> PrikazBolida()
        {
            return Konekcija.dm.Prikaz_Bolida().ToList();
        }
        public static List<Pretraga_Bolida_Result> PretragaBolida(string Naziv)
        {
            return Konekcija.dm.Pretraga_Bolida(Naziv).ToList();
        }
        public static void DodajBolide(Bolidi bolid)
        {
            Konekcija.dm.Unos_Bolida(bolid.Naziv, bolid.GodinaProizvodnje, bolid.Motor, bolid.TimID);
        }
        public static void Obrisi(int BolidID)
        {
            Konekcija.dm.Brisanje_Bolida(BolidID);
        }
        public static void IzmjenaBolida(Bolidi bolid)
        {
            Konekcija.dm.Izmjena_Bolida(bolid.BolidID,bolid.Naziv,bolid.GodinaProizvodnje,bolid.Motor,bolid.TimID);
        }
        public static Bolidi getBolidi(int BolidID)
        {
            return Konekcija.dm.getBolidi(BolidID).FirstOrDefault();
        }
    }
}
