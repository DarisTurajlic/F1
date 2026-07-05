using Formula1_servis;
using Formula1_servis.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formula1
{
    public partial class Register : Form
    {
        private Vozaci vozaci;
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;
            Kalendar_Style();
            UcitajKomboboxDrzava();
            UcitajKomboboxTim();
        }
        private void Kalendar_Style()
        {
            dtpDatum.Format = DateTimePickerFormat.Long;
            dtpDatum.CalendarMonthBackground = Color.Black;
            dtpDatum.CalendarForeColor = Color.White;
            dtpDatum.CalendarTitleBackColor = Color.Black;
            dtpDatum.CalendarTitleForeColor = Color.White;
            dtpDatum.CalendarTrailingForeColor = Color.Black;
        }
        private void OcistiFormu()
        {
            txtIme.Text = "";
            TxtPrezime.Text = "";
            dtpDatum.Value = DateTime.Now;
            txtUserName.Text = "";
            txtPassword.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                if (vozaci == null)
                {
                    vozaci = new Formula1_servis.Vozaci();
                    vozaci.Ime = txtIme.Text;
                    vozaci.Prezime = TxtPrezime.Text;
                    vozaci.DatumRodjenja = dtpDatum.Value;
                    vozaci.UserName = txtUserName.Text;
                    vozaci.Sifra = txtPassword.Text;
                    VozaciDA.RegisterVozaca(vozaci);

                }
                else if (vozaci != null)
                {
                    Login forma1 = new Login();
                    MessageBox.Show("Uspješno ste se registrovali", "Registracija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    forma1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Došlo je do greške pri registraciji", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    vozaci = null;
                    OcistiFormu();
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtIme.Text = "";
            TxtPrezime.Text = "";
            dtpDatum.Value = DateTime.Now;
            txtUserName.Text = "";
            txtPassword.Text = "";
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

        private void TxtPrezime_Validating(object sender, CancelEventArgs e)
        {
            if (TxtPrezime.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(TxtPrezime, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(TxtPrezime, "");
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

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }
        }
        private void UcitajKomboboxDrzava()
        {
            cmbxDrzava.DataSource = DrzavaDA.ComboboxDrzava();
            cmbxDrzava.DisplayMember = "Naziv";
            cmbxDrzava.ValueMember = "DrzavaID";
        }
        private void UcitajKomboboxTim()
        {
            cmbxTim.DataSource = TimoviDA.ComboboxTimovi();
            cmbxTim.DisplayMember = "Naziv";
            cmbxTim.ValueMember = "TimID";
        }
    }
}
