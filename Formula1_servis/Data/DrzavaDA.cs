using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class DrzavaDA
    {
        public static List<DrzavaCombobox_Result> ComboboxDrzava()
        {
            List<DrzavaCombobox_Result> listaDrzava = Konekcija.dm.DrzavaCombobox().ToList();
            DrzavaCombobox_Result drzava = new DrzavaCombobox_Result();
            drzava.DrzavaID = 0;
            drzava.Naziv = "Odaberite drzavu";
            listaDrzava.Insert(0, drzava);
            return listaDrzava;
        }
    }
}
