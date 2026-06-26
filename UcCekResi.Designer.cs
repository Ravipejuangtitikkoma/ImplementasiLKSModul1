namespace Ekspedisi
{
    partial class UcCekResi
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNamaPenerima = new Label();
            lblStatus = new Label();
            lblNamaKurir = new Label();
            txtResi = new TextBox();
            btnCari = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // lblNamaPenerima
            // 
            lblNamaPenerima.AutoSize = true;
            lblNamaPenerima.Font = new Font("Sitka Text", 21.75F, FontStyle.Italic);
            lblNamaPenerima.Location = new Point(273, 209);
            lblNamaPenerima.Name = "lblNamaPenerima";
            lblNamaPenerima.Size = new Size(262, 42);
            lblNamaPenerima.TabIndex = 0;
            lblNamaPenerima.Text = "NAMA PENERIMA";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Sitka Text", 21.75F, FontStyle.Italic);
            lblStatus.Location = new Point(344, 263);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(123, 42);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "STATUS";
            // 
            // lblNamaKurir
            // 
            lblNamaKurir.AutoSize = true;
            lblNamaKurir.Font = new Font("Sitka Text", 21.75F, FontStyle.Italic);
            lblNamaKurir.Location = new Point(317, 315);
            lblNamaKurir.Name = "lblNamaKurir";
            lblNamaKurir.Size = new Size(175, 42);
            lblNamaKurir.TabIndex = 2;
            lblNamaKurir.Text = "Nama Kurir";
            // 
            // txtResi
            // 
            txtResi.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtResi.Location = new Point(147, 133);
            txtResi.Name = "txtResi";
            txtResi.Size = new Size(497, 34);
            txtResi.TabIndex = 3;
            // 
            // btnCari
            // 
            btnCari.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCari.Location = new Point(353, 90);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(114, 37);
            btnCari.TabIndex = 4;
            btnCari.Text = "Cari";
            btnCari.UseVisualStyleBackColor = true;
            btnCari.Click += btnCari_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sitka Text", 36F, FontStyle.Italic);
            label4.Location = new Point(292, 0);
            label4.Name = "label4";
            label4.Size = new Size(243, 69);
            label4.TabIndex = 5;
            label4.Text = "CEK RESI";
            // 
            // UcCekResi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(btnCari);
            Controls.Add(txtResi);
            Controls.Add(lblNamaKurir);
            Controls.Add(lblStatus);
            Controls.Add(lblNamaPenerima);
            Name = "UcCekResi";
            Size = new Size(800, 426);
            Load += UcCekResi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNamaPenerima;
        private Label lblStatus;
        private Label lblNamaKurir;
        private TextBox txtResi;
        private Button btnCari;
        private Label label4;
    }
}
