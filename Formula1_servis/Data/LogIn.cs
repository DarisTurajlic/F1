using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1_servis.Data
{
    public class LogIn
    {
        public static Vozaci LoginProcedure(string UserName, string Sifra)
        {
            return Konekcija.dm.Login_Vozaca(UserName, Sifra).FirstOrDefault();
        }
    }
}
