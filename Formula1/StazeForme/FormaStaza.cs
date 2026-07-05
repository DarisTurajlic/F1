using Formula1_servis;
using Formula1_servis.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formula1.StazeForme
{
    public partial class FormaStaza : Form
    {
        private Staza staze { get; set; } 
        public FormaStaza()
        {
            InitializeComponent();
        }

        private void btnPrikazStaza_Click(object sender, EventArgs e)
        {
            UcitajGrid();
        }
        private void UcitajGrid()
        {
            dgStaze.DataSource = StazeDA.PrikazStaza();
        }

        private void btnPretragaStaza_Click(object sender, EventArgs e)
        {
          dgStaze.DataSource = StazeDA.PretragaStaza(txtStaza.Text);
        }

        private void btnDodajStazu_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                staze = new Staza();
                staze.Naziv = txtNazivStaze.Text;
                staze.Lokacija = txtLokacijaStaze.Text;
                staze.DuzinaStaze = Convert.ToInt32(txtDuzinaStaze.Text);
                staze.BrojKrivina = Convert.ToInt32(txtBrojKrivinaStaze.Text);
                staze.RekordStaze = Convert.ToInt32(txtRekordStaze.Text);

                StazeDA.UnosStaza(staze);
                UcitajGrid();
                Obrisi();
            }
        }
        private void Obrisi()
        {
            txtNazivStaze.Text = "";
            txtLokacijaStaze.Text = "";
            txtDuzinaStaze.Text = "";
            txtBrojKrivinaStaze.Text = "";
            txtRekordStaze.Text = "";
        }

        private void btnIzmjeniStazu_Click(object sender, EventArgs e)
        {
            int stazeID = Convert.ToInt32(dgStaze.SelectedRows[0].Cells[0].Value);
            staze=StazeDA.getStaze(stazeID);
            txtNazivStaze.Text = staze.Naziv;
            txtLokacijaStaze.Text=staze.Lokacija;
            txtDuzinaStaze.Text = staze.DuzinaStaze.ToString();
            txtBrojKrivinaStaze.Text = staze.BrojKrivina.ToString();
            txtRekordStaze.Text = staze.RekordStaze.ToString();
        }

        private void btnSpasiIzmjenu_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                staze.Naziv = txtNazivStaze.Text;
                staze.Lokacija = txtLokacijaStaze.Text;
                staze.DuzinaStaze = Convert.ToInt32(txtDuzinaStaze.Text);
                staze.BrojKrivina = Convert.ToInt32(txtBrojKrivinaStaze.Text);
                staze.RekordStaze = Convert.ToInt32(txtRekordStaze.Text);

                StazeDA.IzmjenaStaza(staze);
                UcitajGrid();
                Obrisi();
            }
        }

        private void txtNazivStaze_Validating(object sender, CancelEventArgs e)
        {
            if (txtNazivStaze.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNazivStaze, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtNazivStaze, "");
            }
        }

        private void txtLokacijaStaze_Validating(object sender, CancelEventArgs e)
        {
            if (txtLokacijaStaze.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLokacijaStaze, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtLokacijaStaze, "");
            }
        }

        private void txtDuzinaStaze_Validating(object sender, CancelEventArgs e)
        {
            if (txtDuzinaStaze.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDuzinaStaze, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtDuzinaStaze, "");
            }
        }

        private void txtBrojKrivinaStaze_Validating(object sender, CancelEventArgs e)
        {
            if (txtBrojKrivinaStaze.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBrojKrivinaStaze, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtBrojKrivinaStaze, "");
            }
        }

        private void txtRekordStaze_Validating(object sender, CancelEventArgs e)
        {
            if (txtRekordStaze.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtRekordStaze, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtRekordStaze, "");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
