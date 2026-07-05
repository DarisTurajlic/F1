using Formula1_servis;
using Formula1_servis.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formula1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_SignUp_Click(object sender, EventArgs e)
        {
            Formula1.Register formaRegister = new Formula1.Register();
            formaRegister.Show();
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }
        private void Obrisi()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            GlavnaForma glavnaFrm=new GlavnaForma();
            Formula1_servis.Vozaci vozaci = new Formula1_servis.Vozaci();
            vozaci = LogIn.LoginProcedure(txtUsername.Text, txtPassword.Text);
            if (vozaci == null)
            {
                MessageBox.Show("Unijeli ste pogrešno ime ili šifru", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Obrisi();
            }
            else if(txtUsername.Text=="" && txtPassword.Text == "")
            {
                MessageBox.Show("Morate unijeti podatke", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                LoggedIN.LoginVozaca = vozaci;
                glavnaFrm.Show();
                this.Hide();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (txtUsername.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUsername, "Morate unijeti ime prilikom logina");
            }
            else
            {
                errorProvider1.SetError(txtUsername, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
