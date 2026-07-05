using Formula1_servis;
using Formula1_servis.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formula1.BolidiForme
{
    public partial class FormaBolidi : Form
    {
        private Bolidi bolidi { get; set; }
        public FormaBolidi()
        {
            InitializeComponent();
        }

        private void btnPrikazBolida_Click(object sender, EventArgs e)
        {
            UcitajGrid();
        }
        private void UcitajGrid()
        {
            dgBolidi.DataSource = BolidiDA.PrikazBolida();
        }

        private void btnPretraziBolide_Click(object sender, EventArgs e)
        {
            dgBolidi.DataSource = BolidiDA.PretragaBolida(txtNaziv.Text);
        }
        private void UcitajKombobox()
        {
            cmbxTimovi.DataSource = TimoviDA.ComboboxTimovi();
            cmbxTimovi.DisplayMember = "Naziv";
            cmbxTimovi.ValueMember = "TimID";
        }

        private void btnDodajBolide_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                bool provjera = false;
                int broj = 0;
                provjera = int.TryParse(txtGodinaProizvodnjeBolidaUnos.Text, out broj);
                bolidi = new Bolidi();
                bolidi.Naziv = txtNazivBolidaUnos.Text;
                bolidi.GodinaProizvodnje = Convert.ToInt32(provjera);
                bolidi.Motor = txtMotorBolidaUnos.Text;
                bolidi.TimID = Convert.ToInt32(cmbxTimovi.SelectedValue);
                BolidiDA.DodajBolide(bolidi);
                UcitajGrid();
                Ocisti();
            }
        }
        private void Ocisti()
        {
            txtNazivBolidaUnos.Text = "";
            txtGodinaProizvodnjeBolidaUnos.Text = "";
            txtMotorBolidaUnos.Text = "";
            cmbxTimovi.SelectedIndex = 0;
        }

        private void FormaBolidi_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;
            UcitajKombobox();
        }

        private void btnObrisiBolide_Click(object sender, EventArgs e)
        {
            int bolid = Convert.ToInt32(dgBolidi.SelectedRows[0].Cells[0].Value);
            BolidiDA.Obrisi(bolid);
            UcitajGrid();
        }

        private void btnIzmjeniBolide_Click(object sender, EventArgs e)
        {
            int BolidID = Convert.ToInt32(dgBolidi.SelectedRows[0].Cells[0].Value);
            bolidi=BolidiDA.getBolidi(BolidID);
            txtNazivBolidaUnos.Text = bolidi.Naziv;
            txtGodinaProizvodnjeBolidaUnos.Text = bolidi.GodinaProizvodnje.ToString();
            txtMotorBolidaUnos.Text=bolidi.Motor;
            cmbxTimovi.SelectedValue = bolidi.TimID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                bolidi.Naziv = txtNazivBolidaUnos.Text;
                bolidi.GodinaProizvodnje = Convert.ToInt32(txtGodinaProizvodnjeBolidaUnos.Text);
                bolidi.Motor = txtMotorBolidaUnos.Text;
                bolidi.TimID = Convert.ToInt32(cmbxTimovi.SelectedValue);

                BolidiDA.IzmjenaBolida(bolidi);
                UcitajGrid();
            }
        }

        private void txtNazivBolidaUnos_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNazivBolidaUnos_Validating(object sender, CancelEventArgs e)
        {
            if (txtNazivBolidaUnos.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNazivBolidaUnos, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtNazivBolidaUnos, "");
            }
        }

        private void txtGodinaProizvodnjeBolidaUnos_Validating(object sender, CancelEventArgs e)
        {
            if (txtGodinaProizvodnjeBolidaUnos.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtGodinaProizvodnjeBolidaUnos, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtGodinaProizvodnjeBolidaUnos, "");
            }
        }

        private void txtMotorBolidaUnos_Validating(object sender, CancelEventArgs e)
        {
            if (txtMotorBolidaUnos.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtMotorBolidaUnos, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtMotorBolidaUnos, "");
            }
        }

        private void cmbxTimovi_Validating(object sender, CancelEventArgs e)
        {
            if(cmbxTimovi.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cmbxTimovi, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(cmbxTimovi, "");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
