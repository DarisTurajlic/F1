using Formula1_servis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formula1
{
    public partial class GlavnaForma : Form
    {
        public GlavnaForma()
        {
            InitializeComponent();
        }
        private void GlavnaForma_Load_1(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e) //btnBolidi
        {
            BolidiForme.FormaBolidi bolidFrm= new BolidiForme.FormaBolidi();
            bolidFrm.Show();
        }

        private void btnVozaci_Click(object sender, EventArgs e)
        {
            VozaciForme.FormaVozaci vozacFrm=new VozaciForme.FormaVozaci();
            vozacFrm.Show();
        }

        private void btnTimovi_Click(object sender, EventArgs e)
        {
            TimoviForme.FormaTimovi timFrm=new TimoviForme.FormaTimovi();
            timFrm.Show();
        }

        private void btnStaze_Click(object sender, EventArgs e)
        {
            StazeForme.FormaStaza stazaFrm= new StazeForme.FormaStaza();
            stazaFrm.Show();
        }
        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login povratakNazad = new Login();
            povratakNazad.Show();
        }
    }
}