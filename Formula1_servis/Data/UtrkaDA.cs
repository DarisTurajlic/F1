using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class UtrkaDA
    {
        
        public static List<getUtrke_Result> getUtrke()
        {
            List<getUtrke_Result> listaUtrka=new List<getUtrke_Result>();
            getUtrke_Result utrka=new getUtrke_Result();
            utrka.UtrkaID = 0;
            utrka.Naziv = "Odaberite Utrku";
            listaUtrka.Insert(0, utrka);
            return listaUtrka;
        }
    }
}
