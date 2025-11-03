namespace PSZ_Bingo
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnVasarlas;
        private System.Windows.Forms.Button btnJatek;
        private System.Windows.Forms.Button btnKovetkezo;
        private System.Windows.Forms.Label lblSzelveny;
        private System.Windows.Forms.Label lblSzam;
        private System.Windows.Forms.NumericUpDown numSzelveny;
        private System.Windows.Forms.Panel panelTabla;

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
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Form1";

            this.btnVasarlas = new System.Windows.Forms.Button();
            this.btnJatek = new System.Windows.Forms.Button();
            this.btnKovetkezo = new System.Windows.Forms.Button();
            this.lblSzelveny = new System.Windows.Forms.Label();
            this.lblSzam = new System.Windows.Forms.Label();
            this.numSzelveny = new System.Windows.Forms.NumericUpDown();
            this.panelTabla = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.numSzelveny)).BeginInit();
            this.SuspendLayout();
            // 
            // btnVasarlas
            // 
            this.btnVasarlas.Location = new System.Drawing.Point(12, 12);
            this.btnVasarlas.Name = "btnVasarlas";
            this.btnVasarlas.Size = new System.Drawing.Size(120, 30);
            this.btnVasarlas.TabIndex = 0;
            this.btnVasarlas.Text = "Vásárlás";
            this.btnVasarlas.UseVisualStyleBackColor = true;
            this.btnVasarlas.Click += new System.EventHandler(this.btnVasarlas_Click);
            // 
            // numSzelveny
            // 
            this.numSzelveny.Location = new System.Drawing.Point(138, 18);
            this.numSzelveny.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSzelveny.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numSzelveny.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numSzelveny.Size = new System.Drawing.Size(60, 20);
            this.numSzelveny.TabIndex = 1;
            // 
            // btnJatek
            // 
            this.btnJatek.Location = new System.Drawing.Point(12, 48);
            this.btnJatek.Name = "btnJatek";
            this.btnJatek.Size = new System.Drawing.Size(120, 30);
            this.btnJatek.TabIndex = 2;
            this.btnJatek.Text = "Játék";
            this.btnJatek.UseVisualStyleBackColor = true;
            this.btnJatek.Click += new System.EventHandler(this.btnJatek_Click);
            // 
            // btnKovetkezo
            // 
            this.btnKovetkezo.Location = new System.Drawing.Point(138, 48);
            this.btnKovetkezo.Name = "btnKovetkezo";
            this.btnKovetkezo.Size = new System.Drawing.Size(120, 30);
            this.btnKovetkezo.TabIndex = 3;
            this.btnKovetkezo.Text = "Következő szelvény";
            this.btnKovetkezo.UseVisualStyleBackColor = true;
            this.btnKovetkezo.Click += new System.EventHandler(this.btnKovetkezo_Click);
            // 
            // lblSzelveny
            // 
            this.lblSzelveny.AutoSize = true;
            this.lblSzelveny.Location = new System.Drawing.Point(280, 18);
            this.lblSzelveny.Name = "lblSzelveny";
            this.lblSzelveny.Size = new System.Drawing.Size(82, 13);
            this.lblSzelveny.TabIndex = 4;
            this.lblSzelveny.Text = "Szelvény: - / -";
            // 
            // lblSzam
            // 
            this.lblSzam.AutoSize = true;
            this.lblSzam.Location = new System.Drawing.Point(280, 55);
            this.lblSzam.Name = "lblSzam";
            this.lblSzam.Size = new System.Drawing.Size(94, 13);
            this.lblSzam.TabIndex = 5;
            this.lblSzam.Text = "Húzott szám: -";
            // 
            // panelTabla
            // 
            this.panelTabla.Location = new System.Drawing.Point(12, 100);
            this.panelTabla.Name = "panelTabla";
            this.panelTabla.Size = new System.Drawing.Size(400, 400);
            this.panelTabla.TabIndex = 6;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(430, 520);
            this.Controls.Add(this.panelTabla);
            this.Controls.Add(this.lblSzam);
            this.Controls.Add(this.lblSzelveny);
            this.Controls.Add(this.btnKovetkezo);
            this.Controls.Add(this.btnJatek);
            this.Controls.Add(this.numSzelveny);
            this.Controls.Add(this.btnVasarlas);
            this.Name = "Form1";
            this.Text = "Bingo játék";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSzelveny)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

