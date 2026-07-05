namespace Formula1.StazeForme
{
    partial class FormaStaza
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
            this.dgStaze = new System.Windows.Forms.DataGridView();
            this.StazaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Staza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DuzinaStaze = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RekordStaze = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPrikazStaza = new System.Windows.Forms.Button();
            this.btnPretragaStaza = new System.Windows.Forms.Button();
            this.txtStaza = new System.Windows.Forms.TextBox();
            this.txtNazivStaze = new System.Windows.Forms.TextBox();
            this.txtLokacijaStaze = new System.Windows.Forms.TextBox();
            this.txtDuzinaStaze = new System.Windows.Forms.TextBox();
            this.txtBrojKrivinaStaze = new System.Windows.Forms.TextBox();
            this.txtRekordStaze = new System.Windows.Forms.TextBox();
            this.btnDodajStazu = new System.Windows.Forms.Button();
            this.btnObrisiStazu = new System.Windows.Forms.Button();
            this.btnIzmjeniStazu = new System.Windows.Forms.Button();
            this.btnSpasiIzmjenu = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgStaze)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgStaze
            // 
            this.dgStaze.BackgroundColor = System.Drawing.Color.Black;
            this.dgStaze.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgStaze.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StazaID,
            this.Staza,
            this.DuzinaStaze,
            this.RekordStaze});
            this.dgStaze.GridColor = System.Drawing.Color.White;
            this.dgStaze.Location = new System.Drawing.Point(12, 237);
            this.dgStaze.Name = "dgStaze";
            this.dgStaze.RowHeadersWidth = 51;
            this.dgStaze.RowTemplate.Height = 24;
            this.dgStaze.Size = new System.Drawing.Size(722, 201);
            this.dgStaze.TabIndex = 1;
            // 
            // StazaID
            // 
            this.StazaID.DataPropertyName = "StazaID";
            this.StazaID.HeaderText = "ID";
            this.StazaID.MinimumWidth = 6;
            this.StazaID.Name = "StazaID";
            this.StazaID.Visible = false;
            this.StazaID.Width = 125;
            // 
            // Staza
            // 
            this.Staza.DataPropertyName = "Staza";
            this.Staza.HeaderText = "Staza";
            this.Staza.MinimumWidth = 6;
            this.Staza.Name = "Staza";
            this.Staza.Width = 250;
            // 
            // DuzinaStaze
            // 
            this.DuzinaStaze.DataPropertyName = "DuzinaStaze";
            this.DuzinaStaze.HeaderText = "DuzinaStaze";
            this.DuzinaStaze.MinimumWidth = 6;
            this.DuzinaStaze.Name = "DuzinaStaze";
            this.DuzinaStaze.Width = 125;
            // 
            // RekordStaze
            // 
            this.RekordStaze.DataPropertyName = "RekordStaze";
            this.RekordStaze.HeaderText = "RekordStaze";
            this.RekordStaze.MinimumWidth = 6;
            this.RekordStaze.Name = "RekordStaze";
            this.RekordStaze.Width = 125;
            // 
            // btnPrikazStaza
            // 
            this.btnPrikazStaza.BackColor = System.Drawing.Color.Black;
            this.btnPrikazStaza.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrikazStaza.ForeColor = System.Drawing.Color.White;
            this.btnPrikazStaza.Location = new System.Drawing.Point(12, 12);
            this.btnPrikazStaza.Name = "btnPrikazStaza";
            this.btnPrikazStaza.Size = new System.Drawing.Size(152, 62);
            this.btnPrikazStaza.TabIndex = 2;
            this.btnPrikazStaza.Text = "Prikazi Staze";
            this.btnPrikazStaza.UseVisualStyleBackColor = false;
            this.btnPrikazStaza.Click += new System.EventHandler(this.btnPrikazStaza_Click);
            // 
            // btnPretragaStaza
            // 
            this.btnPretragaStaza.BackColor = System.Drawing.Color.Black;
            this.btnPretragaStaza.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPretragaStaza.ForeColor = System.Drawing.Color.White;
            this.btnPretragaStaza.Location = new System.Drawing.Point(12, 96);
            this.btnPretragaStaza.Name = "btnPretragaStaza";
            this.btnPretragaStaza.Size = new System.Drawing.Size(152, 62);
            this.btnPretragaStaza.TabIndex = 3;
            this.btnPretragaStaza.Text = "Pretraga Staza";
            this.btnPretragaStaza.UseVisualStyleBackColor = false;
            this.btnPretragaStaza.Click += new System.EventHandler(this.btnPretragaStaza_Click);
            // 
            // txtStaza
            // 
            this.txtStaza.BackColor = System.Drawing.Color.Black;
            this.txtStaza.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStaza.ForeColor = System.Drawing.Color.White;
            this.txtStaza.Location = new System.Drawing.Point(179, 117);
            this.txtStaza.Name = "txtStaza";
            this.txtStaza.Size = new System.Drawing.Size(183, 30);
            this.txtStaza.TabIndex = 4;
            // 
            // txtNazivStaze
            // 
            this.txtNazivStaze.BackColor = System.Drawing.Color.Black;
            this.txtNazivStaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNazivStaze.ForeColor = System.Drawing.Color.White;
            this.txtNazivStaze.Location = new System.Drawing.Point(838, 44);
            this.txtNazivStaze.Name = "txtNazivStaze";
            this.txtNazivStaze.Size = new System.Drawing.Size(183, 30);
            this.txtNazivStaze.TabIndex = 5;
            this.txtNazivStaze.Validating += new System.ComponentModel.CancelEventHandler(this.txtNazivStaze_Validating);
            // 
            // txtLokacijaStaze
            // 
            this.txtLokacijaStaze.BackColor = System.Drawing.Color.Black;
            this.txtLokacijaStaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLokacijaStaze.ForeColor = System.Drawing.Color.White;
            this.txtLokacijaStaze.Location = new System.Drawing.Point(838, 113);
            this.txtLokacijaStaze.Name = "txtLokacijaStaze";
            this.txtLokacijaStaze.Size = new System.Drawing.Size(183, 30);
            this.txtLokacijaStaze.TabIndex = 6;
            this.txtLokacijaStaze.Validating += new System.ComponentModel.CancelEventHandler(this.txtLokacijaStaze_Validating);
            // 
            // txtDuzinaStaze
            // 
            this.txtDuzinaStaze.BackColor = System.Drawing.Color.Black;
            this.txtDuzinaStaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDuzinaStaze.ForeColor = System.Drawing.Color.White;
            this.txtDuzinaStaze.Location = new System.Drawing.Point(838, 180);
            this.txtDuzinaStaze.Name = "txtDuzinaStaze";
            this.txtDuzinaStaze.Size = new System.Drawing.Size(183, 30);
            this.txtDuzinaStaze.TabIndex = 7;
            this.txtDuzinaStaze.Validating += new System.ComponentModel.CancelEventHandler(this.txtDuzinaStaze_Validating);
            // 
            // txtBrojKrivinaStaze
            // 
            this.txtBrojKrivinaStaze.BackColor = System.Drawing.Color.Black;
            this.txtBrojKrivinaStaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrojKrivinaStaze.ForeColor = System.Drawing.Color.White;
            this.txtBrojKrivinaStaze.Location = new System.Drawing.Point(838, 248);
            this.txtBrojKrivinaStaze.Name = "txtBrojKrivinaStaze";
            this.txtBrojKrivinaStaze.Size = new System.Drawing.Size(183, 30);
            this.txtBrojKrivinaStaze.TabIndex = 8;
            this.txtBrojKrivinaStaze.Validating += new System.ComponentModel.CancelEventHandler(this.txtBrojKrivinaStaze_Validating);
            // 
            // txtRekordStaze
            // 
            this.txtRekordStaze.BackColor = System.Drawing.Color.Black;
            this.txtRekordStaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRekordStaze.ForeColor = System.Drawing.Color.White;
            this.txtRekordStaze.Location = new System.Drawing.Point(838, 317);
            this.txtRekordStaze.Name = "txtRekordStaze";
            this.txtRekordStaze.Size = new System.Drawing.Size(183, 30);
            this.txtRekordStaze.TabIndex = 9;
            this.txtRekordStaze.Validating += new System.ComponentModel.CancelEventHandler(this.txtRekordStaze_Validating);
            // 
            // btnDodajStazu
            // 
            this.btnDodajStazu.BackColor = System.Drawing.Color.Black;
            this.btnDodajStazu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDodajStazu.ForeColor = System.Drawing.Color.White;
            this.btnDodajStazu.Location = new System.Drawing.Point(1067, 64);
            this.btnDodajStazu.Name = "btnDodajStazu";
            this.btnDodajStazu.Size = new System.Drawing.Size(152, 62);
            this.btnDodajStazu.TabIndex = 10;
            this.btnDodajStazu.Text = "Dodaj Stazu";
            this.btnDodajStazu.UseVisualStyleBackColor = false;
            this.btnDodajStazu.Click += new System.EventHandler(this.btnDodajStazu_Click);
            // 
            // btnObrisiStazu
            // 
            this.btnObrisiStazu.BackColor = System.Drawing.Color.Black;
            this.btnObrisiStazu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObrisiStazu.ForeColor = System.Drawing.Color.White;
            this.btnObrisiStazu.Location = new System.Drawing.Point(1067, 163);
            this.btnObrisiStazu.Name = "btnObrisiStazu";
            this.btnObrisiStazu.Size = new System.Drawing.Size(152, 62);
            this.btnObrisiStazu.TabIndex = 11;
            this.btnObrisiStazu.Text = "Obrisi Stazu";
            this.btnObrisiStazu.UseVisualStyleBackColor = false;
            // 
            // btnIzmjeniStazu
            // 
            this.btnIzmjeniStazu.BackColor = System.Drawing.Color.Black;
            this.btnIzmjeniStazu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzmjeniStazu.ForeColor = System.Drawing.Color.White;
            this.btnIzmjeniStazu.Location = new System.Drawing.Point(1067, 266);
            this.btnIzmjeniStazu.Name = "btnIzmjeniStazu";
            this.btnIzmjeniStazu.Size = new System.Drawing.Size(152, 62);
            this.btnIzmjeniStazu.TabIndex = 12;
            this.btnIzmjeniStazu.Text = "Izmjeni Stazu";
            this.btnIzmjeniStazu.UseVisualStyleBackColor = false;
            this.btnIzmjeniStazu.Click += new System.EventHandler(this.btnIzmjeniStazu_Click);
            // 
            // btnSpasiIzmjenu
            // 
            this.btnSpasiIzmjenu.BackColor = System.Drawing.Color.Black;
            this.btnSpasiIzmjenu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSpasiIzmjenu.ForeColor = System.Drawing.Color.White;
            this.btnSpasiIzmjenu.Location = new System.Drawing.Point(852, 363);
            this.btnSpasiIzmjenu.Name = "btnSpasiIzmjenu";
            this.btnSpasiIzmjenu.Size = new System.Drawing.Size(152, 62);
            this.btnSpasiIzmjenu.TabIndex = 13;
            this.btnSpasiIzmjenu.Text = "Spremi Izmjenu";
            this.btnSpasiIzmjenu.UseVisualStyleBackColor = false;
            this.btnSpasiIzmjenu.Click += new System.EventHandler(this.btnSpasiIzmjenu_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(12, 169);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 62);
            this.button1.TabIndex = 14;
            this.button1.Text = "Povratak Nazad";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormaStaza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Formula1.Properties.Resources.stazeeeeeeee;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1256, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSpasiIzmjenu);
            this.Controls.Add(this.btnIzmjeniStazu);
            this.Controls.Add(this.btnObrisiStazu);
            this.Controls.Add(this.btnDodajStazu);
            this.Controls.Add(this.txtRekordStaze);
            this.Controls.Add(this.txtBrojKrivinaStaze);
            this.Controls.Add(this.txtDuzinaStaze);
            this.Controls.Add(this.txtLokacijaStaze);
            this.Controls.Add(this.txtNazivStaze);
            this.Controls.Add(this.txtStaza);
            this.Controls.Add(this.btnPretragaStaza);
            this.Controls.Add(this.btnPrikazStaza);
            this.Controls.Add(this.dgStaze);
            this.DoubleBuffered = true;
            this.Name = "FormaStaza";
            this.Text = "FormaStaza";
            ((System.ComponentModel.ISupportInitialize)(this.dgStaze)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgStaze;
        private System.Windows.Forms.Button btnPrikazStaza;
        private System.Windows.Forms.Button btnPretragaStaza;
        private System.Windows.Forms.TextBox txtStaza;
        private System.Windows.Forms.TextBox txtNazivStaze;
        private System.Windows.Forms.DataGridViewTextBoxColumn StazaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Staza;
        private System.Windows.Forms.DataGridViewTextBoxColumn DuzinaStaze;
        private System.Windows.Forms.DataGridViewTextBoxColumn RekordStaze;
        private System.Windows.Forms.TextBox txtLokacijaStaze;
        private System.Windows.Forms.TextBox txtDuzinaStaze;
        private System.Windows.Forms.TextBox txtBrojKrivinaStaze;
        private System.Windows.Forms.TextBox txtRekordStaze;
        private System.Windows.Forms.Button btnDodajStazu;
        private System.Windows.Forms.Button btnObrisiStazu;
        private System.Windows.Forms.Button btnIzmjeniStazu;
        private System.Windows.Forms.Button btnSpasiIzmjenu;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button1;
    }
}