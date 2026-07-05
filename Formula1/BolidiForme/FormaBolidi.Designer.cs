namespace Formula1.BolidiForme
{
    partial class FormaBolidi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnPrikazBolida = new System.Windows.Forms.Button();
            this.btnPretraziBolide = new System.Windows.Forms.Button();
            this.btnObrisiBolide = new System.Windows.Forms.Button();
            this.btnDodajBolide = new System.Windows.Forms.Button();
            this.btnIzmjeniBolide = new System.Windows.Forms.Button();
            this.dgBolidi = new System.Windows.Forms.DataGridView();
            this.BolidID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NazivBolida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MotorGodinaProizvodnje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.LBLnAZIV = new System.Windows.Forms.Label();
            this.txtNazivBolidaUnos = new System.Windows.Forms.TextBox();
            this.txtGodinaProizvodnjeBolidaUnos = new System.Windows.Forms.TextBox();
            this.txtMotorBolidaUnos = new System.Windows.Forms.TextBox();
            this.cmbxTimovi = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgBolidi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPrikazBolida
            // 
            this.btnPrikazBolida.BackColor = System.Drawing.Color.Black;
            this.btnPrikazBolida.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrikazBolida.ForeColor = System.Drawing.Color.White;
            this.btnPrikazBolida.Location = new System.Drawing.Point(12, 27);
            this.btnPrikazBolida.Name = "btnPrikazBolida";
            this.btnPrikazBolida.Size = new System.Drawing.Size(153, 48);
            this.btnPrikazBolida.TabIndex = 0;
            this.btnPrikazBolida.Text = "Prikazi Bolide";
            this.btnPrikazBolida.UseVisualStyleBackColor = false;
            this.btnPrikazBolida.Click += new System.EventHandler(this.btnPrikazBolida_Click);
            // 
            // btnPretraziBolide
            // 
            this.btnPretraziBolide.BackColor = System.Drawing.Color.Black;
            this.btnPretraziBolide.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPretraziBolide.ForeColor = System.Drawing.Color.White;
            this.btnPretraziBolide.Location = new System.Drawing.Point(12, 103);
            this.btnPretraziBolide.Name = "btnPretraziBolide";
            this.btnPretraziBolide.Size = new System.Drawing.Size(153, 48);
            this.btnPretraziBolide.TabIndex = 1;
            this.btnPretraziBolide.Text = "Pretrazi Bolide";
            this.btnPretraziBolide.UseVisualStyleBackColor = false;
            this.btnPretraziBolide.Click += new System.EventHandler(this.btnPretraziBolide_Click);
            // 
            // btnObrisiBolide
            // 
            this.btnObrisiBolide.BackColor = System.Drawing.Color.Black;
            this.btnObrisiBolide.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObrisiBolide.ForeColor = System.Drawing.Color.White;
            this.btnObrisiBolide.Location = new System.Drawing.Point(1070, 183);
            this.btnObrisiBolide.Name = "btnObrisiBolide";
            this.btnObrisiBolide.Size = new System.Drawing.Size(153, 48);
            this.btnObrisiBolide.TabIndex = 2;
            this.btnObrisiBolide.Text = "Obrisi Bolide";
            this.btnObrisiBolide.UseVisualStyleBackColor = false;
            this.btnObrisiBolide.Click += new System.EventHandler(this.btnObrisiBolide_Click);
            // 
            // btnDodajBolide
            // 
            this.btnDodajBolide.BackColor = System.Drawing.Color.Black;
            this.btnDodajBolide.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDodajBolide.ForeColor = System.Drawing.Color.White;
            this.btnDodajBolide.Location = new System.Drawing.Point(1070, 95);
            this.btnDodajBolide.Name = "btnDodajBolide";
            this.btnDodajBolide.Size = new System.Drawing.Size(153, 48);
            this.btnDodajBolide.TabIndex = 3;
            this.btnDodajBolide.Text = "Dodaj Bolide";
            this.btnDodajBolide.UseVisualStyleBackColor = false;
            this.btnDodajBolide.Click += new System.EventHandler(this.btnDodajBolide_Click);
            // 
            // btnIzmjeniBolide
            // 
            this.btnIzmjeniBolide.BackColor = System.Drawing.Color.Black;
            this.btnIzmjeniBolide.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzmjeniBolide.ForeColor = System.Drawing.Color.White;
            this.btnIzmjeniBolide.Location = new System.Drawing.Point(1070, 276);
            this.btnIzmjeniBolide.Name = "btnIzmjeniBolide";
            this.btnIzmjeniBolide.Size = new System.Drawing.Size(153, 48);
            this.btnIzmjeniBolide.TabIndex = 4;
            this.btnIzmjeniBolide.Text = "Izmjeni Bolide";
            this.btnIzmjeniBolide.UseVisualStyleBackColor = false;
            this.btnIzmjeniBolide.Click += new System.EventHandler(this.btnIzmjeniBolide_Click);
            // 
            // dgBolidi
            // 
            this.dgBolidi.BackgroundColor = System.Drawing.Color.Black;
            this.dgBolidi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgBolidi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BolidID,
            this.NazivBolida,
            this.MotorGodinaProizvodnje,
            this.Tim});
            this.dgBolidi.GridColor = System.Drawing.Color.White;
            this.dgBolidi.Location = new System.Drawing.Point(12, 311);
            this.dgBolidi.Name = "dgBolidi";
            this.dgBolidi.RowHeadersWidth = 51;
            this.dgBolidi.RowTemplate.Height = 24;
            this.dgBolidi.Size = new System.Drawing.Size(607, 222);
            this.dgBolidi.TabIndex = 5;
            // 
            // BolidID
            // 
            this.BolidID.DataPropertyName = "BolidID";
            this.BolidID.HeaderText = "ID";
            this.BolidID.MinimumWidth = 6;
            this.BolidID.Name = "BolidID";
            this.BolidID.Visible = false;
            this.BolidID.Width = 125;
            // 
            // NazivBolida
            // 
            this.NazivBolida.DataPropertyName = "NazivBolida";
            this.NazivBolida.HeaderText = "Naziv";
            this.NazivBolida.MinimumWidth = 6;
            this.NazivBolida.Name = "NazivBolida";
            this.NazivBolida.Width = 125;
            // 
            // MotorGodinaProizvodnje
            // 
            this.MotorGodinaProizvodnje.DataPropertyName = "MotorGodinaProizvodnje";
            this.MotorGodinaProizvodnje.HeaderText = "Motor";
            this.MotorGodinaProizvodnje.MinimumWidth = 6;
            this.MotorGodinaProizvodnje.Name = "MotorGodinaProizvodnje";
            this.MotorGodinaProizvodnje.Width = 125;
            // 
            // Tim
            // 
            this.Tim.DataPropertyName = "Tim";
            this.Tim.HeaderText = "Tim";
            this.Tim.MinimumWidth = 6;
            this.Tim.Name = "Tim";
            this.Tim.Width = 125;
            // 
            // txtNaziv
            // 
            this.txtNaziv.BackColor = System.Drawing.Color.Black;
            this.txtNaziv.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNaziv.ForeColor = System.Drawing.Color.White;
            this.txtNaziv.Location = new System.Drawing.Point(187, 117);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(153, 30);
            this.txtNaziv.TabIndex = 6;
            // 
            // LBLnAZIV
            // 
            this.LBLnAZIV.AutoSize = true;
            this.LBLnAZIV.BackColor = System.Drawing.Color.Black;
            this.LBLnAZIV.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLnAZIV.ForeColor = System.Drawing.Color.White;
            this.LBLnAZIV.Location = new System.Drawing.Point(215, 95);
            this.LBLnAZIV.Name = "LBLnAZIV";
            this.LBLnAZIV.Size = new System.Drawing.Size(96, 19);
            this.LBLnAZIV.TabIndex = 7;
            this.LBLnAZIV.Text = "Naziv Bolida";
            // 
            // txtNazivBolidaUnos
            // 
            this.txtNazivBolidaUnos.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNazivBolidaUnos.Location = new System.Drawing.Point(812, 90);
            this.txtNazivBolidaUnos.Name = "txtNazivBolidaUnos";
            this.txtNazivBolidaUnos.Size = new System.Drawing.Size(188, 30);
            this.txtNazivBolidaUnos.TabIndex = 8;
            this.txtNazivBolidaUnos.TextChanged += new System.EventHandler(this.txtNazivBolidaUnos_TextChanged);
            this.txtNazivBolidaUnos.Validating += new System.ComponentModel.CancelEventHandler(this.txtNazivBolidaUnos_Validating);
            // 
            // txtGodinaProizvodnjeBolidaUnos
            // 
            this.txtGodinaProizvodnjeBolidaUnos.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGodinaProizvodnjeBolidaUnos.Location = new System.Drawing.Point(812, 153);
            this.txtGodinaProizvodnjeBolidaUnos.Name = "txtGodinaProizvodnjeBolidaUnos";
            this.txtGodinaProizvodnjeBolidaUnos.Size = new System.Drawing.Size(188, 30);
            this.txtGodinaProizvodnjeBolidaUnos.TabIndex = 9;
            this.txtGodinaProizvodnjeBolidaUnos.Validating += new System.ComponentModel.CancelEventHandler(this.txtGodinaProizvodnjeBolidaUnos_Validating);
            // 
            // txtMotorBolidaUnos
            // 
            this.txtMotorBolidaUnos.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMotorBolidaUnos.Location = new System.Drawing.Point(812, 218);
            this.txtMotorBolidaUnos.Name = "txtMotorBolidaUnos";
            this.txtMotorBolidaUnos.Size = new System.Drawing.Size(188, 30);
            this.txtMotorBolidaUnos.TabIndex = 10;
            this.txtMotorBolidaUnos.Validating += new System.ComponentModel.CancelEventHandler(this.txtMotorBolidaUnos_Validating);
            // 
            // cmbxTimovi
            // 
            this.cmbxTimovi.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbxTimovi.FormattingEnabled = true;
            this.cmbxTimovi.Location = new System.Drawing.Point(812, 286);
            this.cmbxTimovi.Name = "cmbxTimovi";
            this.cmbxTimovi.Size = new System.Drawing.Size(188, 30);
            this.cmbxTimovi.TabIndex = 11;
            this.cmbxTimovi.Validating += new System.ComponentModel.CancelEventHandler(this.cmbxTimovi_Validating);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(832, 344);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 48);
            this.button1.TabIndex = 12;
            this.button1.Text = "Spasi Izmjenu";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(862, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 19);
            this.label1.TabIndex = 13;
            this.label1.Text = "Naziv Bolida";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(877, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 19);
            this.label2.TabIndex = 14;
            this.label2.Text = "Godina";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Black;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(877, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 19);
            this.label3.TabIndex = 15;
            this.label3.Text = "Motor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Black;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(862, 264);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 19);
            this.label4.TabIndex = 16;
            this.label4.Text = "Naziv Tima";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Black;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(12, 218);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(153, 48);
            this.button2.TabIndex = 17;
            this.button2.Text = "Povratak Nazad";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormaBolidi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Formula1.Properties.Resources.bolidiFormaSlika;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1320, 545);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmbxTimovi);
            this.Controls.Add(this.txtMotorBolidaUnos);
            this.Controls.Add(this.txtGodinaProizvodnjeBolidaUnos);
            this.Controls.Add(this.txtNazivBolidaUnos);
            this.Controls.Add(this.LBLnAZIV);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.dgBolidi);
            this.Controls.Add(this.btnIzmjeniBolide);
            this.Controls.Add(this.btnDodajBolide);
            this.Controls.Add(this.btnObrisiBolide);
            this.Controls.Add(this.btnPretraziBolide);
            this.Controls.Add(this.btnPrikazBolida);
            this.Name = "FormaBolidi";
            this.Text = "FormaBolidi";
            this.Load += new System.EventHandler(this.FormaBolidi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgBolidi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPrikazBolida;
        private System.Windows.Forms.Button btnPretraziBolide;
        private System.Windows.Forms.Button btnObrisiBolide;
        private System.Windows.Forms.Button btnDodajBolide;
        private System.Windows.Forms.Button btnIzmjeniBolide;
        private System.Windows.Forms.DataGridView dgBolidi;
        private System.Windows.Forms.DataGridViewTextBoxColumn BolidID;
        private System.Windows.Forms.DataGridViewTextBoxColumn NazivBolida;
        private System.Windows.Forms.DataGridViewTextBoxColumn MotorGodinaProizvodnje;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tim;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label LBLnAZIV;
        private System.Windows.Forms.TextBox txtNazivBolidaUnos;
        private System.Windows.Forms.TextBox txtGodinaProizvodnjeBolidaUnos;
        private System.Windows.Forms.TextBox txtMotorBolidaUnos;
        private System.Windows.Forms.ComboBox cmbxTimovi;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
    }
}