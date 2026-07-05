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

namespace Formula1.VozaciForme
{
    public partial class FormaVozaci : Form
    {
        private Vozaci vozac { get; set; }
        public FormaVozaci()
        {
            InitializeComponent();
        }

        private void btnPrikaz_Click(object sender, EventArgs e)
        {
            UcitajGrid();
        }
        private void UcitajGrid()
        {
            dgVozaci.DataSource = VozaciDA.PrikazVozaca();
        }

        private void btnPretraziVozace_Click(object sender, EventArgs e)
        {
            PretragaVozaca();
        }
        private void PretragaVozaca()
        {
            dgVozaci.DataSource = VozaciDA.PretragaVozaca(txtImeVozaca.Text, txtPrezimeVozaca.Text);
        }

        private void FormaVozaci_Load(object sender, EventArgs e)
        {
            dgVozaci.AutoGenerateColumns = false;
            UcitajKomboboxDrzava();
            UcitajKomboboxTim();
        }

        private void UcitajKomboboxTim()
        {
            cmbxTim.DataSource = TimoviDA.ComboboxTimovi();
            cmbxTim.DisplayMember = "Naziv";
            cmbxTim.ValueMember = "TimID";
        }

        private void UcitajKomboboxDrzava()
        {
            cmbxDrzava.DataSource = DrzavaDA.ComboboxDrzava();
            cmbxDrzava.DisplayMember = "Naziv";
            cmbxDrzava.ValueMember = "DrzavaID";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int vozacID = Convert.ToInt32(dgVozaci.SelectedRows[0].Cells[0].Value);
            VozaciDA.ObrisiVozaca(vozacID);
            UcitajGrid();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                vozac = new Vozaci();
                vozac.Ime = txtIme.Text;
                vozac.Prezime = txtPrezime.Text;
                vozac.DatumRodjenja = dtpDatumRodjenja.Value;
                vozac.DrzavaID = Convert.ToInt32(cmbxDrzava.SelectedValue);
                vozac.TimID = Convert.ToInt32(cmbxTim.SelectedValue);
                vozac.UserName = txtUserName.Text;
                vozac.Sifra = txtSifra.Text;
                VozaciDA.DodajVozaca(vozac);
                UcitajGrid();
                Obrisi();
            }
        }
        private void Obrisi()
        {
            txtIme.Text = "";
            txtPrezime.Text = "";
            dtpDatumRodjenja.Value = DateTime.Now;
            cmbxDrzava.SelectedIndex = 0;
            cmbxTim.SelectedIndex = 0;
            txtUserName.Text = "";
            txtSifra.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int VozacID = Convert.ToInt32(dgVozaci.SelectedRows[0].Cells[0].Value);
            vozac=VozaciDA.getVozaci(VozacID);
            txtIme.Text = vozac.Ime;
            txtPrezime.Text = vozac.Prezime;
            dtpDatumRodjenja.Value =(DateTime) vozac.DatumRodjenja;
            cmbxDrzava.SelectedValue = vozac.DrzavaID;
            cmbxTim.SelectedValue = vozac.TimID;
            txtUserName.Text= vozac.UserName;
            txtSifra.Text= vozac.Sifra;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                vozac.Ime = txtIme.Text;
                vozac.Prezime = txtPrezime.Text;
                vozac.DatumRodjenja = dtpDatumRodjenja.Value;
                vozac.DrzavaID = Convert.ToInt32(cmbxDrzava.SelectedValue);
                vozac.TimID = Convert.ToInt32(cmbxTim.SelectedValue);
                vozac.UserName = txtUserName.Text;
                vozac.Sifra = txtSifra.Text;
                VozaciDA.IzmjenaVozaca(vozac);
                UcitajGrid();
                Obrisi();
            }
        }

        private void txtIme_Validating(object sender, CancelEventArgs e)
        {
            if (txtIme.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtIme, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtIme, "");
            }
        }

        private void txtPrezime_Validating(object sender, CancelEventArgs e)
        {
            if (txtPrezime.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPrezime, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtPrezime, "");
            }
        }

        private void cmbxDrzava_Validating(object sender, CancelEventArgs e)
        {
            if (cmbxDrzava.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cmbxDrzava, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(cmbxDrzava, "");
            }
        }

        private void cmbxTim_Validating(object sender, CancelEventArgs e)
        {
            if(cmbxTim.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cmbxTim, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(cmbxTim, "");
            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (txtUserName.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
            }
        }

        private void txtSifra_Validating(object sender, CancelEventArgs e)
        {
            if (txtSifra.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSifra, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtSifra, "");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
