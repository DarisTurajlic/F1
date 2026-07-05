namespace Formula1.TimoviForme
{
    partial class FormaTimovi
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
            this.dgTimovi = new System.Windows.Forms.DataGridView();
            this.TimID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Vozaci = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Utrke = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPrikazTimova = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.cmbxTimovi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.bntUnos = new System.Windows.Forms.Button();
            this.btnBrisanje = new System.Windows.Forms.Button();
            this.btnIzmjena = new System.Windows.Forms.Button();
            this.btnSpremiIzmjenu = new System.Windows.Forms.Button();
            this.txtNazivTima = new System.Windows.Forms.TextBox();
            this.cmbxDrzava = new System.Windows.Forms.ComboBox();
            this.cmbxUtrka = new System.Windows.Forms.ComboBox();
            this.cmbxNatjecanje = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgTimovi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgTimovi
            // 
            this.dgTimovi.BackgroundColor = System.Drawing.Color.Black;
            this.dgTimovi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgTimovi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgTimovi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TimID,
            this.Tim,
            this.Vozaci,
            this.Utrke});
            this.dgTimovi.GridColor = System.Drawing.Color.White;
            this.dgTimovi.Location = new System.Drawing.Point(12, 280);
            this.dgTimovi.Name = "dgTimovi";
            this.dgTimovi.RowHeadersWidth = 51;
            this.dgTimovi.RowTemplate.Height = 24;
            this.dgTimovi.Size = new System.Drawing.Size(969, 229);
            this.dgTimovi.TabIndex = 0;
            // 
            // TimID
            // 
            this.TimID.DataPropertyName = "TimID";
            this.TimID.HeaderText = "ID";
            this.TimID.MinimumWidth = 6;
            this.TimID.Name = "TimID";
            this.TimID.Visible = false;
            this.TimID.Width = 125;
            // 
            // Tim
            // 
            this.Tim.DataPropertyName = "Tim";
            this.Tim.HeaderText = "Tim";
            this.Tim.MinimumWidth = 6;
            this.Tim.Name = "Tim";
            this.Tim.Width = 150;
            // 
            // Vozaci
            // 
            this.Vozaci.DataPropertyName = "Vozaci";
            this.Vozaci.HeaderText = "Vozaci";
            this.Vozaci.MinimumWidth = 6;
            this.Vozaci.Name = "Vozaci";
            this.Vozaci.Width = 300;
            // 
            // Utrke
            // 
            this.Utrke.DataPropertyName = "Utrke";
            this.Utrke.HeaderText = "Utrke";
            this.Utrke.MinimumWidth = 6;
            this.Utrke.Name = "Utrke";
            this.Utrke.Width = 300;
            // 
            // btnPrikazTimova
            // 
            this.btnPrikazTimova.BackColor = System.Drawing.Color.Black;
            this.btnPrikazTimova.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrikazTimova.ForeColor = System.Drawing.Color.White;
            this.btnPrikazTimova.Location = new System.Drawing.Point(12, 12);
            this.btnPrikazTimova.Name = "btnPrikazTimova";
            this.btnPrikazTimova.Size = new System.Drawing.Size(178, 66);
            this.btnPrikazTimova.TabIndex = 1;
            this.btnPrikazTimova.Text = "Prikazi Timove";
            this.btnPrikazTimova.UseVisualStyleBackColor = false;
            this.btnPrikazTimova.Click += new System.EventHandler(this.btnPrikazTimova_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(114, 187);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(178, 66);
            this.button1.TabIndex = 2;
            this.button1.Text = "Pretrazi Timove";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtNaziv
            // 
            this.txtNaziv.BackColor = System.Drawing.Color.Black;
            this.txtNaziv.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNaziv.ForeColor = System.Drawing.Color.White;
            this.txtNaziv.Location = new System.Drawing.Point(12, 151);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(188, 30);
            this.txtNaziv.TabIndex = 3;
            // 
            // cmbxTimovi
            // 
            this.cmbxTimovi.BackColor = System.Drawing.Color.Black;
            this.cmbxTimovi.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbxTimovi.ForeColor = System.Drawing.Color.White;
            this.cmbxTimovi.FormattingEnabled = true;
            this.cmbxTimovi.Location = new System.Drawing.Point(225, 151);
            this.cmbxTimovi.Name = "cmbxTimovi";
            this.cmbxTimovi.Size = new System.Drawing.Size(202, 30);
            this.cmbxTimovi.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(63, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 19);
            this.label1.TabIndex = 5;
            this.label1.Text = "Naziv Tima";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(279, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "Naziv Drzave";
            // 
            // bntUnos
            // 
            this.bntUnos.BackColor = System.Drawing.Color.Black;
            this.bntUnos.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntUnos.ForeColor = System.Drawing.Color.White;
            this.bntUnos.Location = new System.Drawing.Point(1179, 33);
            this.bntUnos.Name = "bntUnos";
            this.bntUnos.Size = new System.Drawing.Size(178, 66);
            this.bntUnos.TabIndex = 7;
            this.bntUnos.Text = "Unesi Tim";
            this.bntUnos.UseVisualStyleBackColor = false;
            this.bntUnos.Click += new System.EventHandler(this.bntUnos_Click);
            // 
            // btnBrisanje
            // 
            this.btnBrisanje.BackColor = System.Drawing.Color.Black;
            this.btnBrisanje.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrisanje.ForeColor = System.Drawing.Color.White;
            this.btnBrisanje.Location = new System.Drawing.Point(1179, 105);
            this.btnBrisanje.Name = "btnBrisanje";
            this.btnBrisanje.Size = new System.Drawing.Size(178, 66);
            this.btnBrisanje.TabIndex = 8;
            this.btnBrisanje.Text = "Obrisi Tim";
            this.btnBrisanje.UseVisualStyleBackColor = false;
            this.btnBrisanje.Click += new System.EventHandler(this.btnBrisanje_Click);
            // 
            // btnIzmjena
            // 
            this.btnIzmjena.BackColor = System.Drawing.Color.Black;
            this.btnIzmjena.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzmjena.ForeColor = System.Drawing.Color.White;
            this.btnIzmjena.Location = new System.Drawing.Point(729, 187);
            this.btnIzmjena.Name = "btnIzmjena";
            this.btnIzmjena.Size = new System.Drawing.Size(178, 66);
            this.btnIzmjena.TabIndex = 9;
            this.btnIzmjena.Text = "Izmjeni Tim";
            this.btnIzmjena.UseVisualStyleBackColor = false;
            this.btnIzmjena.Click += new System.EventHandler(this.btnIzmjena_Click);
            // 
            // btnSpremiIzmjenu
            // 
            this.btnSpremiIzmjenu.BackColor = System.Drawing.Color.Black;
            this.btnSpremiIzmjenu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSpremiIzmjenu.ForeColor = System.Drawing.Color.White;
            this.btnSpremiIzmjenu.Location = new System.Drawing.Point(939, 187);
            this.btnSpremiIzmjenu.Name = "btnSpremiIzmjenu";
            this.btnSpremiIzmjenu.Size = new System.Drawing.Size(178, 66);
            this.btnSpremiIzmjenu.TabIndex = 10;
            this.btnSpremiIzmjenu.Text = "Spremi Izmjenu";
            this.btnSpremiIzmjenu.UseVisualStyleBackColor = false;
            this.btnSpremiIzmjenu.Click += new System.EventHandler(this.btnSpremiIzmjenu_Click);
            // 
            // txtNazivTima
            // 
            this.txtNazivTima.BackColor = System.Drawing.Color.Black;
            this.txtNazivTima.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNazivTima.ForeColor = System.Drawing.Color.White;
            this.txtNazivTima.Location = new System.Drawing.Point(705, 53);
            this.txtNazivTima.Name = "txtNazivTima";
            this.txtNazivTima.Size = new System.Drawing.Size(188, 30);
            this.txtNazivTima.TabIndex = 11;
            this.txtNazivTima.Validating += new System.ComponentModel.CancelEventHandler(this.txtNazivTima_Validating);
            // 
            // cmbxDrzava
            // 
            this.cmbxDrzava.BackColor = System.Drawing.Color.Black;
            this.cmbxDrzava.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbxDrzava.ForeColor = System.Drawing.Color.White;
            this.cmbxDrzava.FormattingEnabled = true;
            this.cmbxDrzava.Location = new System.Drawing.Point(925, 53);
            this.cmbxDrzava.Name = "cmbxDrzava";
            this.cmbxDrzava.Size = new System.Drawing.Size(202, 30);
            this.cmbxDrzava.TabIndex = 12;
            this.cmbxDrzava.Validating += new System.ComponentModel.CancelEventHandler(this.cmbxDrzava_Validating);
            // 
            // cmbxUtrka
            // 
            this.cmbxUtrka.BackColor = System.Drawing.Color.Black;
            this.cmbxUtrka.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbxUtrka.ForeColor = System.Drawing.Color.White;
            this.cmbxUtrka.FormattingEnabled = true;
            this.cmbxUtrka.Location = new System.Drawing.Point(705, 118);
            this.cmbxUtrka.Name = "cmbxUtrka";
            this.cmbxUtrka.Size = new System.Drawing.Size(202, 30);
            this.cmbxUtrka.TabIndex = 13;
            this.cmbxUtrka.Validating += new System.ComponentModel.CancelEventHandler(this.cmbxUtrka_Validating);
            // 
            // cmbxNatjecanje
            // 
            this.cmbxNatjecanje.BackColor = System.Drawing.Color.Black;
            this.cmbxNatjecanje.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbxNatjecanje.ForeColor = System.Drawing.Color.White;
            this.cmbxNatjecanje.FormattingEnabled = true;
            this.cmbxNatjecanje.Location = new System.Drawing.Point(925, 118);
            this.cmbxNatjecanje.Name = "cmbxNatjecanje";
            this.cmbxNatjecanje.Size = new System.Drawing.Size(202, 30);
            this.cmbxNatjecanje.TabIndex = 14;
            this.cmbxNatjecanje.Validating += new System.ComponentModel.CancelEventHandler(this.cmbxNatjecanje_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Black;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(755, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 19);
            this.label3.TabIndex = 15;
            this.label3.Text = "Naziv Tima";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Black;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(972, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 19);
            this.label4.TabIndex = 16;
            this.label4.Text = "Naziv Drzave";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Black;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(755, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 19);
            this.label5.TabIndex = 17;
            this.label5.Text = "Naziv Utrke";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Black;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(972, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 19);
            this.label6.TabIndex = 18;
            this.label6.Text = "Naziv Natjecanja";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Black;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(1179, 280);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(178, 66);
            this.button2.TabIndex = 19;
            this.button2.Text = "Povratak Nazad";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormaTimovi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Formula1.Properties.Resources.timoviFormaSlike;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1369, 521);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbxNatjecanje);
            this.Controls.Add(this.cmbxUtrka);
            this.Controls.Add(this.cmbxDrzava);
            this.Controls.Add(this.txtNazivTima);
            this.Controls.Add(this.btnSpremiIzmjenu);
            this.Controls.Add(this.btnIzmjena);
            this.Controls.Add(this.btnBrisanje);
            this.Controls.Add(this.bntUnos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbxTimovi);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnPrikazTimova);
            this.Controls.Add(this.dgTimovi);
            this.DoubleBuffered = true;
            this.Name = "FormaTimovi";
            this.Text = "FormaTimovi";
            this.Load += new System.EventHandler(this.FormaTimovi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgTimovi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgTimovi;
        private System.Windows.Forms.Button btnPrikazTimova;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tim;
        private System.Windows.Forms.DataGridViewTextBoxColumn Vozaci;
        private System.Windows.Forms.DataGridViewTextBoxColumn Utrke;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.ComboBox cmbxTimovi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bntUnos;
        private System.Windows.Forms.Button btnBrisanje;
        private System.Windows.Forms.Button btnIzmjena;
        private System.Windows.Forms.Button btnSpremiIzmjenu;
        private System.Windows.Forms.TextBox txtNazivTima;
        private System.Windows.Forms.ComboBox cmbxDrzava;
        private System.Windows.Forms.ComboBox cmbxUtrka;
        private System.Windows.Forms.ComboBox cmbxNatjecanje;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button2;
    }
}