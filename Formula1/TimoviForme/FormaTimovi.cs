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

namespace Formula1.TimoviForme
{
    public partial class FormaTimovi : Form
    {
        private Timovi timID { get; set; }
        public FormaTimovi()
        {
            InitializeComponent();
        }

        private void btnPrikazTimova_Click(object sender, EventArgs e)
        {
            UcitajGrid();
        }
        private void UcitajGrid()
        {
            dgTimovi.DataSource = TimoviDA.PrikazTimova();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PretragaTimova();
        }
        private void PretragaTimova()
        {
            dgTimovi.DataSource = TimoviDA.PretragaTimova(txtNaziv.Text,Convert.ToInt32( cmbxTimovi.SelectedValue));
        }

        private void FormaTimovi_Load(object sender, EventArgs e)
        {
            UcitajComboboxTimovi();
            UcitajKomboboxNatjecanja();
            UcitajKomboboxDrzava();
            UcitajUtrke();
        }
        private void UcitajComboboxTimovi()
        {
            cmbxTimovi.DataSource = DrzavaDA.ComboboxDrzava();
            cmbxTimovi.DisplayMember = "Naziv";
            cmbxTimovi.ValueMember = "DrzavaID";
        }
        
        private void UcitajKomboboxNatjecanja()
        {
            cmbxNatjecanje.DataSource=NatjecanjeDA.getNatjecanja();
            cmbxNatjecanje.DisplayMember = "Naziv";
            cmbxNatjecanje.ValueMember = "NatjecanjeID";
        }
        private void UcitajKomboboxDrzava()
        {
            cmbxDrzava.DataSource = DrzavaDA.ComboboxDrzava();
            cmbxDrzava.DisplayMember = "Naziv";
            cmbxDrzava.ValueMember = "DrzavaID";
        }

        private void bntUnos_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                timID = new Timovi();
                timID.Naziv = txtNazivTima.Text;
                timID.DrzavaID = Convert.ToInt32(cmbxDrzava.SelectedValue);
                timID.UtrkaID = Convert.ToInt32(cmbxUtrka.SelectedValue);
                timID.NatjecanjeID = Convert.ToInt32(cmbxNatjecanje.SelectedValue);

                TimoviDA.UnesiTim(timID);
                UcitajGrid();
                Ocisti();
            }
        }
        private void Ocisti()
        {
            txtNazivTima.Text = "";
            cmbxDrzava.SelectedIndex = 0;
            cmbxUtrka.SelectedIndex = 0;
            cmbxNatjecanje.SelectedIndex = 0;
        }
        private void UcitajUtrke()
        {
            cmbxUtrka.DataSource = UtrkaDA.getUtrke();
            cmbxUtrka.DisplayMember = "Naziv";
            cmbxUtrka.ValueMember = "UtrkaID";
        }

        private void btnBrisanje_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dgTimovi.SelectedRows[0].Cells[0].Value);
            TimoviDA.ObrisiTimove(ID);
            UcitajGrid();
        }

        private void btnIzmjena_Click(object sender, EventArgs e)
        {
            
            int TimID = Convert.ToInt32(dgTimovi.SelectedRows[0].Cells[0].Value);
            timID = TimoviDA.getTimovi(TimID);
            txtNazivTima.Text = timID.Naziv;
            cmbxDrzava.SelectedValue=timID.Drzava;
            cmbxUtrka.SelectedValue=timID.Utrka;
            cmbxNatjecanje.SelectedValue=timID.Natjecanje;
        }

        private void btnSpremiIzmjenu_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                timID.Naziv = txtNazivTima.Text;
                timID.DrzavaID = Convert.ToInt32(cmbxDrzava.SelectedValue);
                timID.UtrkaID = Convert.ToInt32(cmbxUtrka.SelectedValue);
                timID.NatjecanjeID = Convert.ToInt32(cmbxNatjecanje.SelectedValue);

                TimoviDA.IzmjenaTimova(timID);
                UcitajGrid();
            }
        }

        private void txtNazivTima_Validating(object sender, CancelEventArgs e)
        {
            if (txtNazivTima.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNazivTima, "Obavezno Polje");
            }
            else
            {
                errorProvider1.SetError(txtNazivTima, "");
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

        private void cmbxUtrka_Validating(object sender, CancelEventArgs e)
        {
            if (cmbxUtrka.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cmbxUtrka, "Obavetno polje");
            }
            else
            {
                errorProvider1.SetError(cmbxUtrka, "");
            }
        }

        private void cmbxNatjecanje_Validating(object sender, CancelEventArgs e)
        {
            if (cmbxNatjecanje.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cmbxNatjecanje, "Obavezno polje");
            }
            else
            {
                errorProvider1.SetError(cmbxNatjecanje, "");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
