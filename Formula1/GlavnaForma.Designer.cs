namespace Formula1
{
    partial class GlavnaForma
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
            this.btnBolidi = new System.Windows.Forms.Button();
            this.btnTimovi = new System.Windows.Forms.Button();
            this.btnVozaci = new System.Windows.Forms.Button();
            this.btnStaze = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBolidi
            // 
            this.btnBolidi.BackgroundImage = global::Formula1.Properties.Resources.bolidi;
            this.btnBolidi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBolidi.Location = new System.Drawing.Point(12, 12);
            this.btnBolidi.Name = "btnBolidi";
            this.btnBolidi.Size = new System.Drawing.Size(285, 117);
            this.btnBolidi.TabIndex = 6;
            this.btnBolidi.UseVisualStyleBackColor = true;
            this.btnBolidi.Click += new System.EventHandler(this.button12_Click);
            // 
            // btnTimovi
            // 
            this.btnTimovi.BackgroundImage = global::Formula1.Properties.Resources.timovi;
            this.btnTimovi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTimovi.Location = new System.Drawing.Point(547, 279);
            this.btnTimovi.Name = "btnTimovi";
            this.btnTimovi.Size = new System.Drawing.Size(285, 117);
            this.btnTimovi.TabIndex = 7;
            this.btnTimovi.UseVisualStyleBackColor = true;
            this.btnTimovi.Click += new System.EventHandler(this.btnTimovi_Click);
            // 
            // btnVozaci
            // 
            this.btnVozaci.BackgroundImage = global::Formula1.Properties.Resources.vozaci;
            this.btnVozaci.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVozaci.Location = new System.Drawing.Point(547, 12);
            this.btnVozaci.Name = "btnVozaci";
            this.btnVozaci.Size = new System.Drawing.Size(285, 117);
            this.btnVozaci.TabIndex = 8;
            this.btnVozaci.UseVisualStyleBackColor = true;
            this.btnVozaci.Click += new System.EventHandler(this.btnVozaci_Click);
            // 
            // btnStaze
            // 
            this.btnStaze.BackgroundImage = global::Formula1.Properties.Resources.staza;
            this.btnStaze.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStaze.Location = new System.Drawing.Point(12, 279);
            this.btnStaze.Name = "btnStaze";
            this.btnStaze.Size = new System.Drawing.Size(285, 117);
            this.btnStaze.TabIndex = 9;
            this.btnStaze.UseVisualStyleBackColor = true;
            this.btnStaze.Click += new System.EventHandler(this.btnStaze_Click);
            // 
            // button11
            // 
            this.button11.BackgroundImage = global::Formula1.Properties.Resources.back;
            this.button11.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button11.Location = new System.Drawing.Point(280, 146);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(285, 117);
            this.button11.TabIndex = 10;
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // GlavnaForma
            // 
            this.BackgroundImage = global::Formula1.Properties.Resources.formula1Logo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(844, 408);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.btnStaze);
            this.Controls.Add(this.btnVozaci);
            this.Controls.Add(this.btnTimovi);
            this.Controls.Add(this.btnBolidi);
            this.Name = "GlavnaForma";
            this.Load += new System.EventHandler(this.GlavnaForma_Load_1);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBolidi;
        private System.Windows.Forms.Button btnTimovi;
        private System.Windows.Forms.Button btnVozaci;
        private System.Windows.Forms.Button btnStaze;
        private System.Windows.Forms.Button button11;
    }
}